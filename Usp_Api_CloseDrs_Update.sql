USE [MKFoods]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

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
        SELECT @DrsDriverName = FirstDriverName, @DrsDriverPhone = FirstDriverMobileNo, @DrsVehicleNo = VehicleNo, @DrsLocationId = @UpdateBy
        FROM CL_Drs_Header WHERE DrsId = @DrsId;

        -- B. Prepare Temp Table for Dockets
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
            T.c.value('(*:DocketId)[1]', 'BIGINT'),
            ISNULL(T.c.value('(*:DocketSuffix)[1]', 'VARCHAR(5)'), '.'),
            ISNULL(T.c.value('(*:IsDelivered)[1]', 'BIT'), 0),
            ISNULL(T.c.value('(*:DeliveredPackages)[1]', 'INT'), 0),
            ISNULL(T.c.value('(*:ReceiverName)[1]', 'VARCHAR(200)'), ISNULL(T.c.value('(*:PersonName)[1]', 'VARCHAR(200)'), '')),
            T.c.value('(*:ReasonId)[1]', 'VARCHAR(50)'),
            T.c.value('(*:PartDeliveryReasonId)[1]', 'VARCHAR(50)'),
            T.c.value('(*:LateDeliveryReasonId)[1]', 'VARCHAR(50)'),
            T.c.value('(*:UndeliveredReasonId)[1]', 'VARCHAR(50)'),
            ISNULL(T.c.value('(*:Remark)[1]', 'VARCHAR(MAX)'), ''),
            ISNULL(T.c.value('(*:IsRto)[1]', 'BIT'), 0),
            ISNULL(T.c.value('(*:AmountCollected)[1]', 'DECIMAL(18,2)'), 0),
            T.c.value('(*:Latitude)[1]', 'VARCHAR(50)'),
            T.c.value('(*:Longitude)[1]', 'VARCHAR(50)'),
            T.c.query('DeliverPart')
        FROM @XmlDocketDetails.nodes('//*:DrsDocket') AS T(c);

        DECLARE @i INT = 1, @Count INT = (SELECT COUNT(*) FROM @DocketTable);

        WHILE @i <= @Count
        BEGIN
            DECLARE @dId BIGINT, @dSuf VARCHAR(5), @isDel BIT, @pkg INT, @recv VARCHAR(200), @ridV VARCHAR(50), @pRidV VARCHAR(50), @lRidV VARCHAR(50), @uRidV VARCHAR(50), @rem VARCHAR(MAX), @rto BIT, @amt DECIMAL(18,2), @lat VARCHAR(50), @long VARCHAR(50), @partsXml XML;
            
            SELECT @dId = DocketId, @dSuf = DocketSuffix, @isDel = IsDelivered, @pkg = DeliveredPkgs, @recv = ReceiverName, @ridV = ReasonId, @pRidV = PartDeliveryReasonId, @lRidV = LateDeliveryReasonId, @uRidV = UndeliveredReasonId, @rem = Remark, @rto = IsRto, @amt = AmtCollected, @lat = Lat, @long = Long, @partsXml = XmlPartData FROM @DocketTable WHERE Idx = @i;

            DECLARE @rid INT = CASE WHEN ISNUMERIC(@ridV)=1 THEN CAST(@ridV AS INT) WHEN CHARINDEX('_', @ridV)>0 THEN TRY_CAST(SUBSTRING(@ridV, CHARINDEX('_', @ridV)+1, 10) AS INT) ELSE 0 END;
            DECLARE @pRid INT = CASE WHEN ISNUMERIC(@pRidV)=1 THEN CAST(@pRidV AS INT) WHEN CHARINDEX('_', @pRidV)>0 THEN TRY_CAST(SUBSTRING(@pRidV, CHARINDEX('_', @pRidV)+1, 10) AS INT) ELSE 0 END;
            DECLARE @lRid INT = CASE WHEN ISNUMERIC(@lRidV)=1 THEN CAST(@lRidV AS INT) WHEN CHARINDEX('_', @lRidV)>0 THEN TRY_CAST(SUBSTRING(@lRidV, CHARINDEX('_', @lRidV)+1, 10) AS INT) ELSE 0 END;
            DECLARE @uRid INT = CASE WHEN ISNUMERIC(@uRidV)=1 THEN CAST(@uRidV AS INT) WHEN CHARINDEX('_', @uRidV)>0 THEN TRY_CAST(SUBSTRING(@uRidV, CHARINDEX('_', @uRidV)+1, 10) AS INT) ELSE 0 END;

            DECLARE @statusId INT = CASE WHEN @uRid > 0 THEN 9 WHEN (@pRid > 0 OR @rid > 0) AND @isDel=0 THEN 7 ELSE 6 END;
            DECLARE @stockType VARCHAR(20) = CASE WHEN @statusId = 9 THEN 'UnDelivered' WHEN @statusId = 7 THEN 'Part Delivery' ELSE 'Delivered' END;
            DECLARE @stockTypeId INT = CASE WHEN @statusId = 9 THEN 7 WHEN @statusId = 7 THEN 4 ELSE 6 END;
            
            DECLARE @finalReasonId INT = CASE WHEN @uRid > 0 THEN @uRid WHEN @pRid > 0 THEN @pRid ELSE @rid END;
            DECLARE @totalInvoiceAmt DECIMAL(18,2) = ISNULL((SELECT SUM(PartAmount) FROM CL_Docket_Invoice_Part WHERE DocketId = @dId), 0);

            DECLARE @matchedSuf VARCHAR(5) = NULL;
            SELECT @matchedSuf = DocketSuffix FROM CL_Drs_Detail WHERE DrsId = @DrsId AND DocketId = @dId AND ISNULL(NULLIF(DocketSuffix, ''), '.') = ISNULL(NULLIF(@dSuf, ''), '.');

            IF @matchedSuf IS NOT NULL
            BEGIN
                -- Update CL_Drs_Detail
                UPDATE CL_Drs_Detail SET
                    IsDelivered = @isDel,
                    DeliveryDate = GETDATE(),
                    DeliveryTime = CONVERT(TIME, GETDATE()),
                    DeliveredPackages = @pkg,
                    DeliveryPersonName = @recv,
                    PartDeliveryReasonId = CASE WHEN @statusId=7 THEN @finalReasonId ELSE PartDeliveryReasonId END,
                    UndeliveredReasonId = CASE WHEN @statusId=9 THEN @finalReasonId ELSE UndeliveredReasonId END,
                    Remark = @rem,
                    IsRTO = @rto,
                    AmountCollected = ISNULL(AmountCollected, 0) + ISNULL(@amt, 0),
                    PendingAmount = @totalInvoiceAmt - (ISNULL(AmountCollected, 0) + ISNULL(@amt, 0)),
                    IsClosed = 1
                WHERE DrsId = @DrsId AND DocketId = @dId AND DocketSuffix = @matchedSuf;

                -- Update CL_Docket_Summary
                UPDATE CL_Docket_Summary SET
                    IsDelivered = @isDel,
                    DeliveredPackages = ISNULL(DeliveredPackages, 0) + @pkg,
                    UnderDrs = 0,
                    StockType = @stockType,
                    StockTypeId = @stockTypeId,
                    DeliveryDate = CASE WHEN @isDel=1 THEN GETDATE() ELSE DeliveryDate END,
                    DeliveryPersonName = @recv,
                    StatusId = @statusId,
                    DocketStatus = @stockType
                WHERE DocketId = @dId AND DocketSuffix = @matchedSuf;

                -- Update Status History
                INSERT INTO CL_Docket_Status (DocketId, DocketSuffix, StatueDate, Status, EntryDate, LocationId, StatusId, Latitude, Longitude, Remark)
                VALUES (@dId, @matchedSuf, GETDATE(), @stockType, GETDATE(), @DrsLocationId, @statusId, @lat, @long, @rem);

                -- Collection History logic (Idempotent merge)
                IF ISNULL(@amt, 0) > 0
                BEGIN
                    MERGE CL_Drs_Collection_History AS target
                    USING (SELECT @DrsId as DrsId, @dId as DocketId, @matchedSuf as DocketSuffix) AS source
                    ON (target.DrsId = source.DrsId AND target.DocketId = source.DocketId AND target.DocketSuffix = source.DocketSuffix)
                    WHEN MATCHED THEN
                        UPDATE SET CollectedAmount = target.CollectedAmount + @amt, UpdateBy = @UpdateBy, CollectionDate = GETDATE(), Latitude = @lat, Longitude = @long
                    WHEN NOT MATCHED THEN
                        INSERT (DrsId, DocketId, DocketSuffix, CollectedAmount, UpdateBy, CollectionDate, DriverName, DriverPhone, VehicleNo, Latitude, Longitude)
                        VALUES (@DrsId, @dId, @matchedSuf, @amt, @UpdateBy, GETDATE(), @DrsDriverName, @DrsDriverPhone, @DrsVehicleNo, @lat, @long);
                END
            END--matchedSuf not null

            SET @i = @i + 1;
        END

        SELECT 1 AS IsSuccess, 'DRS Updated Successfully' AS Message;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        SELECT 0 AS IsSuccess, ERROR_MESSAGE() AS Message;
    END CATCH
END;
GO
