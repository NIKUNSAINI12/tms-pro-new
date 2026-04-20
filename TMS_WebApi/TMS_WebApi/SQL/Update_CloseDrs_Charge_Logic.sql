USE [MKFoods]
GO

CREATE OR ALTER PROCEDURE [dbo].[Usp_Api_CloseDrs]
    @DrsId BIGINT,
    @EndKm INT,
    @UpdateBy INT,
    @XmlDocketDetails XML
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;
    BEGIN TRY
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

        -- Local table for dockets
        DECLARE @DocketTable TABLE (
            Idx INT IDENTITY(1,1),
            DocketId BIGINT,
            DocketSuffix VARCHAR(5),
            IsDelivered BIT,
            DeliveredPkgs INT,
            ReceiverName VARCHAR(200),
            PartReasonId INT,
            LateReasonId INT,
            UndelReasonId INT,
            Remark VARCHAR(MAX),
            IsRto BIT,
            AmtCollected DECIMAL(18,2),
            Lat VARCHAR(50),
            Long VARCHAR(50),
            XmlPartData XML
        );

        INSERT INTO @DocketTable (DocketId, DocketSuffix, IsDelivered, DeliveredPkgs, ReceiverName, PartReasonId, LateReasonId, UndelReasonId, Remark, IsRto, AmtCollected, Lat, Long, XmlPartData)
        SELECT 
            T.c.value('DocketId[1]', 'BIGINT'),
            ISNULL(T.c.value('DocketSuffix[1]', 'VARCHAR(5)'), '.'),
            ISNULL(T.c.value('IsDelivered[1]', 'BIT'), 0),
            ISNULL(T.c.value('DeliveredPackages[1]', 'INT'), 0),
            ISNULL(T.c.value('ReceiverName[1]', 'VARCHAR(200)'), ''),
            ISNULL(T.c.value('PartDeliveryReasonId[1]', 'INT'), 0),
            ISNULL(T.c.value('LateDeliveryReasonId[1]', 'INT'), 0),
            ISNULL(T.c.value('UndeliveredReasonId[1]', 'INT'), 0),
            ISNULL(T.c.value('Remark[1]', 'VARCHAR(MAX)'), ''),
            ISNULL(T.c.value('IsRto[1]', 'BIT'), 0),
            ISNULL(T.c.value('AmountCollected[1]', 'DECIMAL(18,2)'), 0),
            T.c.value('Latitude[1]', 'VARCHAR(50)'),
            T.c.value('Longitude[1]', 'VARCHAR(50)'),
            T.c.query('PartDeliveries')
        FROM @XmlDocketDetails.nodes('ArrayOfDocketDetail/DocketDetail') AS T(c);

        DECLARE @i INT = 1, @Count INT = (SELECT COUNT(*) FROM @DocketTable);
        WHILE @i <= @Count
        BEGIN
            DECLARE @dId BIGINT, @dSuf VARCHAR(5), @isDel BIT, @pkg INT, @recv VARCHAR(200), @pRid INT, @lRid INT, @uRid INT, @rem VARCHAR(MAX), @rto BIT, @amt DECIMAL(18,2), @lat VARCHAR(50), @long VARCHAR(50), @partsXml XML;
            SELECT @dId=DocketId, @dSuf=DocketSuffix, @isDel=IsDelivered, @pkg=DeliveredPkgs, @recv=ReceiverName, @pRid=PartReasonId, @lRid=LateReasonId, @uRid=UndelReasonId, @rem=Remark, @rto=IsRto, @amt=AmtCollected, @lat=Lat, @long=Long, @partsXml=XmlPartData FROM @DocketTable WHERE Idx = @i;

            -- Financial Allocation Logic
            DECLARE @TotalFreight DECIMAL(18,2) = 0, @TotalBrokerage DECIMAL(18,2) = 0, @TotalDktPkgs INT = 1;
            DECLARE @AllocFreight DECIMAL(18,2) = 0, @AllocBrokerage DECIMAL(18,2) = 0;

            SELECT @TotalFreight = ISNULL(Freight, 0) FROM CL_Docket_Charge WHERE DocketId = @dId;
            SELECT @TotalBrokerage = ISNULL(ChargeAmount, 0) FROM CL_Docket_Charge_Detail WHERE DocketId = @dId AND ChargeCode = 64;
            SELECT @TotalDktPkgs = ISNULL(Packages, 1) FROM CL_Docket WHERE DocketId = @dId;

            -- Apportion based on items delivered in THIS session
            IF @TotalDktPkgs > 0
            BEGIN
                SET @AllocFreight = (@TotalFreight / @TotalDktPkgs) * @pkg;
                SET @AllocBrokerage = (@TotalBrokerage / @TotalDktPkgs) * @pkg;
            END

            -- 1. Auto-Complete Logic
            IF @isDel = 0 AND @uRid = 0
            BEGIN
                DECLARE @totalPkgs INT, @prevDelivered INT;
                SELECT @totalPkgs = ISNULL(D.Packages, 0), @prevDelivered = ISNULL(DS.DeliveredPackages, 0)
                FROM CL_Docket D INNER JOIN CL_Docket_Summary DS ON D.DocketId = DS.DocketId WHERE D.DocketId = @dId;

                IF (@prevDelivered + @pkg) >= @totalPkgs
                BEGIN
                    DECLARE @partsComplete BIT = 1;
                    IF @partsXml.exist('PartDeliveries/PartDelivery') = 1
                    BEGIN
                         DECLARE @tempParts TABLE (pId INT, invId INT, tQty INT, dQty INT);
                         INSERT INTO @tempParts SELECT T.c.value('PartId[1]','INT'), T.c.value('InvoiceId[1]','INT'), T.c.value('TotalQty[1]','INT'), T.c.value('DeliveredQty[1]','INT') FROM @partsXml.nodes('PartDeliveries/PartDelivery') AS T(c);
                         IF EXISTS (SELECT 1 FROM @tempParts p WHERE (p.dQty + (SELECT ISNULL(SUM(DeliveredQty), 0) FROM CL_Drs_Detail_Part WHERE DocketId=@dId AND PartId=p.pId)) < p.tQty) SET @partsComplete = 0;
                         DELETE FROM @tempParts;
                    END
                    IF @partsComplete = 1 BEGIN SET @isDel = 1; SET @pRid = 0; END
                END
            END

            DECLARE @stockType VARCHAR(20) = CASE WHEN @uRid > 0 THEN 'UnDelivered' WHEN @pRid > 0 AND @isDel=0 THEN 'Part Delivery' ELSE 'Delivered' END;
            DECLARE @stockTypeId INT = CASE WHEN @uRid > 0 THEN 7 WHEN @pRid > 0 AND @isDel=0 THEN 4 ELSE 6 END;
            DECLARE @statusId INT = CASE WHEN @uRid > 0 THEN 9 WHEN @pRid > 0 AND @isDel=0 THEN 7 ELSE 6 END;
            DECLARE @totalInvoiceAmt DECIMAL(18,2) = (SELECT ISNULL(SUM(PartAmount), 0) FROM CL_Docket_Invoice_Part WHERE DocketId = @dId);

            -- Updates & Inserts
            UPDATE CL_Drs_Detail SET IsDelivered = @isDel, DeliveryDate = GETDATE(), DeliveryTime = CONVERT(TIME, GETDATE()), DeliveredPackages = @pkg, DeliveryPersonName = @recv, PartDeliveryReasonId = @pRid, LateDeliveryReasonId = @lRid, UndeliveredReasonId = @uRid, Remark = @rem, IsRTO = @rto, AmountCollected = ISNULL(AmountCollected, 0) + ISNULL(@amt, 0), PendingAmount = @totalInvoiceAmt - (ISNULL(AmountCollected, 0) + ISNULL(@amt, 0)), IsClosed = 1 WHERE DrsId = @DrsId AND DocketId = @dId AND DocketSuffix = @dSuf;
            UPDATE CL_Docket_Summary SET IsDelivered = @isDel, DeliveredPackages = DeliveredPackages + @pkg, UnderDrs = 0, StockType = @stockType, StockTypeId = @stockTypeId, DeliveryDate = CASE WHEN @isDel=1 THEN GETDATE() ELSE NULL END, DeliveryPersonName = @recv, StatusId = @statusId, DocketStatus = @stockType WHERE DocketId = @dId AND DocketSuffix = @dSuf;
            INSERT INTO CL_Docket_Status (DocketId, DocketSuffix, StatueDate, Status, EntryDate, LocationId, StatusId, Latitude, Longitude, Remark) VALUES (@dId, @dSuf, GETDATE(), @stockType, GETDATE(), @DrsLocationId, @statusId, @lat, @long, @rem);

            IF @isDel = 1
            BEGIN
                DELETE FROM CL_Drs_Detail_Part WHERE DrsId = @DrsId AND DocketId = @dId AND DocketSuffix = @dSuf;
                INSERT INTO CL_Drs_Detail_Part (DrsId, DocketId, DocketSuffix, InvoiceId, PartId, PartName, TotalQty, DeliveredQty, DriverName, DriverPhone, VehicleNo, Latitude, Longitude) 
                SELECT @DrsId, @dId, @dSuf, InvoiceId, PartId, PartName, Quantity, Quantity, @DrsDriverName, @DrsDriverPhone, @DrsVehicleNo, @lat, @long FROM CL_Docket_Invoice_Part WHERE DocketId = @dId;
            END
            ELSE IF @partsXml.exist('PartDeliveries/PartDelivery') = 1
            BEGIN
                DELETE FROM CL_Drs_Detail_Part WHERE DrsId = @DrsId AND DocketId = @dId AND DocketSuffix = @dSuf;
                INSERT INTO CL_Drs_Detail_Part (DrsId, DocketId, DocketSuffix, InvoiceId, PartId, PartName, TotalQty, DeliveredQty, DriverName, DriverPhone, VehicleNo, Latitude, Longitude) 
                SELECT @DrsId, @dId, @dSuf, T.c.value('InvoiceId[1]','INT'), T.c.value('PartId[1]','INT'), ISNULL(T.c.value('PartName[1]','VARCHAR(200)'), ''), T.c.value('TotalQty[1]','INT'), T.c.value('DeliveredQty[1]','INT'), @DrsDriverName, @DrsDriverPhone, @DrsVehicleNo, @lat, @long FROM @partsXml.nodes('PartDeliveries/PartDelivery') AS T(c) WHERE T.c.value('DeliveredQty[1]', 'INT') > 0;
            END

            -- Collection History with Freight/Brokerage (KEEP THESE)
            IF @partsXml.exist('PartDeliveries/PartDelivery') = 1
            BEGIN
                DELETE FROM CL_Drs_Collection_History WHERE DrsId = @DrsId AND DocketId = @dId AND DocketSuffix = @dSuf;
                INSERT INTO CL_Drs_Collection_History (DrsId, DocketId, DocketSuffix, InvoiceId, PartId, PartName, CollectedAmount, UpdateBy, CollectionDate, DriverName, DriverPhone, VehicleNo, Latitude, Longitude, FreightAllocated, BrokerageAllocated) 
                SELECT @DrsId, @dId, @dSuf, T.c.value('InvoiceId[1]','INT'), T.c.value('PartId[1]','INT'), ISNULL(T.c.value('PartName[1]','VARCHAR(200)'), ''), T.c.value('CollectedAmount[1]','DECIMAL(18,2)'), @UpdateBy, GETDATE(), @DrsDriverName, @DrsDriverPhone, @DrsVehicleNo, @lat, @long, 0, 0 FROM @partsXml.nodes('PartDeliveries/PartDelivery') AS T(c) WHERE T.c.value('CollectedAmount[1]', 'DECIMAL(18,2)') > 0;
                
                -- Store the allocated charges once for this collection session
                IF @AllocFreight > 0 OR @AllocBrokerage > 0
                BEGIN
                    UPDATE TOP(1) CL_Drs_Collection_History SET FreightAllocated = @AllocFreight, BrokerageAllocated = @AllocBrokerage WHERE DrsId = @DrsId AND DocketId = @dId AND DocketSuffix = @dSuf;
                END
            END
            ELSE IF ISNULL(@amt, 0) > 0
            BEGIN
                DELETE FROM CL_Drs_Collection_History WHERE DrsId = @DrsId AND DocketId = @dId AND DocketSuffix = @dSuf;
                INSERT INTO CL_Drs_Collection_History (DrsId, DocketId, DocketSuffix, CollectedAmount, UpdateBy, CollectionDate, DriverName, DriverPhone, VehicleNo, Latitude, Longitude, FreightAllocated, BrokerageAllocated) 
                VALUES (@DrsId, @dId, @dSuf, @amt, @UpdateBy, GETDATE(), @DrsDriverName, @DrsDriverPhone, @DrsVehicleNo, @lat, @long, @AllocFreight, @AllocBrokerage);
            END

            SET @i = @i + 1;
        END

        COMMIT TRANSACTION;
        SELECT 1 AS IsSuccess, 'DRS Closed Successfully' AS Message;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        DECLARE @err NVARCHAR(MAX) = ERROR_MESSAGE();
        SELECT 0 AS IsSuccess, @err AS Message;
    END CATCH
END;
GO
