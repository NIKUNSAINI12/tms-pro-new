-- =============================================
-- Final Script to Insert 2 DRS and multiple dockets
-- =============================================

USE [MKFoods]
GO

SET NOCOUNT ON;

BEGIN TRANSACTION;

BEGIN TRY
    -- 1. Configuration
    DECLARE @LocationId INT = 1;
    DECLARE @CityId INT = 1;
    DECLARE @CustomerId INT = 1;
    DECLARE @CompanyId INT = 1;
    DECLARE @VendorId INT = 1;
    DECLARE @StatusId INT = 1; -- Booked
    DECLARE @StockTypeId INT = 4;
    DECLARE @TransportModeId INT = 1;
    DECLARE @PaybasId INT = 1;
    DECLARE @ServiceTypeId INT = 1;

    -- Generate unique IDs
    DECLARE @StartDocketId BIGINT;
    SELECT @StartDocketId = ISNULL(MAX(DocketId), 0) + 200 FROM dbo.CL_Docket;

    DECLARE @StartDrsId BIGINT;
    SELECT @StartDrsId = ISNULL(MAX(DrsId), 0) + 200 FROM dbo.CL_Drs_Header;

    DECLARE @StartInvoiceId BIGINT = 60000;

    -- 2. Insert DRS 1 (DRS-AUTO-301)
    DECLARE @DrsId1 BIGINT = @StartDrsId + 1;
    DECLARE @DrsNo1 VARCHAR(30) = 'DRS-AUTO-301';
    
    INSERT INTO CL_Drs_Header (DrsId, DrsNo, DrsDate, LocationId, VendorId, FirstDriverName, FirstDriverMobileNo, VehicleNo, IsUpdated, TotalDocket, TotalPackages, TotalActualWeight, BookedBy, CompanyId)
    VALUES (@DrsId1, @DrsNo1, GETDATE(), @LocationId, @VendorId, 'Test Driver 1', '9999911111', 'V-AUTO-01', 0, 3, 6, 60.00, 1, @CompanyId);

    -- 3. Insert Dockets for DRS 1
    DECLARE @i INT = 1;
    WHILE @i <= 3
    BEGIN
        DECLARE @DocketId BIGINT = @StartDocketId + @i;
        DECLARE @DocketNo VARCHAR(30) = 'D-AUTO-' + CAST(300 + @i AS VARCHAR(10));
        DECLARE @InvoiceId BIGINT = @StartInvoiceId + @i;

        INSERT INTO CL_Docket (
            DocketId, DocketNo, DocketDate, FromLocationId, ToLocationId, FromCityId, ToCityId, 
            TransportModeId, PaybasId, Edd, Packages, ActualWeight, ChargedWeight, BusinessTypeId,
            ServiceTypeId, BillLocationId, EntryBy, EntryDate, IsCancel, CompanyId
        )
        VALUES (
            @DocketId, @DocketNo, GETDATE(), @LocationId, @LocationId, @CityId, @CityId, 
            @TransportModeId, @PaybasId, DATEADD(DAY, 2, GETDATE()), 2, 20.00, 20.00, 1,
            @ServiceTypeId, 1, 1, GETDATE(), 0, @CompanyId
        );

        INSERT INTO CL_Docket_Detail (
            DocketId, ConsignorId, ConsigneeId, DocketDateTime, ConsignorName, ConsigneeName, 
            ConsignorCityId, ConsigneeCityId, ConsignorPincode, ConsigneePincode, IsVolumetric
        )
        VALUES (
            @DocketId, @CustomerId, @CustomerId, GETDATE(), 'Test Consignor', 'Test Consignee',
            @CityId, @CityId, '110001', '110001', 0
        );

        INSERT INTO CL_Docket_Summary (
            DocketId, DocketSuffix, ToLocationId, Packages, ActualWeight, ChargedWeight, 
            CurrentLocationId, DocketStatus, StockType, ArrivalPackages, ArrivalWeight, 
            StockTypeId, FlowTypeId, StatusId, IsAvailableForDRS, IsDelivered
        )
        VALUES (
            @DocketId, '.', @LocationId, 2, 20.00, 20.00, 
            @LocationId, 'Booked', 'Booking Stock', 2, 20.00, 
            4, 4, 1, 0, 0
        );

        INSERT INTO CL_Docket_Invoice (
            DocketId, InvoiceId, InvoiceNo, InvoiceDate, Packages, ActualWeight, ChargedWeight, TypeOfPackage
        )
        VALUES (
            @DocketId, @InvoiceId, 'INV-' + @DocketNo, GETDATE(), 2, 20.00, 20.00, 1
        );

        INSERT INTO CL_Drs_Detail (DrsId, DocketId, DocketSuffix, IsDelivered, DeliveredPackages, IsClosed, ArrivedPackages)
        VALUES (@DrsId1, @DocketId, '.', 0, 0, 0, 0);

        SET @i = @i + 1;
    END

    -- 4. Insert DRS 2 (DRS-AUTO-302)
    DECLARE @DrsId2 BIGINT = @StartDrsId + 2;
    DECLARE @DrsNo2 VARCHAR(30) = 'DRS-AUTO-302';
    
    INSERT INTO CL_Drs_Header (DrsId, DrsNo, DrsDate, LocationId, VendorId, FirstDriverName, FirstDriverMobileNo, VehicleNo, IsUpdated, TotalDocket, TotalPackages, TotalActualWeight, BookedBy, CompanyId)
    VALUES (@DrsId2, @DrsNo2, GETDATE(), @LocationId, @VendorId, 'Test Driver 2', '9999922222', 'V-AUTO-02', 0, 3, 6, 60.00, 1, @CompanyId);

    -- 5. Insert Dockets for DRS 2
    SET @i = 4;
    WHILE @i <= 6
    BEGIN
        DECLARE @DocketId2 BIGINT = @StartDocketId + @i;
        DECLARE @DocketNo2 VARCHAR(30) = 'D-AUTO-' + CAST(300 + @i AS VARCHAR(10));
        DECLARE @InvoiceId2 BIGINT = @StartInvoiceId + @i;

        INSERT INTO CL_Docket (
            DocketId, DocketNo, DocketDate, FromLocationId, ToLocationId, FromCityId, ToCityId, 
            TransportModeId, PaybasId, Edd, Packages, ActualWeight, ChargedWeight, BusinessTypeId,
            ServiceTypeId, BillLocationId, EntryBy, EntryDate, IsCancel, CompanyId
        )
        VALUES (
            @DocketId2, @DocketNo2, GETDATE(), @LocationId, @LocationId, @CityId, @CityId, 
            @TransportModeId, @PaybasId, DATEADD(DAY, 2, GETDATE()), 2, 20.00, 20.00, 1,
            @ServiceTypeId, 1, 1, GETDATE(), 0, @CompanyId
        );

        INSERT INTO CL_Docket_Detail (
            DocketId, ConsignorId, ConsigneeId, DocketDateTime, ConsignorName, ConsigneeName, 
            ConsignorCityId, ConsigneeCityId, ConsignorPincode, ConsigneePincode, IsVolumetric
        )
        VALUES (
            @DocketId2, @CustomerId, @CustomerId, GETDATE(), 'Test Consignor 2', 'Test Consignee 2',
            @CityId, @CityId, '110001', '110001', 0
        );

        INSERT INTO CL_Docket_Summary (
            DocketId, DocketSuffix, ToLocationId, Packages, ActualWeight, ChargedWeight, 
            CurrentLocationId, DocketStatus, StockType, ArrivalPackages, ArrivalWeight, 
            StockTypeId, FlowTypeId, StatusId, IsAvailableForDRS, IsDelivered
        )
        VALUES (
            @DocketId2, '.', @LocationId, 2, 20.00, 20.00, 
            @LocationId, 'Booked', 'Booking Stock', 2, 20.00, 
            4, 4, 1, 0, 0
        );

        INSERT INTO CL_Docket_Invoice (
            DocketId, InvoiceId, InvoiceNo, InvoiceDate, Packages, ActualWeight, ChargedWeight, TypeOfPackage
        )
        VALUES (
            @DocketId2, @InvoiceId2, 'INV-' + @DocketNo2, GETDATE(), 2, 20.00, 20.00, 1
        );

        INSERT INTO CL_Drs_Detail (DrsId, DocketId, DocketSuffix, IsDelivered, DeliveredPackages, IsClosed, ArrivedPackages)
        VALUES (@DrsId2, @DocketId2, '.', 0, 0, 0, 0);

        SET @i = @i + 1;
    END

    COMMIT TRANSACTION;
    PRINT 'SUCCESS: Inserted DRS and Dockets.';
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
    PRINT 'FAILURE: ' + @ErrorMessage;
END CATCH
GO
