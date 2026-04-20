USE [MKFoods]
GO

/****** Object:  StoredProcedure [dbo].[Usp_Api_CloseDrs]    Script Date: 10-04-2026 11:40:00 ******/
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

        -- 1. Update DRS Header
        UPDATE CL_Drs_Header
        SET EndKm = @EndKm, UpdateBy = @UpdateBy, UpdateDate = GETDATE(), IsUpdated = 1
        WHERE DrsId = @DrsId;

        -- Get DRS Header info for Status updates
        DECLARE @DrsDriverName VARCHAR(100), @DrsDriverPhone VARCHAR(20), @DrsVehicleNo VARCHAR(20), @DrsLocationId INT;
        SELECT 
            @DrsDriverName = ISNULL(FirstDriverName, ''), 
            @DrsDriverPhone = ISNULL(FirstDriverMobileNo, ''), 
            @DrsVehicleNo = ISNULL(VehicleNo, ''),
            @DrsLocationId = LocationId
        FROM CL_Drs_Header WHERE DrsId = @DrsId;

        -- 2. Extract Docket Details from XML
        DECLARE @DocketTable TABLE (
            Id INT IDENTITY(1,1),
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
            ISNULL(T.c.value('PersonName[1]', 'VARCHAR(200)'), ''), 
            ISNULL(T.c.value('PartDeliveryReasonId[1]', 'INT'), 0),
            ISNULL(T.c.value('LateDeliveryReasonId[1]', 'INT'), 0),
            ISNULL(T.c.value('UndeliveredReasonId[1]', 'INT'), 0),
            ISNULL(T.c.value('Remark[1]', 'VARCHAR(MAX)'), ''),
            ISNULL(T.c.value('IsRto[1]', 'BIT'), 0),
            ISNULL(T.c.value('AmountCollected[1]', 'DECIMAL(18,2)'), 0),
            T.c.value('Latitude[1]', 'VARCHAR(50)'),
            T.c.value('Longitude[1]', 'VARCHAR(50)'),
            T.c.query('.') 
        FROM @XmlDocketDetails.nodes('DrsClose/DocketDetails/DrsDocket') AS T(c);

        -- 3. Loop through dockets and update
        DECLARE @i INT = 1, @Count INT = (SELECT COUNT(*) FROM @DocketTable);
        WHILE @i <= @Count
        BEGIN
            DECLARE @dId BIGINT, @dSuf VARCHAR(5), @isDel BIT, @pkg INT, @recv VARCHAR(200), @pRes INT, @lRes INT, @uRes INT, @rem VARCHAR(MAX), @rto BIT, @amt DECIMAL(18,2), @lat VARCHAR(50), @long VARCHAR(50), @partsXml XML;
            
            SELECT @dId = DocketId, @dSuf = DocketSuffix, @isDel = IsDelivered, @pkg = DeliveredPkgs, @recv = ReceiverName, @pRes = PartReasonId, @lRes = LateReasonId, @uRes = UndelReasonId, @rem = Remark, @rto = IsRto, @amt = AmtCollected, @lat = Lat, @long = Long, @partsXml = XmlPartData
            FROM @DocketTable WHERE Id = @i;

            -- Calculate proportional charges
            DECLARE @TotalFreight DECIMAL(18,2) = 0, @TotalBrokerage DECIMAL(18,2) = 0, @TotalDktPkgs INT = 1;
            DECLARE @AllocFreight DECIMAL(18,2) = 0, @AllocBrokerage DECIMAL(18,2) = 0;

            SELECT @TotalFreight = ISNULL(Freight, 0) FROM CL_Docket_Charge WHERE DocketId = @dId;
            SELECT @TotalBrokerage = ISNULL(ChargeAmount, 0) FROM CL_Docket_Charge_Detail WHERE DocketId = @dId AND ChargeCode = 64;
            SELECT @TotalDktPkgs = ISNULL(Packages, 1) FROM CL_Docket WHERE DocketId = @dId;

            IF @TotalDktPkgs > 0
            BEGIN
                SET @AllocFreight = (@TotalFreight / @TotalDktPkgs) * @pkg;
                SET @AllocBrokerage = (@TotalBrokerage / @TotalDktPkgs) * @pkg;
            END

            -- Update DRS Detail
            UPDATE CL_Drs_Detail
            SET 
                IsDelivered = @isDel,
                DeliveryDate = CASE WHEN @isDel = 1 THEN GETDATE() ELSE DeliveryDate END,
                DeliveredPackages = @pkg,
                ReceiverName = @recv,
                Remark = @rem,
                PartDeliveryReasonId = CASE WHEN @pRes > 0 THEN @pRes ELSE PartDeliveryReasonId END,
                LateDeliveryReasonId = CASE WHEN @lRes > 0 THEN @lRes ELSE LateDeliveryReasonId END,
                UndeliveredReasonId = CASE WHEN @uRes > 0 THEN @uRes ELSE UndeliveredReasonId END,
                IsRTO = @rto,
                AmountCollected = @amt,
                Lat = @lat,
                Long = @long
            WHERE DrsId = @DrsId AND DocketId = @dId AND DocketSuffix = @dSuf;

            -- Update Docket Summary / LifeCycle
            UPDATE CL_Docket_Summary
            SET 
                IsDelivered = @isDel,
                DeliveryDate = CASE WHEN @isDel = 1 THEN GETDATE() ELSE DeliveryDate END,
                ReceiverName = @recv,
                CurrentLocationId = CASE WHEN @isDel = 1 THEN @DrsLocationId ELSE CurrentLocationId END
            WHERE DocketId = @dId AND DocketSuffix = @dSuf;

            -- Add Status History Row
            INSERT INTO CL_Docket_Status (DocketId, DocketSuffix, StatusId, StatusDate, LocationId, Remarks, EntryBy, EntryDate)
            VALUES (@dId, @dSuf, CASE WHEN @isDel = 1 THEN 7 ELSE 6 END, GETDATE(), @DrsLocationId, @rem, @UpdateBy, GETDATE());

            -- Collection History with Freight/Brokerage
            IF @partsXml.exist('DrsDocket/DeliverPart') = 1
            BEGIN
                DELETE FROM CL_Drs_Collection_History WHERE DrsId = @DrsId AND DocketId = @dId AND DocketSuffix = @dSuf;
                
                INSERT INTO CL_Drs_Collection_History (
                    DrsId, DocketId, DocketSuffix, InvoiceId, PartId, PartName, CollectedAmount, 
                    UpdateBy, CollectionDate, DriverName, DriverPhone, VehicleNo, Latitude, Longitude, 
                    FreightAllocated, BrokerageAllocated
                ) 
                SELECT 
                    @DrsId, @dId, @dSuf, 
                    T.c.value('InvoiceId[1]','INT'), 
                    T.c.value('PartId[1]','INT'), 
                    ISNULL(T.c.value('PartName[1]','VARCHAR(200)'), ''), 
                    T.c.value('CollectedAmount[1]','DECIMAL(18,2)'), 
                    @UpdateBy, GETDATE(), @DrsDriverName, @DrsDriverPhone, @DrsVehicleNo, @lat, @long, 
                    0, 0 
                FROM @partsXml.nodes('DrsDocket/DeliverPart') AS T(c) 
                WHERE T.c.value('CollectedAmount[1]', 'DECIMAL(18,2)') > 0;
                
                IF @AllocFreight > 0 OR @AllocBrokerage > 0
                BEGIN
                    UPDATE TOP(1) CL_Drs_Collection_History 
                    SET FreightAllocated = @AllocFreight, BrokerageAllocated = @AllocBrokerage 
                    WHERE DrsId = @DrsId AND DocketId = @dId AND DocketSuffix = @dSuf;
                END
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
END
GO
