USE [MKFoods]
GO

-- =============================================
-- SCRIPT: Create Final Robust Test DRS (V11 - Fixed All Mandatory Charges)
-- =============================================

-- 1. IDENTIFY IDs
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

-- 2. DOCKET IDS
DECLARE @Dkt1Id BIGINT = 88001;
DECLARE @Dkt1No VARCHAR(30) = 'D-ELC-881';

DECLARE @Dkt2Id BIGINT = 88002;
DECLARE @Dkt2No VARCHAR(30) = 'D-STN-882';

DECLARE @DrsId BIGINT = 8801;
DECLARE @DrsNo VARCHAR(30) = 'DRS-CHARGE-TEST';

-- CLEANUP
DELETE FROM CL_Drs_Detail_Part WHERE DrsId = @DrsId OR DocketId IN (@Dkt1Id, @Dkt2Id);
DELETE FROM CL_Drs_Detail WHERE DrsId = @DrsId OR DocketId IN (@Dkt1Id, @Dkt2Id);
DELETE FROM CL_Drs_Header WHERE DrsId = @DrsId;
DELETE FROM CL_Docket_Status WHERE DocketId IN (@Dkt1Id, @Dkt2Id);
DELETE FROM CL_Docket_Summary WHERE DocketId IN (@Dkt1Id, @Dkt2Id);
DELETE FROM CL_Docket_Detail WHERE DocketId IN (@Dkt1Id, @Dkt2Id);
DELETE FROM CL_Docket_Invoice_Part WHERE DocketId IN (@Dkt1Id, @Dkt2Id);
DELETE FROM CL_Docket_Invoice WHERE DocketId IN (@Dkt1Id, @Dkt2Id);
DELETE FROM CL_Docket_Charge_Detail WHERE DocketId IN (@Dkt1Id, @Dkt2Id);
DELETE FROM CL_Docket_Charge WHERE DocketId IN (@Dkt1Id, @Dkt2Id);
DELETE FROM CL_Docket WHERE DocketId IN (@Dkt1Id, @Dkt2Id);

-- 3. INSERT DOCKET 1
INSERT INTO CL_Docket (
    DocketId, DocketNo, DocketDate, FromLocationId, ToLocationId, FromCityId, ToCityId, TransportModeId,
    PaybasId, Edd, Packages, ActualWeight, ChargedWeight, BusinessTypeId, ServiceTypeId, BillLocationId,
    EntryBy, EntryDate, IsCancel, CompanyId
) VALUES (
    @Dkt1Id, @Dkt1No, GETDATE(), @LocId, @LocId, @CityId, @CityId, 1,
    15, DATEADD(DAY, 2, GETDATE()), 5, 80.00, 85.00, 1, 1, @LocId,
    @UserId, GETDATE(), 0, @CompId
);

INSERT INTO CL_Docket_Detail (DocketId, ConsignorId, ConsigneeId, ConsignorName, ConsigneeName, DocketDateTime, PickupDeliveryTypeId, LoadTypeId, IndustryId, DivisionId, IsLocal, IsOda, IsDeferment, IsVolumetric)
VALUES (@Dkt1Id, 1, 1, 'Samsung Electronics', 'Reliance Digital Store', GETDATE(), 1, 1, 1, 1, 0, 0, 0, 0);

INSERT INTO CL_Docket_Summary (
    DocketId, DocketSuffix, ToLocationId, Packages, ActualWeight, ChargedWeight, CurrentLocationId, 
    LoadingSheetStatus, ManifestStatus, PrsStatus, IsAvailableForDRS, IsDelivered, StatusId, StockTypeId, FlowTypeId,
    StockType, DocketStatus
) VALUES (
    @Dkt1Id, '.', @LocId, 5, 80.00, 85.00, @LocId, 
    0, 0, 0, 1, 0, 1, 4, 4,
    'Booking Stock', 'Booked'
);

-- Charges for Docket 1 (Added mandatory SubTotal, TaxTotal, GrandTotal)
INSERT INTO CL_Docket_Charge (DocketId, Freight, ContractCustomerId, ContractId, FtlTypeId, RateTypeId, FreightRate, SubTotal, TaxTotal, GrandTotal) 
VALUES (@Dkt1Id, 2500.00, 0, 0, 0, 1, 500.00, 2500.00, 0.00, 2500.00);
INSERT INTO CL_Docket_Charge_Detail (DocketId, ChargeCode, ChargeAmount, ChargeRateTypeId) 
VALUES (@Dkt1Id, 64, 450.00, 1);

INSERT INTO CL_Docket_Invoice_Part (DocketId, InvoiceId, PartId, PartName, Quantity, PartAmount, IsCod)
VALUES (@Dkt1Id, 10, 1, 'LED Monitor 32"', 2, 12000.00, 1);
INSERT INTO CL_Docket_Invoice_Part (DocketId, InvoiceId, PartId, PartName, Quantity, PartAmount, IsCod)
VALUES (@Dkt1Id, 10, 2, 'Laser Printer', 3, 15000.00, 1);

-- 4. INSERT DOCKET 2
INSERT INTO CL_Docket (
    DocketId, DocketNo, DocketDate, FromLocationId, ToLocationId, FromCityId, ToCityId, TransportModeId,
    PaybasId, Edd, Packages, ActualWeight, ChargedWeight, BusinessTypeId, ServiceTypeId, BillLocationId,
    EntryBy, EntryDate, IsCancel, CompanyId
) VALUES (
    @Dkt2Id, @Dkt2No, GETDATE(), @LocId, @LocId, @CityId, @CityId, 1,
    15, DATEADD(DAY, 3, GETDATE()), 3, 40.00, 45.00, 1, 1, @LocId,
    @UserId, GETDATE(), 0, @CompId
);

INSERT INTO CL_Docket_Detail (DocketId, ConsignorId, ConsigneeId, ConsignorName, ConsigneeName, DocketDateTime, PickupDeliveryTypeId, LoadTypeId, IndustryId, DivisionId, IsLocal, IsOda, IsDeferment, IsVolumetric)
VALUES (@Dkt2Id, 1, 1, 'Classmate Supplies', 'Office Depot HUB', GETDATE(), 1, 1, 1, 1, 0, 0, 0, 0);

INSERT INTO CL_Docket_Summary (
    DocketId, DocketSuffix, ToLocationId, Packages, ActualWeight, ChargedWeight, CurrentLocationId, 
    LoadingSheetStatus, ManifestStatus, PrsStatus, IsAvailableForDRS, IsDelivered, StatusId, StockTypeId, FlowTypeId,
    StockType, DocketStatus
) VALUES (
    @Dkt2Id, '.', @LocId, 3, 40.00, 45.00, @LocId, 
    0, 0, 0, 1, 0, 1, 4, 4,
    'Booking Stock', 'Booked'
);

-- Charges for Docket 2
INSERT INTO CL_Docket_Charge (DocketId, Freight, ContractCustomerId, ContractId, FtlTypeId, RateTypeId, FreightRate, SubTotal, TaxTotal, GrandTotal) 
VALUES (@Dkt2Id, 800.00, 0, 0, 0, 1, 260.00, 800.00, 0.00, 800.00);
INSERT INTO CL_Docket_Charge_Detail (DocketId, ChargeCode, ChargeAmount, ChargeRateTypeId) 
VALUES (@Dkt2Id, 64, 120.00, 1);

INSERT INTO CL_Docket_Invoice_Part (DocketId, InvoiceId, PartId, PartName, Quantity, PartAmount, IsCod)
VALUES (@Dkt2Id, 20, 1, 'A4 Paper Rims', 10, 250.00, 1);
INSERT INTO CL_Docket_Invoice_Part (DocketId, InvoiceId, PartId, PartName, Quantity, PartAmount, IsCod)
VALUES (@Dkt2Id, 20, 2, 'Executive Pen Pack', 5, 1200.00, 1);

-- 5. INSERT DRS HEADER
INSERT INTO CL_Drs_Header (
    DrsId, DrsNo, DrsDate, ManualDrsNo, LocationId, IsBookedByBa, BookedBy, IsAdhoc, VendorId, VendorName, VehicleId, VehicleNo,
    VehicleTypeId, FtlTypeId, RegistrationDate, EngineNo, ChassisNo, RcBookNo, InsuranceValidityDate, FitnessValidityDate,
    PermitValidityDate, FirstDriverName, FirstDriverMobileNo, FirstDriverLicenseNo, FirstDriverLicenseIssueBy,
    FirstDriverLicenseValidityDate, StartKm, EndKm, OutgoingRemark, IsOverLoaded, WeightLoaded, CapacityUtilization,
    TotalDocket, TotalPackages, TotalActualWeight, ContractAmount, BalanceLocationId, AdvanceAmount, FinacialStatus,
    IsCancel, EntryBy, EntryDate, CompanyId, IsUpdated, OtherAmount, EwayBillNo, TransportModeId, IsOutCapacity
) VALUES (
    @DrsId, @DrsNo, GETDATE(), 'M-881', @LocId, 0, @UserId, 0, @VenId, 'Test Logistics Vendor', @VehId, 'MH-01-XX-9999',
    1, 1, GETDATE(), 'ENG-999', 'CHA-999', 'RC-999', DATEADD(YEAR, 1, GETDATE()), DATEADD(YEAR, 1, GETDATE()),
    DATEADD(YEAR, 1, GETDATE()), 'Vikram Sharma', '9890012345', 'LIC-999', 'RTO',
    DATEADD(YEAR, 5, GETDATE()), 5000, 0, 'Testing Charge Alloc', 0, 120.0, 60.0,
    2, 8, 120.0, 1500.0, @LocId, 0, 0,
    0, @UserId, GETDATE(), @CompId, 0, 0, 'EWAY-881', 1, 0
);

-- 6. DRS DETAIL
INSERT INTO CL_Drs_Detail (
    DrsId, DocketId, DocketSuffix, IsDelivered, ArrivedPackages, DeliveredPackages, IsClosed, IsRTO, isLabourBill
) VALUES 
(@DrsId, @Dkt1Id, '.', 0, 5, 0, 0, 0, 0),
(@DrsId, @Dkt2Id, '.', 0, 3, 0, 0, 0, 0);

PRINT 'Final Robust Dummy Data for MKFoods Created Successfully: DRS-CHARGE-TEST';
GO
