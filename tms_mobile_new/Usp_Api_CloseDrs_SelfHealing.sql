USE [MKFoods23]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- We update the ORIGINAL procedure to be "Self-Healing"
-- This ensures it works even if the C# code hasn't been rebuilt yet.
CREATE OR ALTER PROCEDURE [dbo].[Usp_Api_CloseDrs]
    @DrsId BIGINT = NULL, -- Make optional so it can be read from XML if missing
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

        -- SELF-HEALING: If @DrsId is null, try to read it from the XML
        IF @DrsId IS NULL OR @DrsId = 0
        BEGIN
            SET @DrsId = @XmlDocketDetails.value('(/DrsClose/DrsId)[1]', 'BIGINT');
        END

        IF @DrsId IS NULL OR @DrsId = 0
        BEGIN
            RAISERROR('DrsId is missing from both parameter and XML payload.', 16, 1);
        END

        -- 1. Update DRS Header
        UPDATE CL_Drs_Header
        SET EndKm = ISNULL(@EndKm, EndKm), UpdateBy = @UpdateBy, UpdateDate = GETDATE(), IsUpdated = 1
        WHERE DrsId = @DrsId;

        -- Fetch DRS metadata
        DECLARE @DrsDriverName VARCHAR(100), @DrsDriverPhone VARCHAR(20), @DrsVehicleNo VARCHAR(20), @DrsLocationId INT;
        SELECT @DrsDriverName = ISNULL(FirstDriverName, ''), @DrsDriverPhone = ISNULL(FirstDriverMobileNo, ''), @DrsVehicleNo = ISNULL(VehicleNo, ''), @DrsLocationId = LocationId
        FROM CL_Drs_Header WHERE DrsId = @DrsId;

        -- 2. Parse Dockets
        DECLARE @DocketTable TABLE (Idx INT IDENTITY(1,1), DocketId BIGINT, Suffix VARCHAR(5), IsDel BIT, Pkgs INT, Recv VARCHAR(200), Rem VARCHAR(MAX), PRid INT, URid INT, Amt DECIMAL(18,2), XmlPart XML);
        INSERT INTO @DocketTable (DocketId, Suffix, IsDel, Pkgs, Recv, Rem, PRid, URid, Amt, XmlPart)
        SELECT 
            T.c.value('(*:DocketId)[1]', 'BIGINT'),
            ISNULL(T.c.value('(*:DocketSuffix)[1]', 'VARCHAR(5)'), '.'),
            ISNULL(T.c.value('(*:IsChecked)[1]', 'BIT'), 0),
            ISNULL(T.c.value('(*:DeliveredPackages)[1]', 'INT'), 0),
            ISNULL(T.c.value('(*:PersonName)[1]', 'VARCHAR(200)'), ''),
            ISNULL(T.c.value('(*:Remark)[1]', 'VARCHAR(MAX)'), ''),
            ISNULL(T.c.value('(*:PartDeliveryReasonId)[1]', 'INT'), 0),
            ISNULL(T.c.value('(*:UndeliveredReasonId)[1]', 'INT'), 0),
            ISNULL(T.c.value('(*:AmountCollected)[1]', 'DECIMAL(18,2)'), 0),
            T.c.query('*:PartDeliveries/*')
        FROM @XmlDocketDetails.nodes('//*:DrsDocket') AS T(c);

        DECLARE @i INT = 1, @Count INT = (SELECT COUNT(*) FROM @DocketTable);
        WHILE @i <= @Count
        BEGIN
            DECLARE @dId BIGINT, @dSuf VARCHAR(5), @isDel BIT, @pkg INT, @recv VARCHAR(200), @rem VARCHAR(MAX), @pRid INT, @uRid INT, @amt DECIMAL(18,2), @partsXml XML;
            SELECT @dId=DocketId, @dSuf=Suffix, @isDel=IsDel, @pkg=Pkgs, @recv=Recv, @rem=Rem, @pRid=PRid, @uRid=URid, @amt=Amt, @partsXml=XmlPart FROM @DocketTable WHERE Idx = @i;

            -- Parse Parts
            DECLARE @PartTable TABLE (InvId BIGINT, PId INT, PName VARCHAR(200), DQty DECIMAL(12,3), CAmt DECIMAL(18,2));
            DELETE FROM @PartTable;
            INSERT INTO @PartTable (InvId, PId, PName, DQty, CAmt)
            SELECT T.c.value('(*:InvoiceId)[1]', 'BIGINT'), T.c.value('(*:PartId)[1]', 'INT'), ISNULL(T.c.value('(*:PartName)[1]', 'VARCHAR(200)'), ''),
                ISNULL(T.c.value('(*:DeliveringQty)[1]', 'DECIMAL(12,3)'), ISNULL(T.c.value('(*:DeliveredQty)[1]', 'DECIMAL(12,3)'), 0)),
                ISNULL(T.c.value('(*:CollectedAmount)[1]', 'DECIMAL(18,2)'), 0)
            FROM @partsXml.nodes('.') AS T(c);

            DECLARE @stockType VARCHAR(20) = CASE WHEN @uRid > 0 THEN 'UnDelivered' WHEN EXISTS(SELECT 1 FROM @PartTable WHERE DQty > 0) OR @pRid > 0 THEN 'Part Delivery' ELSE 'Delivered' END;
            
            -- 3. Core Updates
            UPDATE CL_Drs_Detail SET IsDelivered = @isDel, DeliveryDate = GETDATE(), DeliveryTime = CONVERT(TIME, GETDATE()), DeliveredPackages = @pkg, DeliveryPersonName = @recv, PartDeliveryReasonId = @pRid, UndeliveredReasonId = @uRid, Remark = @rem, IsClosed = 1, AmountCollected = @amt, UpdateSource = 'WEB REPLICATION' WHERE DrsId = @DrsId AND DocketId = @dId AND DocketSuffix = @dSuf;
            UPDATE CL_Docket_Summary SET IsDelivered = @isDel, DeliveredPackages = ISNULL(DeliveredPackages, 0) + @pkg, UnderDrs = 0, StockType = @stockType, StockTypeId = CASE WHEN @stockType='UnDelivered' THEN 7 WHEN @stockType='Part Delivery' THEN 4 ELSE 6 END, StatusId = CASE WHEN @stockType='UnDelivered' THEN 9 WHEN @stockType='Part Delivery' THEN 7 ELSE 6 END, DocketStatus = @stockType WHERE DocketId = @dId AND DocketSuffix = @dSuf;

            -- 4. QUANTITY UPDATE (The logic you needed)
            IF @stockType = 'Delivered' UPDATE CL_Docket_Invoice_Part SET DeliveredQty = Quantity WHERE DocketId = @dId;
            ELSE IF @stockType = 'Part Delivery'
            BEGIN
                UPDATE M SET M.DeliveredQty = ISNULL(M.DeliveredQty, 0) + P.DQty, M.CollectedAmount = ISNULL(M.CollectedAmount, 0) + P.CAmt
                FROM CL_Docket_Invoice_Part M INNER JOIN @PartTable P ON M.DocketId = @dId AND M.PartId = P.PId AND M.InvoiceId = P.InvId;
            END

            -- 5. History
            INSERT INTO CL_Drs_Collection_History (DrsId, DocketId, DocketSuffix, InvoiceId, PartId, PartName, CollectedAmount, UpdateBy, CollectionDate, DriverName, DriverPhone, VehicleNo, DeliveredQty)
            SELECT @DrsId, @dId, @dSuf, InvId, PId, PName, CAmt, @UpdateBy, GETDATE(), @DrsDriverName, @DrsDriverPhone, @DrsVehicleNo, DQty FROM @PartTable WHERE DQty > 0 OR CAmt > 0;

            SET @i = @i + 1;
        END

        COMMIT TRANSACTION;
        SELECT 1 AS IsSuccessfull, 'DRS Updated Successfully' AS ErrorMessage;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        SELECT 0 AS IsSuccessfull, ERROR_MESSAGE() AS ErrorMessage;
    END CATCH
END
