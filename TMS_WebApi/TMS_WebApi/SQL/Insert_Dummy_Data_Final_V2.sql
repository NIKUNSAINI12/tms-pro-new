USE [MKFoods]
GO

-- 1. IDENTIFY IDs
DECLARE @LocId SMALLINT;
SELECT TOP 1 @LocId = LocationId FROM CL_Master_Location ORDER BY LocationId;
IF @LocId IS NULL SET @LocId = 2; 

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

-- 2. CLEAN UP
DECLARE @Docket1Id BIGINT = 11001; -- Using a fresh ID to avoid conflicts
DECLARE @DrsId BIGINT = 5101;

DELETE FROM CL_Drs_Detail_Part WHERE DrsId = @DrsId OR DocketId = @Docket1Id;
DELETE FROM CL_Drs_Detail WHERE DrsId = @DrsId OR DocketId = @Docket1Id;
DELETE FROM CL_Drs_Header WHERE DrsId = @DrsId;

DELETE FROM CL_Docket_Status WHERE DocketId = @Docket1Id;
DELETE FROM CL_Docket_Summary WHERE DocketId = @Docket1Id;
DELETE FROM CL_Docket_Detail WHERE DocketId = @Docket1Id;
DELETE FROM CL_Docket_Invoice_Part WHERE DocketId = @Docket1Id;
DELETE FROM CL_Docket_Invoice WHERE DocketId = @Docket1Id;
DELETE FROM CL_Docket_Charge WHERE DocketId = @Docket1Id;
DELETE FROM CL_Vr WHERE DocketId = @Docket1Id;
DELETE FROM CL_CustomerBill_Detail WHERE DocketId = @Docket1Id;
DELETE FROM CL_Docket WHERE DocketId = @Docket1Id;

-- 3. INSERT DOCKET 1
INSERT INTO CL_Docket (
    DocketId, DocketNo, DocketDate, FromLocationId, ToLocationId, FromCityId, ToCityId, TransportModeId,
    PaybasId, Edd, Packages, ActualWeight, ChargedWeight, BusinessTypeId, ServiceTypeId, BillLocationId,
    EntryBy, EntryDate, IsCancel, CompanyId
) VALUES (
    @Docket1Id, 'HQTR-TEST-101', GETDATE(), @LocId, @LocId, @CityId, @CityId, 1,
    1, DATEADD(DAY, 2, GETDATE()), 3, 45.00, 50.00, 1, 1, @LocId,
    @UserId, GETDATE(), 0, @CompId
);

INSERT INTO CL_Docket_Detail (DocketId, ConsignorId, ConsigneeId, ConsignorName, ConsigneeName, DocketDateTime, PickupDeliveryTypeId, LoadTypeId, IndustryId, DivisionId, IsLocal, IsOda, IsDeferment, IsVolumetric)
VALUES (@Docket1Id, 1, 1, 'Test Consignor', 'Test Consignee', GETDATE(), 1, 1, 1, 1, 0, 0, 0, 0);

INSERT INTO CL_Docket_Summary (
    DocketId, DocketSuffix, ToLocationId, Packages, ActualWeight, ChargedWeight, CurrentLocationId, 
    LoadingSheetStatus, ManifestStatus, PrsStatus, IsAvailableForDRS, IsDelivered, StatusId, StockTypeId, FlowTypeId,
    StockType, DocketStatus -- Missing in previous insert but useful
)
VALUES (
    @Docket1Id, '.', @LocId, 3, 45.00, 50.00, @LocId, 
    0, 0, 0, 1, 0, 1, 4, 4,
    'Booking Stock', 'Booked'
);

INSERT INTO CL_Docket_Invoice (DocketId, InvoiceId, InvoiceNo, InvoiceDate, PartNo, PartDescription, TypeOfPackage, Length, Breadth, Height, InvoiceAmount, Packages, VolumetricWeight, ActualWeight, ChargedWeight, EwayBillNo)
VALUES (@Docket1Id, 1, 'INV-101', GETDATE(), '1', '-', 1, 0, 0, 0, 0, 3, 0, 45.00, 50.00, '-');

-- Items/Parts (DOCKET 1)
INSERT INTO CL_Docket_Invoice_Part (DocketId, InvoiceId, PartId, PartName, Quantity, PartAmount, IsCod)
VALUES (@Docket1Id, 1, 1, 'Monitor 24 inch', 2, 8000.00, 1);
INSERT INTO CL_Docket_Invoice_Part (DocketId, InvoiceId, PartId, PartName, Quantity, PartAmount, IsCod)
VALUES (@Docket1Id, 1, 2, 'Keyboard Mechanical', 5, 1500.00, 1);
INSERT INTO CL_Docket_Invoice_Part (DocketId, InvoiceId, PartId, PartName, Quantity, PartAmount, IsCod)
VALUES (@Docket1Id, 1, 3, 'Gaming Mouse RGB', 10, 800.00, 0);

-- 4. INSERT DRS HEADER
INSERT INTO CL_Drs_Header (
    DrsId, DrsNo, DrsDate, ManualDrsNo, LocationId, IsBookedByBa, BookedBy, IsAdhoc, VendorId, VendorName, VehicleId, VehicleNo,
    VehicleTypeId, FtlTypeId, RegistrationDate, EngineNo, ChassisNo, RcBookNo, InsuranceValidityDate, FitnessValidityDate,
    PermitValidityDate, FirstDriverName, FirstDriverMobileNo, FirstDriverLicenseNo, FirstDriverLicenseIssueBy,
    FirstDriverLicenseValidityDate, StartKm, EndKm, OutgoingRemark, IsOverLoaded, WeightLoaded, CapacityUtilization,
    TotalDocket, TotalPackages, TotalActualWeight, ContractAmount, BalanceLocationId, AdvanceAmount, FinacialStatus,
    IsCancel, EntryBy, EntryDate, CompanyId, IsUpdated, OtherAmount, EwayBillNo, TransportModeId, IsOutCapacity
) VALUES (
    @DrsId, 'DRS-BOM-001', GETDATE(), 'M-101', @LocId, 0, 0, 0, @VenId, 'Test Vendor', @VehId, 'MH-04-AB-1234',
    1, 1, GETDATE(), 'ENG-101', 'CHA-101', 'RC-101', DATEADD(YEAR, 1, GETDATE()), DATEADD(YEAR, 1, GETDATE()),
    DATEADD(YEAR, 1, GETDATE()), 'Rahul Sharma', '9890012345', 'LIC-101', 'RTO',
    DATEADD(YEAR, 5, GETDATE()), 1000, 0, 'Test DRS', 0, 45.0, 50.0,
    1, 3, 45.0, 1000.0, @LocId, 0, 0,
    0, @UserId, GETDATE(), @CompId, 0, 0, 'EWAY-101', 1, 0
);

-- 5. DRS DETAIL (Linking Docket to DRS)
INSERT INTO CL_Drs_Detail (
    DrsId, DocketId, DocketSuffix, IsDelivered, ArrivedPackages, DeliveredPackages, IsClosed, IsRTO, isLabourBill
) VALUES (
    @DrsId, @Docket1Id, '.', 0, 3, 0, 0, 0, 0
);

PRINT 'Final Robust Dummy Data for MKFoods Successfully Inserted.';
GO
