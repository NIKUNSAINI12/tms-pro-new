-- =============================================
-- Final Robust Script to Insert 2 DRS and 6 Dockets
-- =============================================

USE [MKFoods]
GO

SET NOCOUNT ON;

BEGIN TRANSACTION;

BEGIN TRY
    -- 1. Configuration & ID Discovery
    DECLARE @LocId SMALLINT;
    SELECT TOP 1 @LocId = LocationId FROM CL_Master_Location ORDER BY LocationId;
    IF @LocId IS NULL SET @LocId = 1; 

    DECLARE @VenId INT;
    SELECT TOP 1 @VenId = VendorId FROM CL_Master_Vendor ORDER BY VendorId;
    IF @VenId IS NULL SET @VenId = 1;

    DECLARE @VehId INT;
    SELECT TOP 1 @VehId = VehicleId FROM CL_Master_Vehicle ORDER BY VehicleId;
    IF @VehId IS NULL SET @VehId = 1;

    DECLARE @CityId SMALLINT;
    SELECT TOP 1 @CityId = CityId FROM CL_Master_City ORDER BY CityId;
    IF @CityId IS NULL SET @CityId = 1;

    DECLARE @CompId TINYINT = 1;
    DECLARE @UserId SMALLINT = 1;
    DECLARE @StatusId INT = 1; -- Booked
    DECLARE @StockTypeId INT = 4;
    DECLARE @TransportModeId INT = 1;
    DECLARE @PaybasId INT = 1;
    DECLARE @ServiceTypeId INT = 1;

    -- Generate fresh IDs based on MAX
    DECLARE @StartDocketId BIGINT;
    SELECT @StartDocketId = ISNULL(MAX(DocketId), 0) + 500 FROM dbo.CL_Docket;

    DECLARE @StartDrsId BIGINT;
    SELECT @StartDrsId = ISNULL(MAX(DrsId), 0) + 500 FROM dbo.CL_Drs_Header;

    DECLARE @StartInvoiceId BIGINT = 100000;

    -- =============================================
    -- DRS 1 (DRS-FIX-501)
    -- =============================================
    DECLARE @DrsId1 BIGINT = @StartDrsId + 1;
    DECLARE @DrsNo1 VARCHAR(30) = 'DRS-FIX-501';
    
    INSERT INTO CL_Drs_Header (
        DrsId, DrsNo, DrsDate, ManualDrsNo, LocationId, IsBookedByBa, BookedBy, IsAdhoc, VendorId, VendorName, VehicleId, VehicleNo,
        VehicleTypeId, FtlTypeId, RegistrationDate, EngineNo, ChassisNo, RcBookNo, InsuranceValidityDate, FitnessValidityDate,
        PermitValidityDate, FirstDriverName, FirstDriverMobileNo, FirstDriverLicenseNo, FirstDriverLicenseIssueBy,
        FirstDriverLicenseValidityDate, StartKm, EndKm, OutgoingRemark, IsOverLoaded, WeightLoaded, CapacityUtilization,
        TotalDocket, TotalPackages, TotalActualWeight, ContractAmount, BalanceLocationId, AdvanceAmount, FinacialStatus,
        IsCancel, EntryBy, EntryDate, CompanyId, IsUpdated, OtherAmount, EwayBillNo, TransportModeId, IsOutCapacity
    ) VALUES (
        @DrsId1, @DrsNo1, GETDATE(), 'M-101', @LocId, 0, 0, 0, @VenId, 'Test Vendor', @VehId, 'MH-04-AB-1234',
        1, 1, GETDATE(), 'ENG-101', 'CHA-101', 'RC-101', DATEADD(YEAR, 1, GETDATE()), DATEADD(YEAR, 1, GETDATE()),
        DATEADD(YEAR, 1, GETDATE()), 'Driver One', '9890011111', 'LIC-101', 'RTO',
        DATEADD(YEAR, 5, GETDATE()), 1000, 0, 'Test DRS 1', 0, 60.0, 50.0,
        3, 6, 60.0, 1000.0, @LocId, 0, 0,
        0, @UserId, GETDATE(), @CompId, 0, 0, 'EWAY-101', 1, 0
    );

    -- Insert 3 Dockets for DRS 1
    DECLARE @i INT = 1;
    WHILE @i <= 3
    BEGIN
        DECLARE @DocketId BIGINT = @StartDocketId + @i;
        DECLARE @DocketNo VARCHAR(30) = 'D-FIX-' + CAST(500 + @i AS VARCHAR(10));
        DECLARE @InvoiceId BIGINT = @StartInvoiceId + @i;

        INSERT INTO CL_Docket (
            DocketId, DocketNo, DocketDate, FromLocationId, ToLocationId, FromCityId, ToCityId, TransportModeId,
            PaybasId, Edd, Packages, ActualWeight, ChargedWeight, BusinessTypeId, ServiceTypeId, BillLocationId,
            EntryBy, EntryDate, IsCancel, CompanyId
        ) VALUES (
            @DocketId, @DocketNo, GETDATE(), @LocId, @LocId, @CityId, @CityId, 1,
            1, DATEADD(DAY, 2, GETDATE()), 2, 20.00, 20.00, 1, 1, @LocId,
            @UserId, GETDATE(), 0, @CompId
        );

        INSERT INTO CL_Docket_Detail (
            DocketId, ConsignorId, ConsigneeId, ConsignorName, ConsigneeName, DocketDateTime, 
            ConsignorPincode, ConsigneePincode, ConsignorCityId, ConsigneeCityId,
            PickupDeliveryTypeId, LoadTypeId, IndustryId, DivisionId, IsLocal, IsOda, IsDeferment, IsVolumetric
        ) VALUES (
            @DocketId, 1, 1, 'Consignor ' + CAST(@i AS VARCHAR(10)), 'Consignee ' + CAST(@i AS VARCHAR(10)), GETDATE(),
            '110001', '110001', @CityId, @CityId,
            1, 1, 1, 1, 0, 0, 0, 0
        );

        INSERT INTO CL_Docket_Summary (
            DocketId, DocketSuffix, ToLocationId, Packages, ActualWeight, ChargedWeight, CurrentLocationId, 
            LoadingSheetStatus, ManifestStatus, PrsStatus, IsAvailableForDRS, IsDelivered, StatusId, StockTypeId, FlowTypeId,
            StockType, DocketStatus
        ) VALUES (
            @DocketId, '.', @LocId, 2, 20.00, 20.00, @LocId, 
            0, 0, 0, 1, 0, 1, 4, 4,
            'Booking Stock', 'Booked'
        );

        INSERT INTO CL_Docket_Invoice (
            DocketId, InvoiceId, InvoiceNo, InvoiceDate, PartNo, PartDescription, TypeOfPackage, 
            Length, Breadth, Height, InvoiceAmount, Packages, VolumetricWeight, ActualWeight, ChargedWeight, EwayBillNo
        ) VALUES (
            @DocketId, @InvoiceId, 'INV-' + @DocketNo, GETDATE(), '1', '-', 1, 0, 0, 0, 0, 2, 0, 20.00, 20.00, '-'
        );

        INSERT INTO CL_Drs_Detail (
            DrsId, DocketId, DocketSuffix, IsDelivered, ArrivedPackages, DeliveredPackages, IsClosed, IsRTO, isLabourBill
        ) VALUES (
            @DrsId1, @DocketId, '.', 0, 2, 0, 0, 0, 0
        );

        SET @i = @i + 1;
    END


    -- =============================================
    -- DRS 2 (DRS-FIX-502)
    -- =============================================
    DECLARE @DrsId2 BIGINT = @StartDrsId + 2;
    DECLARE @DrsNo2 VARCHAR(30) = 'DRS-FIX-502';
    
    INSERT INTO CL_Drs_Header (
        DrsId, DrsNo, DrsDate, ManualDrsNo, LocationId, IsBookedByBa, BookedBy, IsAdhoc, VendorId, VendorName, VehicleId, VehicleNo,
        VehicleTypeId, FtlTypeId, RegistrationDate, EngineNo, ChassisNo, RcBookNo, InsuranceValidityDate, FitnessValidityDate,
        PermitValidityDate, FirstDriverName, FirstDriverMobileNo, FirstDriverLicenseNo, FirstDriverLicenseIssueBy,
        FirstDriverLicenseValidityDate, StartKm, EndKm, OutgoingRemark, IsOverLoaded, WeightLoaded, CapacityUtilization,
        TotalDocket, TotalPackages, TotalActualWeight, ContractAmount, BalanceLocationId, AdvanceAmount, FinacialStatus,
        IsCancel, EntryBy, EntryDate, CompanyId, IsUpdated, OtherAmount, EwayBillNo, TransportModeId, IsOutCapacity
    ) VALUES (
        @DrsId2, @DrsNo2, GETDATE(), 'M-102', @LocId, 0, 0, 0, @VenId, 'Test Vendor 2', @VehId, 'MH-04-AB-5678',
        1, 1, GETDATE(), 'ENG-102', 'CHA-102', 'RC-102', DATEADD(YEAR, 1, GETDATE()), DATEADD(YEAR, 1, GETDATE()),
        DATEADD(YEAR, 1, GETDATE()), 'Driver Two', '9890022222', 'LIC-102', 'RTO',
        DATEADD(YEAR, 5, GETDATE()), 2000, 0, 'Test DRS 2', 0, 60.0, 50.0,
        3, 6, 60.0, 2000.0, @LocId, 0, 0,
        0, @UserId, GETDATE(), @CompId, 0, 0, 'EWAY-102', 1, 0
    );

    -- Insert 3 Dockets for DRS 2
    SET @i = 4;
    WHILE @i <= 6
    BEGIN
        DECLARE @DocketId2 BIGINT = @StartDocketId + @i;
        DECLARE @DocketNo2 VARCHAR(30) = 'D-FIX-' + CAST(500 + @i AS VARCHAR(10));
        DECLARE @InvoiceId2 BIGINT = @StartInvoiceId + @i;

        INSERT INTO CL_Docket (
            DocketId, DocketNo, DocketDate, FromLocationId, ToLocationId, FromCityId, ToCityId, TransportModeId,
            PaybasId, Edd, Packages, ActualWeight, ChargedWeight, BusinessTypeId, ServiceTypeId, BillLocationId,
            EntryBy, EntryDate, IsCancel, CompanyId
        ) VALUES (
            @DocketId2, @DocketNo2, GETDATE(), @LocId, @LocId, @CityId, @CityId, 1,
            1, DATEADD(DAY, 2, GETDATE()), 2, 20.00, 20.00, 1, 1, @LocId,
            @UserId, GETDATE(), 0, @CompId
        );

        INSERT INTO CL_Docket_Detail (
            DocketId, ConsignorId, ConsigneeId, ConsignorName, ConsigneeName, DocketDateTime, 
            ConsignorPincode, ConsigneePincode, ConsignorCityId, ConsigneeCityId,
            PickupDeliveryTypeId, LoadTypeId, IndustryId, DivisionId, IsLocal, IsOda, IsDeferment, IsVolumetric
        ) VALUES (
            @DocketId2, 1, 1, 'Consignor ' + CAST(@i AS VARCHAR(10)), 'Consignee ' + CAST(@i AS VARCHAR(10)), GETDATE(),
            '110001', '110001', @CityId, @CityId,
            1, 1, 1, 1, 0, 0, 0, 0
        );

        INSERT INTO CL_Docket_Summary (
            DocketId, DocketSuffix, ToLocationId, Packages, ActualWeight, ChargedWeight, CurrentLocationId, 
            LoadingSheetStatus, ManifestStatus, PrsStatus, IsAvailableForDRS, IsDelivered, StatusId, StockTypeId, FlowTypeId,
            StockType, DocketStatus
        ) VALUES (
            @DocketId2, '.', @LocId, 2, 20.00, 20.00, @LocId, 
            0, 0, 0, 1, 0, 1, 4, 4,
            'Booking Stock', 'Booked'
        );

        INSERT INTO CL_Docket_Invoice (
            DocketId, InvoiceId, InvoiceNo, InvoiceDate, PartNo, PartDescription, TypeOfPackage, 
            Length, Breadth, Height, InvoiceAmount, Packages, VolumetricWeight, ActualWeight, ChargedWeight, EwayBillNo
        ) VALUES (
            @DocketId2, @InvoiceId2, 'INV-' + @DocketNo2, GETDATE(), '1', '-', 1, 0, 0, 0, 0, 2, 0, 20.00, 20.00, '-'
        );

        INSERT INTO CL_Drs_Detail (
            DrsId, DocketId, DocketSuffix, IsDelivered, ArrivedPackages, DeliveredPackages, IsClosed, IsRTO, isLabourBill
        ) VALUES (
            @DrsId2, @DocketId2, '.', 0, 2, 0, 0, 0, 0
        );

        SET @i = @i + 1;
    END

    COMMIT TRANSACTION;
    PRINT 'SUCCESS: Inserted 2 DRS and 6 Dockets with proper links.';
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    DECLARE @Em NVARCHAR(MAX) = ERROR_MESSAGE();
    PRINT 'FAILURE: ' + @Em;
END CATCH
GO
