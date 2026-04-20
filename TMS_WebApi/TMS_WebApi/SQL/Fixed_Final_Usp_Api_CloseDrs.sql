USE [MKFoods]
GO

/****** Object:  StoredProcedure [dbo].[Usp_Api_CloseDrs]    Script Date: 10-04-2026 12:15:00 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[Usp_Api_CloseDrs]
    @DrsId BIGINT,
    @EndKm INT,
    @UpdateBy INT,
    @XmlDocketDetails XML
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        -- A. Update DRS Header
        UPDATE CL_Drs_Header
        SET EndKm = @EndKm, UpdateBy = @UpdateBy, UpdateDate = GETDATE(), IsUpdated = 1
        WHERE DrsId = @DrsId;

        -- Fetch DRS metadata
        DECLARE @DrsDriverName VARCHAR(100), @DrsDriverPhone VARCHAR(20), @DrsVehicleNo VARCHAR(20), @DrsLocationId INT;
        SELECT 
            @DrsDriverName = ISNULL(FirstDriverName, ''), 
            @DrsDriverPhone = ISNULL(FirstDriverMobileNo, ''), 
            @DrsVehicleNo = ISNULL(VehicleNo, ''),
            @DrsLocationId = LocationId
        FROM CL_Drs_Header WHERE DrsId = @DrsId;

        -- Local table for dockets (Restoring your original column structure)
        DECLARE @DocketTable TABLE (
            Idx INT IDENTITY(1,1),
            DocketId BIGINT,
            DocketSuffix VARCHAR(5),
            IsDelivered BIT,
            DeliveredPkgs INT,
            ReceiverName VARCHAR(200),
            ReasonId VARCHAR(50),
            PartDeliveryReasonId VARCHAR(50),
            LateDeliveryReasonId VARCHAR(50),
            UndeliveredReasonId VARCHAR(50),
            Remark VARCHAR(MAX),
            IsRto BIT,
            AmtCollected DECIMAL(18,2),
            Lat VARCHAR(50),
            Long VARCHAR(50),
            XmlPartData XML
        );

        INSERT INTO @DocketTable (DocketId, DocketSuffix, IsDelivered, DeliveredPkgs, ReceiverName, ReasonId, PartDeliveryReasonId, LateDeliveryReasonId, UndeliveredReasonId, Remark, IsRto, AmtCollected, Lat, Long, XmlPartData)
        SELECT 
            T.c.value('DocketId[1]', 'BIGINT'),
            ISNULL(T.c.value('DocketSuffix[1]', 'VARCHAR(5)'), '.'),
            ISNULL(T.c.value('IsDelivered[1]', 'BIT'), 0),
            ISNULL(T.c.value('DeliveredPackages[1]', 'INT'), 0),
            ISNULL(T.c.value('ReceiverName[1]', 'VARCHAR(200)'), ISNULL(T.c.value('PersonName[1]', 'VARCHAR(200)'), '')),
            T.c.value('ReasonId[1]', 'VARCHAR(50)'),
            T.c.value('PartDeliveryReasonId[1]', 'VARCHAR(50)'),
            T.c.value('LateDeliveryReasonId[1]', 'VARCHAR(50)'),
            T.c.value('UndeliveredReasonId[1]', 'VARCHAR(50)'),
            ISNULL(T.c.value('Remark[1]', 'VARCHAR(MAX)'), ''),
            ISNULL(T.c.value('IsRto[1]', 'BIT'), 0),
            ISNULL(T.c.value('AmountCollected[1]', 'DECIMAL(18,2)'), 0),
            T.c.value('Latitude[1]', 'VARCHAR(50)'),
            T.c.value('Longitude[1]', 'VARCHAR(50)'),
            T.c.query('DeliverPart')
        FROM @XmlDocketDetails.nodes('//DrsDocket') AS T(c);

        DECLARE @i INT = 1, @Count INT = (SELECT COUNT(*) FROM @DocketTable);
        
        WHILE @i <= @Count
        BEGIN
            -- Initialize variables
            DECLARE @dId BIGINT=0, @dSuf VARCHAR(5)='.', @isDel BIT=0, @pkg INT=0, @recv VARCHAR(200)='', @ridV VARCHAR(50)='', @pRidV VARCHAR(50)='', @lRidV VARCHAR(50)='', @uRidV VARCHAR(50)='', @rem VARCHAR(MAX)='', @rto BIT=0, @amt DECIMAL(18,2)=0, @lat VARCHAR(50)='0', @long VARCHAR(50)='0', @partsXml XML=NULL;
            
            SELECT @dId=DocketId, @dSuf=DocketSuffix, @isDel=IsDelivered, @pkg=DeliveredPkgs, @recv=ReceiverName, @ridV=ReasonId, @pRidV=PartDeliveryReasonId, @lRidV=LateDeliveryReasonId, @uRidV=UndeliveredReasonId, @rem=Remark, @rto=IsRto, @amt=AmtCollected, @lat=Lat, @long=Long, @partsXml=XmlPartData FROM @DocketTable WHERE Idx = @i;

            -- Restore Reason code conversions
            DECLARE @rid INT = CASE WHEN ISNUMERIC(@ridV)=1 THEN CAST(@ridV AS INT) WHEN CHARINDEX('_', @ridV)>0 THEN TRY_CAST(SUBSTRING(@ridV, CHARINDEX('_', @ridV)+1, 10) AS INT) ELSE 0 END;
            DECLARE @pRid INT = CASE WHEN ISNUMERIC(@pRidV)=1 THEN CAST(@pRidV AS INT) WHEN CHARINDEX('_', @pRidV)>0 THEN TRY_CAST(SUBSTRING(@pRidV, CHARINDEX('_', @pRidV)+1, 10) AS INT) ELSE 0 END;
            DECLARE @lRid INT = CASE WHEN ISNUMERIC(@lRidV)=1 THEN CAST(@lRidV AS INT) WHEN CHARINDEX('_', @lRidV)>0 THEN TRY_CAST(SUBSTRING(@lRidV, CHARINDEX('_', @lRidV)+1, 10) AS INT) ELSE 0 END;
            DECLARE @uRid INT = CASE WHEN ISNUMERIC(@uRidV)=1 THEN CAST(@uRidV AS INT) WHEN CHARINDEX('_', @uRidV)>0 THEN TRY_CAST(SUBSTRING(@uRidV, CHARINDEX('_', @uRidV)+1, 10) AS INT) ELSE 0 END;

            DECLARE @stockType VARCHAR(20) = CASE WHEN @uRid > 0 THEN 'UnDelivered' WHEN (@pRid > 0 OR @rid > 0) AND @isDel=0 THEN 'Part Delivery' ELSE 'Delivered' END;
            DECLARE @stockTypeId INT = CASE WHEN @uRid > 0 THEN 7 WHEN (@pRid > 0 OR @rid > 0) AND @isDel=0 THEN 4 ELSE 6 END;
            DECLARE @statusId INT = CASE WHEN @uRid > 0 THEN 9 WHEN (@pRid > 0 OR @rid > 0) AND @isDel=0 THEN 7 ELSE 6 END;
            DECLARE @finalReasonId INT = CASE WHEN @uRid > 0 THEN @uRid WHEN @pRid > 0 THEN @pRid ELSE @rid END;

            -- 1. Calculate Session Charges (Proportional to Delivered Packages)
            DECLARE @TotalFreight DECIMAL(18,2) = 0, @TotalBrokerage DECIMAL(18,2) = 0, @TotalDktPkgs INT = 1, @AllocFreight DECIMAL(18,2) = 0, @AllocBrokerage DECIMAL(18,2) = 0;
            SELECT @TotalFreight = ISNULL(Freight, 0) FROM CL_Docket_Charge WHERE DocketId = @dId;
            SELECT @TotalBrokerage = ISNULL(ChargeAmount, 0) FROM CL_Docket_Charge_Detail WHERE DocketId = @dId AND ChargeCode = 64;
            SELECT @TotalDktPkgs = ISNULL(Packages, 1) FROM CL_Docket WHERE DocketId = @dId;
            IF @TotalDktPkgs > 0 BEGIN SET @AllocFreight = (@TotalFreight / @TotalDktPkgs) * @pkg; SET @AllocBrokerage = (@TotalBrokerage / @TotalDktPkgs) * @pkg; END

            -- 2. Update Collection History FIRST (Source of Truth)
            -- This ensures DeliveredQty and Charges are split part-wise
            IF @partsXml.exist('DeliverPart') = 1
            BEGIN
                DECLARE @sessionPartsSum DECIMAL(18,2) = (SELECT SUM(T.c.value('CollectedAmount[1]','DECIMAL(18,2)')) FROM @partsXml.nodes('DeliverPart') AS T(c));
                ;WITH CTE_Coll AS (
                    SELECT T.c.value('InvoiceId[1]','BIGINT') as InvoiceId, T.c.value('PartId[1]','INT') as PartId, T.c.value('PartName[1]','VARCHAR(200)') as PartName,
                        T.c.value('CollectedAmount[1]','DECIMAL(18,2)') as CollectedAmount, T.c.value('DeliveredQty[1]','DECIMAL(18,2)') as DelivQty
                    FROM @partsXml.nodes('DeliverPart') AS T(c)
                )
                MERGE CL_Drs_Collection_History AS target
                USING (SELECT InvoiceId, PartId, MAX(ISNULL(PartName, '')) as PartName, SUM(CollectedAmount) as CollectedAmount, SUM(DelivQty) as DelivQty FROM CTE_Coll WHERE CollectedAmount > 0 OR DelivQty > 0 GROUP BY InvoiceId, PartId) AS source
                ON (target.DrsId = @DrsId AND target.DocketId = @dId AND target.InvoiceId = source.InvoiceId AND target.PartId = source.PartId)
                WHEN MATCHED THEN UPDATE SET CollectedAmount = source.CollectedAmount, DeliveredQty = source.DelivQty, 
                    FreightAllocated = CASE WHEN @sessionPartsSum > 0 THEN (@AllocFreight * source.CollectedAmount) / @sessionPartsSum ELSE 0 END,
                    BrokerageAllocated = CASE WHEN @sessionPartsSum > 0 THEN (@AllocBrokerage * source.CollectedAmount) / @sessionPartsSum ELSE 0 END
                WHEN NOT MATCHED THEN INSERT (DrsId, DocketId, DocketSuffix, InvoiceId, PartId, PartName, CollectedAmount, UpdateBy, CollectionDate, DriverName, DriverPhone, VehicleNo, Latitude, Longitude, DeliveredQty, FreightAllocated, BrokerageAllocated) 
                    VALUES (@DrsId, @dId, @dSuf, source.InvoiceId, source.PartId, source.PartName, source.CollectedAmount, @UpdateBy, GETDATE(), @DrsDriverName, @DrsDriverPhone, @DrsVehicleNo, @lat, @long, source.DelivQty, 
                        CASE WHEN @sessionPartsSum > 0 THEN (@AllocFreight * source.CollectedAmount) / @sessionPartsSum ELSE 0 END,
                        CASE WHEN @sessionPartsSum > 0 THEN (@AllocBrokerage * source.CollectedAmount) / @sessionPartsSum ELSE 0 END);
            END
            ELSE IF ISNULL(@amt, 0) > 0
            BEGIN
                -- Handle case where parts are not provided (Full docket collection)
                MERGE CL_Drs_Collection_History AS target
                USING (SELECT @dId as DocketId) AS source
                ON (target.DrsId = @DrsId AND target.DocketId = @dId AND target.InvoiceId = 0)
                WHEN MATCHED THEN UPDATE SET CollectedAmount = @amt, DeliveredQty = @pkg, FreightAllocated = @AllocFreight, BrokerageAllocated = @AllocBrokerage
                WHEN NOT MATCHED THEN INSERT (DrsId, DocketId, DocketSuffix, InvoiceId, PartId, PartName, CollectedAmount, UpdateBy, CollectionDate, DriverName, DriverPhone, VehicleNo, Latitude, Longitude, FreightAllocated, BrokerageAllocated, DeliveredQty) 
                    VALUES (@DrsId, @dId, @dSuf, 0, 0, 'FULL DELIVERY', @amt, @UpdateBy, GETDATE(), @DrsDriverName, @DrsDriverPhone, @DrsVehicleNo, @lat, @long, @AllocFreight, @AllocBrokerage, @pkg);
            END

            -- 3. Calculate Item-Only Balance (No Charges in PendingAmount)
            DECLARE @ItemTotal DECIMAL(18,2) = (SELECT ISNULL(SUM(PartAmount), 0) FROM CL_Docket_Invoice_Part WHERE DocketId = @dId);
            DECLARE @TotalPaidSoFar DECIMAL(18,2) = (SELECT ISNULL(SUM(CollectedAmount), 0) FROM CL_Drs_Collection_History WHERE DocketId = @dId);
            DECLARE @TotalChargesPaid DECIMAL(18,2) = (SELECT ISNULL(SUM(ISNULL(FreightAllocated,0) + ISNULL(BrokerageAllocated,0)), 0) FROM CL_Drs_Collection_History WHERE DocketId = @dId);
            
            DECLARE @ItemPaid DECIMAL(18,2) = @TotalPaidSoFar - @TotalChargesPaid;
            DECLARE @DrsSessionAmt DECIMAL(18,2) = (SELECT ISNULL(SUM(CollectedAmount), 0) FROM CL_Drs_Collection_History WHERE DrsId = @DrsId AND DocketId = @dId);

            -- 4. Operational Updates (Restoring your original prevIsClosed Logic)
            DECLARE @prevIsClosed BIT=NULL;
            SELECT @prevIsClosed = IsClosed FROM CL_Drs_Detail WHERE DrsId = @DrsId AND DocketId = @dId AND DocketSuffix = @dSuf;

            IF @prevIsClosed = 1
            BEGIN
                -- Restoration: Handle 2nd call (Async POD/Remark updates)
                UPDATE CL_Drs_Detail SET 
                    DeliveryPersonName = CASE WHEN ISNULL(@recv,'') <> '' THEN @recv ELSE DeliveryPersonName END,
                    PartDeliveryReasonId = CASE WHEN @statusId=7 AND (PartDeliveryReasonId=0 OR @finalReasonId>0) THEN @finalReasonId ELSE PartDeliveryReasonId END,
                    UndeliveredReasonId = CASE WHEN @statusId=9 AND (UndeliveredReasonId=0 OR @finalReasonId>0) THEN @finalReasonId ELSE UndeliveredReasonId END,
                    Remark = CASE WHEN ISNULL(@rem,'') <> '' THEN @rem ELSE Remark END,
                    PendingAmount = @ItemTotal - @ItemPaid,
                    AmountCollected = @DrsSessionAmt
                WHERE DrsId = @DrsId AND DocketId = @dId AND DocketSuffix = @dSuf;

                UPDATE CL_Docket_Summary SET 
                    DeliveryPersonName = CASE WHEN ISNULL(@recv,'') <> '' THEN @recv ELSE DeliveryPersonName END,
                    DeliveryDate = CASE WHEN @isDel=1 AND DeliveryDate IS NULL THEN GETDATE() ELSE DeliveryDate END,
                    StatusId = CASE WHEN @statusId <> StatusId AND @statusId <> 6 THEN @statusId ELSE StatusId END 
                WHERE DocketId = @dId AND DocketSuffix = @dSuf;
            END
            ELSE
            BEGIN
                -- Restoration: Initial delivery update
                UPDATE CL_Drs_Detail SET 
                    IsDelivered = @isDel, DeliveryDate = GETDATE(), DeliveryTime = CONVERT(TIME, GETDATE()), DeliveredPackages = @pkg, 
                    DeliveryPersonName = @recv, PartDeliveryReasonId = CASE WHEN @statusId=7 THEN @finalReasonId ELSE PartDeliveryReasonId END, 
                    LateDeliveryReasonId = CASE WHEN @lRid > 0 THEN @lRid ELSE LateDeliveryReasonId END, UndeliveredReasonId = CASE WHEN @statusId=9 THEN @finalReasonId ELSE UndeliveredReasonId END, 
                    Remark = @rem, IsRTO = @rto, IsClosed = 1, AmountCollected = @DrsSessionAmt, PendingAmount = @ItemTotal - @ItemPaid
                WHERE DrsId = @DrsId AND DocketId = @dId AND DocketSuffix = @dSuf;

                UPDATE CL_Docket_Summary SET 
                    IsDelivered = @isDel, DeliveredPackages = ISNULL(DeliveredPackages, 0) + @pkg, UnderDrs = 0, StockType = @stockType, StockTypeId = @stockTypeId, 
                    DeliveryDate = CASE WHEN @isDel=1 THEN GETDATE() ELSE DeliveryDate END, DeliveryPersonName = @recv, StatusId = @statusId, DocketStatus = @stockType 
                WHERE DocketId = @dId AND DocketSuffix = @dSuf;

                INSERT INTO CL_Docket_Status (DocketId, DocketSuffix, StatueDate, Status, EntryDate, LocationId, StatusId, Latitude, Longitude, Remark) 
                VALUES (@dId, @dSuf, GETDATE(), @stockType, GETDATE(), @DrsLocationId, @statusId, @lat, @long, @rem);
            END

            -- Piece-Level Operational Logic (Restoring CL_Drs_Detail_Part Sync)
            IF @isDel = 1
            BEGIN
                MERGE CL_Drs_Detail_Part AS target
                USING (SELECT @DrsId as DrsId, @dId as DocketId, @dSuf as DocketSuffix, InvoiceId, PartId, MAX(PartName) as PartName, SUM(Quantity) as TotalQty, SUM(Quantity) as DeliveredQty
                    FROM CL_Docket_Invoice_Part WHERE DocketId = @dId GROUP BY InvoiceId, PartId) AS source
                ON (target.DrsId = source.DrsId AND target.DocketId = source.DocketId AND target.InvoiceId = source.InvoiceId AND target.PartId = source.PartId)
                WHEN MATCHED THEN UPDATE SET DeliveredQty = source.DeliveredQty
                WHEN NOT MATCHED THEN INSERT (DrsId, DocketId, DocketSuffix, InvoiceId, PartId, PartName, TotalQty, DeliveredQty, DriverName, DriverPhone, VehicleNo, Latitude, Longitude, EntryDate)
                    VALUES (@DrsId, @dId, @dSuf, source.InvoiceId, source.PartId, source.PartName, source.TotalQty, source.DeliveredQty, @DrsDriverName, @DrsDriverPhone, @DrsVehicleNo, @lat, @long, GETDATE());
            END
            ELSE IF @partsXml.exist('DeliverPart') = 1
            BEGIN
                ;WITH CTE_P AS (SELECT T.c.value('InvoiceId[1]','BIGINT') as InvId, T.c.value('PartId[1]','INT') as PId, T.c.value('PartName[1]','VARCHAR(200)') as PName,
                        T.c.value('TotalQty[1]','DECIMAL(18,2)') as TQty, T.c.value('DeliveredQty[1]','DECIMAL(18,2)') as DQty FROM @partsXml.nodes('DeliverPart') AS T(c))
                MERGE CL_Drs_Detail_Part AS target
                USING (SELECT InvId, PId, MAX(PName) as PName, SUM(TQty) as TQty, SUM(DQty) as DQty FROM CTE_P WHERE DQty > 0 GROUP BY InvId, PId) AS source
                ON (target.DrsId = @DrsId AND target.DocketId = @dId AND target.InvoiceId = source.InvId AND target.PartId = source.PId)
                WHEN MATCHED THEN UPDATE SET DeliveredQty = source.DQty
                WHEN NOT MATCHED THEN INSERT (DrsId, DocketId, DocketSuffix, InvoiceId, PartId, PartName, TotalQty, DeliveredQty, DriverName, DriverPhone, VehicleNo, Latitude, Longitude, EntryDate)
                    VALUES (@DrsId, @dId, @dSuf, source.InvId, source.PId, source.PName, source.TQty, source.DQty, @DrsDriverName, @DrsDriverPhone, @DrsVehicleNo, @lat, @long, GETDATE());
            END

            SET @i = @i + 1;
        END

        COMMIT TRANSACTION;
        SELECT 1 AS IsSuccess, 'DRS Closed Successfully' AS Message;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO
