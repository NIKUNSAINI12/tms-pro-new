-- 1. Ensure Latitude and Longitude columns exist globally
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('CL_Drs_Detail_Part') AND name = 'Latitude')
    ALTER TABLE CL_Drs_Detail_Part ADD Latitude VARCHAR(50), Longitude VARCHAR(50);
GO
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('CL_Drs_Collection_History') AND name = 'Latitude')
    ALTER TABLE CL_Drs_Collection_History ADD Latitude VARCHAR(50), Longitude VARCHAR(50);
GO
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('CL_Docket_Status') AND name = 'Latitude')
    ALTER TABLE CL_Docket_Status ADD Latitude VARCHAR(50);
GO
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('CL_Docket_Status') AND name = 'Longitude')
    ALTER TABLE CL_Docket_Status ADD Longitude VARCHAR(50);
GO
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('CL_Docket_Status') AND name = 'Remark')
    ALTER TABLE CL_Docket_Status ADD Remark VARCHAR(MAX);
GO

-- 2. Update existing Usp_Api_UpdateDocketStatus
CREATE OR ALTER PROCEDURE [dbo].[Usp_Api_UpdateDocketStatus] 
    @DocketNo varchar(30),
    @StatusId INT, 
    @Remarks varchar(max),
    @ArrivalPackages INT = NULL,
    @DriverId BIGINT,
    @PodDocumentBase64 varchar(max) = NULL,
    @Latitude VARCHAR(50) = NULL,
    @Longitude VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        DECLARE @DocketId BIGINT;
        DECLARE @CurrentLocationId BIGINT;
        DECLARE @CurrentDate DATETIME = GETDATE();
        DECLARE @StatusDesc VARCHAR(100);
        DECLARE @IsDelivered BIT = 0;

        SELECT @DocketId = D.DocketId, @CurrentLocationId = DS.ToLocationId 
        FROM CL_Docket D
        INNER JOIN CL_Docket_Summary DS ON D.DocketId = DS.DocketId
        WHERE D.DocketNo = @DocketNo;

        IF @DocketId IS NULL
        BEGIN
            SELECT 0 AS DocumentId, @DocketNo AS DocumentNo, 0 AS IsSuccessfull, 'Docket Not Found' AS ErrorMessage;
            RETURN;
        END

        SELECT @StatusDesc = CodeDescription FROM CL_Master_General WHERE CodeTypeId = 77 AND CodeId = @StatusId;

        IF @StatusDesc IS NULL
        BEGIN
            SELECT 0 AS DocumentId, @DocketNo AS DocumentNo, 0 AS IsSuccessfull, 'Invalid Status Code ID' AS ErrorMessage;
            RETURN;
        END

        IF LOWER(@StatusDesc) LIKE '%delivered%' SET @IsDelivered = 1;

        UPDATE dbo.CL_Docket_Summary
        SET DocketStatus = @StatusDesc, StatusId = @StatusId,
            IsDelivered = CASE WHEN @IsDelivered = 1 THEN 1 ELSE IsDelivered END,
            ArrivalDate = CASE WHEN @IsDelivered = 1 THEN @CurrentDate ELSE ArrivalDate END,
            DeliveredPackages = CASE WHEN @ArrivalPackages IS NOT NULL THEN @ArrivalPackages ELSE DeliveredPackages END,
            Remarks = CASE WHEN @Remarks IS NOT NULL AND LEN(@Remarks) > 0 THEN @Remarks ELSE Remarks END
        WHERE DocketId = @DocketId;

        INSERT INTO dbo.CL_Docket_Status (DocketId, DocketSuffix, StatueDate, Status, EntryDate, LocationId, StatusId, Remark, Latitude, Longitude)
        VALUES (@DocketId, '.', @CurrentDate, @StatusDesc, @CurrentDate, @CurrentLocationId, @StatusId, @Remarks, @Latitude, @Longitude);

        SELECT @DocketId AS DocumentId, @DocketNo AS DocumentNo, 1 AS IsSuccessfull, 'Status Updated Successfully' AS ErrorMessage;
    END TRY
    BEGIN CATCH
        SELECT 0 AS DocumentId, @DocketNo AS DocumentNo, 0 AS IsSuccessfull, ERROR_MESSAGE() AS ErrorMessage;
    END CATCH; 
END;
GO

SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
-- 3. Create Usp_Api_CloseDrs
CREATE OR ALTER PROCEDURE [dbo].[Usp_Api_CloseDrs]
    @DrsId BIGINT,
    @EndKm INT,
    @UpdateBy INT,
    @XmlDocketDetails XML
AS
BEGIN
    SET NOCOUNT ON;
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
        
        -- Table variable for parts (MUST be declared OUTSIDE the loop)
        DECLARE @tempParts TABLE (pId INT, invId INT, tQty INT, dQty INT);

        WHILE @i <= @Count
        BEGIN
            -- Initialize variables for each iteration to prevent state carryover
            DECLARE @dId BIGINT=0, @dSuf VARCHAR(5)='.', @isDel BIT=0, @pkg INT=0, @recv VARCHAR(200)='', @ridV VARCHAR(50)='', @pRidV VARCHAR(50)='', @lRidV VARCHAR(50)='', @uRidV VARCHAR(50)='', @rem VARCHAR(MAX)='', @rto BIT=0, @amt DECIMAL(18,2)=0, @lat VARCHAR(50)='0', @long VARCHAR(50)='0', @partsXml XML=NULL;
            
            SELECT @dId=DocketId, @dSuf=DocketSuffix, @isDel=IsDelivered, @pkg=DeliveredPkgs, @recv=ReceiverName, @ridV=ReasonId, @pRidV=PartDeliveryReasonId, @lRidV=LateDeliveryReasonId, @uRidV=UndeliveredReasonId, @rem=Remark, @rto=IsRto, @amt=AmtCollected, @lat=Lat, @long=Long, @partsXml=XmlPartData FROM @DocketTable WHERE Idx = @i;

            -- Convert Reasons to INT (handling potential string formats like 'REASON_7')
            DECLARE @rid INT = CASE WHEN ISNUMERIC(@ridV)=1 THEN CAST(@ridV AS INT) WHEN CHARINDEX('_', @ridV)>0 THEN TRY_CAST(SUBSTRING(@ridV, CHARINDEX('_', @ridV)+1, 10) AS INT) ELSE 0 END;
            DECLARE @pRid INT = CASE WHEN ISNUMERIC(@pRidV)=1 THEN CAST(@pRidV AS INT) WHEN CHARINDEX('_', @pRidV)>0 THEN TRY_CAST(SUBSTRING(@pRidV, CHARINDEX('_', @pRidV)+1, 10) AS INT) ELSE 0 END;
            DECLARE @lRid INT = CASE WHEN ISNUMERIC(@lRidV)=1 THEN CAST(@lRidV AS INT) WHEN CHARINDEX('_', @lRidV)>0 THEN TRY_CAST(SUBSTRING(@lRidV, CHARINDEX('_', @lRidV)+1, 10) AS INT) ELSE 0 END;
            DECLARE @uRid INT = CASE WHEN ISNUMERIC(@uRidV)=1 THEN CAST(@uRidV AS INT) WHEN CHARINDEX('_', @uRidV)>0 THEN TRY_CAST(SUBSTRING(@uRidV, CHARINDEX('_', @uRidV)+1, 10) AS INT) ELSE 0 END;

            /* -- 1. Auto-Complete Logic
            IF @isDel = 0 AND @uRid = 0
            BEGIN
                DECLARE @totalPkgs INT, @prevDelivered INT;
                SELECT @totalPkgs = ISNULL(D.Packages, 0), @prevDelivered = ISNULL(DS.DeliveredPackages, 0)
                FROM CL_Docket D INNER JOIN CL_Docket_Summary DS ON D.DocketId = DS.DocketId WHERE D.DocketId = @dId;

                IF (@prevDelivered + @pkg) >= @totalPkgs
                BEGIN
                    DECLARE @partsComplete BIT = 1;
                    IF @partsXml.exist('DeliverPart') = 1
                    BEGIN
                         DELETE FROM @tempParts;
                         INSERT INTO @tempParts SELECT T.c.value('PartId[1]','INT'), T.c.value('InvoiceId[1]','INT'), T.c.value('TotalQty[1]','INT'), T.c.value('DeliveredQty[1]','INT') FROM @partsXml.nodes('DeliverPart') AS T(c);
                         IF EXISTS (SELECT 1 FROM @tempParts p WHERE (p.dQty + (SELECT ISNULL(SUM(DeliveredQty), 0) FROM CL_Drs_Detail_Part WHERE DocketId=@dId AND PartId=p.pId)) < p.tQty) SET @partsComplete = 0;
                         DELETE FROM @tempParts;
                    END
                    IF @partsComplete = 1 BEGIN SET @isDel = 1; SET @pRid = 0; END
                END
            END */

            PRINT 'Docket ' + CAST(@dId AS VARCHAR) + ': isDel=' + CAST(@isDel AS VARCHAR) + ', pRid=' + CAST(@pRid AS VARCHAR) + ', pkg=' + CAST(@pkg AS VARCHAR);

            DECLARE @stockType VARCHAR(20) = CASE WHEN @uRid > 0 THEN 'UnDelivered' WHEN (@pRid > 0 OR @rid > 0) AND @isDel=0 THEN 'Part Delivery' ELSE 'Delivered' END;
            DECLARE @stockTypeId INT = CASE WHEN @uRid > 0 THEN 7 WHEN (@pRid > 0 OR @rid > 0) AND @isDel=0 THEN 4 ELSE 6 END;
            DECLARE @statusId INT = CASE WHEN @uRid > 0 THEN 9 WHEN (@pRid > 0 OR @rid > 0) AND @isDel=0 THEN 7 ELSE 6 END;
            DECLARE @totalInvoiceAmt DECIMAL(18,2) = (SELECT ISNULL(SUM(PartAmount), 0) FROM CL_Docket_Invoice_Part WHERE DocketId = @dId);

            -- Use the generic ReasonId if specific ones are 0
            DECLARE @finalReasonId INT = CASE WHEN @uRid > 0 THEN @uRid WHEN @pRid > 0 THEN @pRid ELSE @rid END;

            -- Fetch previous state to handle idempotency
            DECLARE @prevIsClosed BIT=NULL, @prevAmt DECIMAL(18,2)=0, @prevPkg INT=0;
            SELECT @prevIsClosed = IsClosed, @prevAmt = ISNULL(AmountCollected, 0), @prevPkg = ISNULL(DeliveredPackages, 0)
            FROM CL_Drs_Detail WHERE DrsId = @DrsId AND DocketId = @dId AND DocketSuffix = @dSuf;

            -- Updates & Inserts (Idempotent)
            IF @prevIsClosed = 1
            BEGIN
                -- 2nd Call (Async): Update location-related fields + reasons if they were missing or provided
                UPDATE CL_Drs_Detail SET 
                    DeliveryPersonName = CASE WHEN ISNULL(@recv,'') <> '' THEN @recv ELSE DeliveryPersonName END,
                    PartDeliveryReasonId = CASE WHEN @statusId=7 AND (PartDeliveryReasonId=0 OR @finalReasonId>0) THEN @finalReasonId ELSE PartDeliveryReasonId END,
                    UndeliveredReasonId = CASE WHEN @statusId=9 AND (UndeliveredReasonId=0 OR @finalReasonId>0) THEN @finalReasonId ELSE UndeliveredReasonId END,
                    Remark = CASE WHEN ISNULL(@rem,'') <> '' THEN @rem ELSE Remark END
                WHERE DrsId = @DrsId AND DocketId = @dId AND DocketSuffix = @dSuf;

                UPDATE CL_Docket_Summary SET 
                    DeliveryPersonName = CASE WHEN ISNULL(@recv,'') <> '' THEN @recv ELSE DeliveryPersonName END,
                    DeliveryDate = CASE WHEN @isDel=1 AND DeliveryDate IS NULL THEN GETDATE() ELSE DeliveryDate END,
                    StatusId = CASE WHEN @statusId <> StatusId AND @statusId <> 6 THEN @statusId ELSE StatusId END 
                WHERE DocketId = @dId AND DocketSuffix = @dSuf;
            END
            ELSE
            BEGIN
                -- 1st Call (Initial): Primary update with increments
                UPDATE CL_Drs_Detail SET 
                    IsDelivered = @isDel, 
                    DeliveryDate = GETDATE(), 
                    DeliveryTime = CONVERT(TIME, GETDATE()), 
                    DeliveredPackages = @pkg, 
                    DeliveryPersonName = @recv, 
                    PartDeliveryReasonId = CASE WHEN @statusId=7 THEN @finalReasonId ELSE PartDeliveryReasonId END, 
                    LateDeliveryReasonId = CASE WHEN @lRid > 0 THEN @lRid ELSE LateDeliveryReasonId END, 
                    UndeliveredReasonId = CASE WHEN @statusId=9 THEN @finalReasonId ELSE UndeliveredReasonId END, 
                    Remark = @rem, 
                    IsRTO = @rto, 
                    AmountCollected = ISNULL(AmountCollected, 0) + ISNULL(@amt, 0), 
                    PendingAmount = @totalInvoiceAmt - (ISNULL(AmountCollected, 0) + ISNULL(@amt, 0)), 
                    IsClosed = 1 
                WHERE DrsId = @DrsId AND DocketId = @dId AND DocketSuffix = @dSuf;

                UPDATE CL_Docket_Summary SET 
                    IsDelivered = @isDel, 
                    DeliveredPackages = DeliveredPackages + @pkg, 
                    UnderDrs = 0, 
                    StockType = @stockType, 
                    StockTypeId = @stockTypeId, 
                    DeliveryDate = CASE WHEN @isDel=1 THEN GETDATE() ELSE DeliveryDate END, 
                    DeliveryPersonName = @recv, 
                    StatusId = @statusId, 
                    DocketStatus = @stockType 
                WHERE DocketId = @dId AND DocketSuffix = @dSuf;

                INSERT INTO CL_Docket_Status (DocketId, DocketSuffix, StatueDate, Status, EntryDate, LocationId, StatusId, Latitude, Longitude, Remark) 
                VALUES (@dId, @dSuf, GETDATE(), @stockType, GETDATE(), @DrsLocationId, @statusId, @lat, @long, @rem);
            END

            -- 3. Piece-Level Delivery Logic (MERGE handles Lat/Lon updates natively)
            IF @isDel = 1
            BEGIN
                -- MERGE for Full Delivery (Targeting ALL parts for this docket)
                MERGE CL_Drs_Detail_Part AS target
                USING (
                    SELECT @DrsId as DrsId, @dId as DocketId, @dSuf as DocketSuffix, InvoiceId, PartId, MAX(PartName) as PartName, SUM(Quantity) as TotalQty, SUM(Quantity) as DeliveredQty
                    FROM CL_Docket_Invoice_Part 
                    WHERE DocketId = @dId
                    GROUP BY InvoiceId, PartId
                ) AS source
                ON (target.DrsId = source.DrsId AND target.DocketId = source.DocketId AND target.InvoiceId = source.InvoiceId AND target.PartId = source.PartId)
                WHEN MATCHED THEN
                    UPDATE SET 
                        Latitude = CASE WHEN ISNULL(TRY_CAST(@lat AS FLOAT), 0) <> 0 THEN @lat ELSE target.Latitude END,
                        Longitude = CASE WHEN ISNULL(TRY_CAST(@long AS FLOAT), 0) <> 0 THEN @long ELSE target.Longitude END,
                        DeliveredQty = source.DeliveredQty
                WHEN NOT MATCHED THEN
                    INSERT (DrsId, DocketId, DocketSuffix, InvoiceId, PartId, PartName, TotalQty, DeliveredQty, DriverName, DriverPhone, VehicleNo, Latitude, Longitude, EntryDate)
                    VALUES (@DrsId, @dId, @dSuf, source.InvoiceId, source.PartId, source.PartName, source.TotalQty, source.DeliveredQty, @DrsDriverName, @DrsDriverPhone, @DrsVehicleNo, @lat, @long, GETDATE());
            END
            ELSE IF @partsXml.exist('DeliverPart') = 1
            BEGIN
                -- MERGE for Partial Delivery (Targeting specific parts in XML)
                ;WITH CTE_PartialParts AS (
                    SELECT 
                        T.c.value('InvoiceId[1]','BIGINT') as InvoiceId,
                        T.c.value('PartId[1]','INT') as PartId,
                        T.c.value('PartName[1]','VARCHAR(200)') as PartName,
                        T.c.value('TotalQty[1]','DECIMAL(18,2)') as TotalQty,
                        T.c.value('DeliveredQty[1]','DECIMAL(18,2)') as DeliveredQty
                    FROM @partsXml.nodes('DeliverPart') AS T(c)
                )
                MERGE CL_Drs_Detail_Part AS target
                USING (
                    SELECT InvoiceId, PartId, MAX(ISNULL(PartName, '')) as PartName, SUM(TotalQty) as TotalQty, SUM(DeliveredQty) as DeliveredQty
                    FROM CTE_PartialParts
                    WHERE DeliveredQty > 0
                    GROUP BY InvoiceId, PartId
                ) AS source
                ON (target.DrsId = @DrsId AND target.DocketId = @dId AND target.InvoiceId = source.InvoiceId AND target.PartId = source.PartId)
                WHEN MATCHED THEN
                    UPDATE SET 
                        Latitude = CASE WHEN ISNULL(TRY_CAST(@lat AS FLOAT), 0) <> 0 THEN @lat ELSE target.Latitude END,
                        Longitude = CASE WHEN ISNULL(TRY_CAST(@long AS FLOAT), 0) <> 0 THEN @long ELSE target.Longitude END,
                        DeliveredQty = source.DeliveredQty
                WHEN NOT MATCHED THEN
                    INSERT (DrsId, DocketId, DocketSuffix, InvoiceId, PartId, PartName, TotalQty, DeliveredQty, DriverName, DriverPhone, VehicleNo, Latitude, Longitude, EntryDate)
                    VALUES (@DrsId, @dId, @dSuf, source.InvoiceId, source.PartId, source.PartName, source.TotalQty, source.DeliveredQty, @DrsDriverName, @DrsDriverPhone, @DrsVehicleNo, @lat, @long, GETDATE());
            END

            -- Collection History Upsert
            IF @partsXml.exist('DeliverPart') = 1
            BEGIN
                ;WITH CTE_Coll AS (
                    SELECT 
                        T.c.value('InvoiceId[1]','BIGINT') as InvoiceId,
                        T.c.value('PartId[1]','INT') as PartId,
                        T.c.value('PartName[1]','VARCHAR(200)') as PartName,
                        T.c.value('CollectedAmount[1]','DECIMAL(18,2)') as CollectedAmount
                    FROM @partsXml.nodes('DeliverPart') AS T(c)
                )
                MERGE CL_Drs_Collection_History AS target
                USING (
                    SELECT InvoiceId, PartId, MAX(ISNULL(PartName, '')) as PartName, SUM(CollectedAmount) as CollectedAmount
                    FROM CTE_Coll
                    WHERE CollectedAmount > 0
                    GROUP BY InvoiceId, PartId
                ) AS source
                ON (target.DrsId = @DrsId AND target.DocketId = @dId AND target.InvoiceId = source.InvoiceId AND target.PartId = source.PartId)
                WHEN MATCHED THEN
                    UPDATE SET 
                        Latitude = CASE WHEN ISNULL(TRY_CAST(@lat AS FLOAT), 0) <> 0 THEN @lat ELSE target.Latitude END,
                        Longitude = CASE WHEN ISNULL(TRY_CAST(@long AS FLOAT), 0) <> 0 THEN @long ELSE target.Longitude END,
                        CollectedAmount = source.CollectedAmount
                WHEN NOT MATCHED THEN
                    INSERT (DrsId, DocketId, DocketSuffix, InvoiceId, PartId, PartName, CollectedAmount, UpdateBy, CollectionDate, DriverName, DriverPhone, VehicleNo, Latitude, Longitude) 
                    VALUES (@DrsId, @dId, @dSuf, source.InvoiceId, source.PartId, source.PartName, source.CollectedAmount, @UpdateBy, GETDATE(), @DrsDriverName, @DrsDriverPhone, @DrsVehicleNo, @lat, @long);
            END
            ELSE IF ISNULL(@amt, 0) > 0
            BEGIN
                IF EXISTS (SELECT 1 FROM CL_Drs_Collection_History WHERE DrsId = @DrsId AND DocketId = @dId)
                BEGIN
                    UPDATE CL_Drs_Collection_History SET 
                        Latitude = CASE WHEN ISNULL(TRY_CAST(@lat AS FLOAT), 0) <> 0 THEN @lat ELSE Latitude END,
                        Longitude = CASE WHEN ISNULL(TRY_CAST(@long AS FLOAT), 0) <> 0 THEN @long ELSE Longitude END,
                        CollectedAmount = @amt
                    WHERE DrsId = @DrsId AND DocketId = @dId;
                END
                ELSE
                BEGIN
                    INSERT INTO CL_Drs_Collection_History (DrsId, DocketId, DocketSuffix, CollectedAmount, UpdateBy, CollectionDate, DriverName, DriverPhone, VehicleNo, Latitude, Longitude) 
                    VALUES (@DrsId, @dId, @dSuf, @amt, @UpdateBy, GETDATE(), @DrsDriverName, @DrsDriverPhone, @DrsVehicleNo, @lat, @long);
                END
            END

            SET @i = @i + 1;
        END

        SELECT 1 AS IsSuccess, 'DRS Closed Successfully' AS Message;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO


-- 4. New SP for Services
CREATE OR ALTER PROCEDURE [dbo].[Usp_Api_GetServices]
AS
BEGIN
    SELECT CodeId, CodeDescription FROM CL_Master_General WHERE CodeTypeId = 16 AND IsActive = 1;
END;
GO
