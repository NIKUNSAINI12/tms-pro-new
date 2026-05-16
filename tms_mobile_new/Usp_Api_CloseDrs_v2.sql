USE [MKFoods23]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- We create a v2 to avoid breaking anything while testing
CREATE OR ALTER PROCEDURE [dbo].[Usp_Api_CloseDrs_v2]
    @DrsId BIGINT,
    @EndKm INT = 0,
    @UpdateBy INT = 1,
    @XmlDocketDetails XML
AS
BEGIN
    SET NOCOUNT ON;
    SET QUOTED_IDENTIFIER ON;
    SET ANSI_NULLS ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        -- 1. Update DRS Header (Mobile logic)
        UPDATE CL_Drs_Header
        SET EndKm = ISNULL(@EndKm, EndKm), UpdateBy = @UpdateBy, UpdateDate = GETDATE(), IsUpdated = 1
        WHERE DrsId = @DrsId;

        -- Fetch DRS metadata for history tracking
        DECLARE @DrsDriverName VARCHAR(100), @DrsDriverPhone VARCHAR(20), @DrsVehicleNo VARCHAR(20), @DrsLocationId INT;
        SELECT 
            @DrsDriverName = ISNULL(FirstDriverName, ''), 
            @DrsDriverPhone = ISNULL(FirstDriverMobileNo, ''), 
            @DrsVehicleNo = ISNULL(VehicleNo, ''),
            @DrsLocationId = LocationId
        FROM CL_Drs_Header WHERE DrsId = @DrsId;

        -- 2. Parse Dockets from XML (Web structure: PartDeliveries/DrsDocketPartViewModel)
        DECLARE @DocketTable TABLE (
            Idx INT IDENTITY(1,1),
            DocketId BIGINT,
            DocketSuffix VARCHAR(5),
            IsChecked BIT,
            DeliveredPkgs INT,
            PersonName VARCHAR(200),
            Remark VARCHAR(MAX),
            PartReasonId INT,
            LateReasonId INT,
            UndelReasonId INT,
            KartAmount DECIMAL(18,2),
            FreightAmount DECIMAL(18,2),
            BrokerageAmount DECIMAL(18,2),
            UpdateSource VARCHAR(50),
            XmlPartData XML
        );

        INSERT INTO @DocketTable (DocketId, DocketSuffix, IsChecked, DeliveredPkgs, PersonName, Remark, PartReasonId, LateReasonId, UndelReasonId, KartAmount, FreightAmount, BrokerageAmount, UpdateSource, XmlPartData)
        SELECT 
            T.c.value('(*:DocketId)[1]', 'BIGINT'),
            ISNULL(T.c.value('(*:DocketSuffix)[1]', 'VARCHAR(5)'), '.'),
            ISNULL(T.c.value('(*:IsChecked)[1]', 'BIT'), 0),
            ISNULL(T.c.value('(*:DeliveredPackages)[1]', 'INT'), 0),
            ISNULL(T.c.value('(*:PersonName)[1]', 'VARCHAR(200)'), ''),
            ISNULL(T.c.value('(*:Remark)[1]', 'VARCHAR(MAX)'), ''),
            ISNULL(T.c.value('(*:PartDeliveryReasonId)[1]', 'INT'), 0),
            ISNULL(T.c.value('(*:LateDeliveryReasonId)[1]', 'INT'), 0),
            ISNULL(T.c.value('(*:UndeliveredReasonId)[1]', 'INT'), 0),
            ISNULL(T.c.value('(*:KartAmount)[1]', 'DECIMAL(18,2)'), 0),
            ISNULL(T.c.value('(*:AllocatedFreight)[1]', 'DECIMAL(18,2)'), 0),
            ISNULL(T.c.value('(*:AllocatedBrokerage)[1]', 'DECIMAL(18,2)'), 0),
            ISNULL(T.c.value('(*:UpdateSource)[1]', 'VARCHAR(50)'), 'WEB REPLICATION'),
            T.c.query('*:PartDeliveries/*')
        FROM @XmlDocketDetails.nodes('//*:DrsDocket') AS T(c);

        DECLARE @i INT = 1, @Count INT = (SELECT COUNT(*) FROM @DocketTable);
        
        WHILE @i <= @Count
        BEGIN
            DECLARE @dId BIGINT, @dSuf VARCHAR(5), @isDel BIT, @pkg INT, @recv VARCHAR(200), @rem VARCHAR(MAX), @pRid INT, @lRid INT, @uRid INT, @kart DECIMAL(18,2), @frt DECIMAL(18,2), @brk DECIMAL(18,2), @source VARCHAR(50), @partsXml XML;
            SELECT @dId=DocketId, @dSuf=DocketSuffix, @isDel=IsChecked, @pkg=DeliveredPkgs, @recv=PersonName, @rem=Remark, @pRid=PartReasonId, @lRid=LateReasonId, @uRid=UndelReasonId, @kart=KartAmount, @frt=FreightAmount, @brk=BrokerageAmount, @source=UpdateSource, @partsXml=XmlPartData FROM @DocketTable WHERE Idx = @i;

            -- *** CRITICAL: Capture OLD values from DRS before any updates occur ***
            DECLARE @OldDktDeliveredQty INT = 0, @OldDktAmount DECIMAL(18,2) = 0;
            SELECT @OldDktDeliveredQty = ISNULL(DeliveredPackages, 0), @OldDktAmount = ISNULL(AmountCollected, 0)
            FROM CL_Drs_Detail WHERE DrsId = @DrsId AND DocketId = @dId AND DocketSuffix = @dSuf;

            -- Parse Item-Level Parts
            DECLARE @PartTable TABLE (InvId BIGINT, PId INT, PName VARCHAR(200), TQty DECIMAL(12,3), DQty DECIMAL(12,3), CAmt DECIMAL(18,2));
            DELETE FROM @PartTable;
            
            INSERT INTO @PartTable (InvId, PId, PName, TQty, DQty, CAmt)
            SELECT 
                T.c.value('(*:InvoiceId)[1]', 'BIGINT'),
                T.c.value('(*:PartId)[1]', 'INT'),
                ISNULL(T.c.value('(*:PartName)[1]', 'VARCHAR(200)'), ''),
                ISNULL(T.c.value('(*:TotalQty)[1]', 'DECIMAL(12,3)'), 0),
                ISNULL(T.c.value('(*:DeliveringQty)[1]', 'DECIMAL(12,3)'), ISNULL(T.c.value('(*:DeliveredQty)[1]', 'DECIMAL(12,3)'), 0)),
                ISNULL(T.c.value('(*:CollectedAmount)[1]', 'DECIMAL(18,2)'), 0)
            FROM @partsXml.nodes('*') AS T(c);

            -- Determine Stock Type based on provided Reason IDs and Part Data
            DECLARE @hasPartData BIT = CASE WHEN EXISTS(SELECT 1 FROM @PartTable WHERE DQty > 0) THEN 1 ELSE 0 END;
            DECLARE @stockType VARCHAR(20) = 'Delivered';
            DECLARE @stockTypeId INT = 6;
            DECLARE @statusId INT = 6;

            IF @uRid > 0 
            BEGIN
                SET @stockType = 'UnDelivered'; SET @stockTypeId = 7; SET @statusId = 9;
            END
            ELSE IF @pRid > 0 OR @hasPartData = 1
            BEGIN
                SET @stockType = 'Part Delivery'; SET @stockTypeId = 4; SET @statusId = 7;
            END

            -- 3. Update DRS Detail & Summary
            UPDATE CL_Drs_Detail SET 
                IsDelivered = @isDel, 
                DeliveryDate = GETDATE(), 
                DeliveryTime = CONVERT(TIME, GETDATE()), 
                DeliveredPackages = @pkg, 
                DeliveryPersonName = @recv, 
                PartDeliveryReasonId = NULLIF(@pRid, 0), 
                LateDeliveryReasonId = NULLIF(@lRid, 0), 
                UndeliveredReasonId = NULLIF(@uRid, 0), 
                Remark = @rem, 
                IsClosed = 1, 
                AmountCollected = @kart + @frt + @brk, 
                UpdateSource = @source 
            WHERE DrsId = @DrsId AND DocketId = @dId AND DocketSuffix = @dSuf;

            -- 4. Calculate Session Charges (Proportional to Delivered Packages) for History Parity
            DECLARE @TotalFreight DECIMAL(18,2) = 0, @TotalBrokerage DECIMAL(18,2) = 0, @TotalDktPkgs INT = 1, @AllocFreight DECIMAL(18,2) = 0, @AllocBrokerage DECIMAL(18,2) = 0;
            SELECT @TotalFreight = ISNULL(Freight, 0) FROM CL_Docket_Charge WHERE DocketId = @dId;
            SELECT @TotalBrokerage = ISNULL(ChargeAmount, 0) FROM CL_Docket_Charge_Detail WHERE DocketId = @dId AND ChargeCode = 64;
            
            -- Use the quantity assigned to THIS DRS as the divisor for pro-rata split
            SELECT @TotalDktPkgs = ISNULL(ArrivedPackages, 1) FROM CL_Drs_Detail WHERE DrsId = @DrsId AND DocketId = @dId AND DocketSuffix = @dSuf;
            
            -- Fallback allocation calculation if not provided by UI
            IF @frt = 0 AND @brk = 0 AND @TotalDktPkgs > 0 
            BEGIN 
                SET @AllocFreight = (@TotalFreight / @TotalDktPkgs) * @pkg; 
                SET @AllocBrokerage = (@TotalBrokerage / @TotalDktPkgs) * @pkg; 
            END
            ELSE
            BEGIN
                SET @AllocFreight = @frt;
                SET @AllocBrokerage = @brk;
            END

            UPDATE CL_Docket_Summary SET 
                IsDelivered = @isDel, 
                UnderDrs = 0, 
                StockType = @stockType, 
                StockTypeId = @stockTypeId, 
                DeliveryDate = CASE WHEN @isDel=1 THEN GETDATE() ELSE DeliveryDate END, 
                DeliveryPersonName = @recv, 
                StatusId = @statusId, 
                DocketStatus = @stockType
            WHERE DocketId = @dId AND DocketSuffix = @dSuf;
            
            INSERT INTO CL_Docket_Status (DocketId, DocketSuffix, StatueDate, Status, EntryDate, LocationId, StatusId, Remark) 
            VALUES (@dId, @dSuf, GETDATE(), @stockType, GETDATE(), @DrsLocationId, @statusId, @rem);

            -- 5. THE QUANTITY AND AMOUNT UPDATE (CORRECTION-FRIENDLY)
            -- First, get the PREVIOUS values recorded for this specific DRS/Docket to "undo" them
            -- 5. THE QUANTITY AND AMOUNT UPDATE (CORRECTION-FRIENDLY)
            -- We already captured @OldDktDeliveredQty and @OldDktAmount at the start of the loop
            
            -- Revert previous values from global tables based on SUM of history for this DRS
            IF @OldDktDeliveredQty > 0 OR @OldDktAmount > 0
            BEGIN
                UPDATE CL_Docket_Summary SET 
                    DeliveredPackages = CASE WHEN DeliveredPackages >= @OldDktDeliveredQty THEN DeliveredPackages - @OldDktDeliveredQty ELSE 0 END
                WHERE DocketId = @dId AND DocketSuffix = @dSuf;
                
                -- Group history first to handle "Many entries" correctly during reversion
                UPDATE M 
                SET M.DeliveredQty = CASE WHEN M.DeliveredQty >= H.TotalPrevQty THEN M.DeliveredQty - H.TotalPrevQty ELSE 0 END,
                    M.CollectedAmount = CASE WHEN M.CollectedAmount >= H.TotalPrevAmt THEN M.CollectedAmount - H.TotalPrevAmt ELSE 0 END
                FROM CL_Docket_Invoice_Part M
                INNER JOIN (
                    SELECT InvoiceId, PartId, SUM(DeliveredQty) AS TotalPrevQty, SUM(CollectedAmount) AS TotalPrevAmt
                    FROM CL_Drs_Collection_History 
                    WHERE DrsId = @DrsId AND DocketId = @dId
                    GROUP BY InvoiceId, PartId
                ) H ON M.PartId = H.PartId AND M.InvoiceId = H.InvoiceId
                WHERE M.DocketId = @dId;

                -- Group history first to handle "Many entries" correctly during reversion
                DELETE FROM CL_Drs_Collection_History WHERE DrsId = @DrsId AND DocketId = @dId;
            END

            -- Now Apply NEW values to the Summary Table
            UPDATE CL_Docket_Summary SET 
                DeliveredPackages = ISNULL(DeliveredPackages, 0) + @pkg
            WHERE DocketId = @dId AND DocketSuffix = @dSuf;

            -- Now Apply NEW values to Parts Table
            IF @stockType = 'Delivered'
            BEGIN
                UPDATE CL_Docket_Invoice_Part SET DeliveredQty = Quantity WHERE DocketId = @dId;
            END
            ELSE IF @stockType = 'Part Delivery'
            BEGIN
                UPDATE M 
                SET M.DeliveredQty = ISNULL(M.DeliveredQty, 0) + P.DQty,
                    M.CollectedAmount = ISNULL(M.CollectedAmount, 0) + P.CAmt
                FROM CL_Docket_Invoice_Part M 
                INNER JOIN @PartTable P ON M.DocketId = @dId AND M.PartId = P.PId AND M.InvoiceId = P.InvId
                WHERE P.DQty > 0 OR P.CAmt > 0;
            END

            -- 6. History Tracking (Consolidated In-Place Updates)
            DECLARE @sessionPartsSum DECIMAL(18,2) = (SELECT SUM(CAmt) FROM @PartTable);
            DECLARE @sessionQtySum DECIMAL(12,3) = (SELECT SUM(DQty) FROM @PartTable);
            
            -- MERGE logic targets only the entries for THIS DRS, ensuring we don't touch other history
            MERGE CL_Drs_Collection_History AS Target
            USING (SELECT InvId, PId, PName, CAmt, DQty FROM @PartTable WHERE DQty > 0 OR CAmt > 0) AS Source
            ON (Target.DrsId = @DrsId AND Target.DocketId = @dId AND Target.PartId = Source.PId AND Target.InvoiceId = Source.InvId)
            WHEN MATCHED THEN
                UPDATE SET 
                    Target.CollectedAmount = Source.CAmt,
                    Target.DeliveredQty = Source.DQty,
                    Target.FreightAllocated = CASE WHEN @sessionPartsSum > 0 THEN (@AllocFreight * Source.CAmt) / @sessionPartsSum ELSE 0 END,
                    Target.BrokerageAllocated = CASE WHEN @sessionQtySum > 0 THEN (@AllocBrokerage * Source.DQty) / @sessionQtySum ELSE 0 END,
                    Target.CollectionDate = GETDATE(),
                    Target.UpdateBy = @UpdateBy
            WHEN NOT MATCHED THEN
                INSERT (DrsId, DocketId, DocketSuffix, InvoiceId, PartId, PartName, CollectedAmount, UpdateBy, CollectionDate, DriverName, DriverPhone, VehicleNo, DeliveredQty, FreightAllocated, BrokerageAllocated)
                VALUES (@DrsId, @dId, @dSuf, Source.InvId, Source.PId, Source.PName, Source.CAmt, @UpdateBy, GETDATE(), @DrsDriverName, @DrsDriverPhone, @DrsVehicleNo, Source.DQty,
                        CASE WHEN @sessionPartsSum > 0 THEN (@AllocFreight * Source.CAmt) / @sessionPartsSum ELSE 0 END,
                        CASE WHEN @sessionQtySum > 0 THEN (@AllocBrokerage * Source.DQty) / @sessionQtySum ELSE 0 END);

            -- Handle case where parts are NOT provided but amount exists (Fallback)
            IF NOT EXISTS (SELECT 1 FROM @PartTable WHERE DQty > 0 OR CAmt > 0) AND (@kart > 0 OR @frt > 0 OR @brk > 0)
            BEGIN
                IF EXISTS (SELECT 1 FROM CL_Drs_Collection_History WHERE DrsId = @DrsId AND DocketId = @dId AND PartId = 0)
                    UPDATE CL_Drs_Collection_History SET 
                        CollectedAmount = @kart, DeliveredQty = @pkg, FreightAllocated = @AllocFreight, BrokerageAllocated = @AllocBrokerage, CollectionDate = GETDATE()
                    WHERE DrsId = @DrsId AND DocketId = @dId AND PartId = 0;
                ELSE
                    INSERT INTO CL_Drs_Collection_History (DrsId, DocketId, DocketSuffix, InvoiceId, PartId, PartName, CollectedAmount, UpdateBy, CollectionDate, DriverName, DriverPhone, VehicleNo, DeliveredQty, FreightAllocated, BrokerageAllocated)
                    VALUES (@DrsId, @dId, @dSuf, 0, 0, 'WEB COLLECTION', @kart, @UpdateBy, GETDATE(), @DrsDriverName, @DrsDriverPhone, @DrsVehicleNo, @pkg, @AllocFreight, @AllocBrokerage);
            END

            SET @i = @i + 1;
        END

        COMMIT TRANSACTION;
        SELECT 1 AS IsSuccessfull, 'DRS Updated with Split Financials' AS ErrorMessage;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        SELECT 0 AS IsSuccessfull, ERROR_MESSAGE() AS ErrorMessage;
    END CATCH
END
