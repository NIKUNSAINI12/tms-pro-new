-- ==============================================================
-- Final Geofencing Test Data Script (SCHEMA-VERIFIED)
-- Handles all NOT NULL constraints for MKFoods
-- ==============================================================

USE [MKFoods] 
GO

SET NOCOUNT ON;

-- 1. SCHEMA MIGRATION: Add GPS columns if missing
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('CL_Docket_Detail') AND name = 'ConsigneeLatitude')
BEGIN
    ALTER TABLE CL_Docket_Detail ADD ConsigneeLatitude FLOAT, ConsigneeLongitude FLOAT;
    PRINT 'Added ConsigneeLatitude and ConsigneeLongitude to CL_Docket_Detail.';
END
GO

-- 2. SETUP IDs
DECLARE @NewDrsId BIGINT = 9001;
DECLARE @NewDocketId BIGINT = 90001;
DECLARE @DrsNo VARCHAR(50) = 'DRS-GEO-9001';
DECLARE @DocketNo VARCHAR(50) = 'Dkt-GEO-90001';
DECLARE @Now DATETIME = GETDATE();
DECLARE @LocId INT = 1;
DECLARE @CompId INT = 1;

-- Coordinates: Bandra Kurla Complex (BKC), Mumbai
DECLARE @TargetLat FLOAT = 19.0674;
DECLARE @TargetLong FLOAT = 72.8687;

PRINT 'Cleaning up previous test attempts for ID 9001...';

-- 3. CLEANUP (Dependency Order)
DELETE FROM CL_Drs_Collection_History WHERE DrsId = @NewDrsId;
DELETE FROM CL_Drs_Detail_Part WHERE DrsId = @NewDrsId;
DELETE FROM CL_Drs_Charge_Detail WHERE DrsId = @NewDrsId;
DELETE FROM CL_Drs_Detail WHERE DrsId = @NewDrsId;
DELETE FROM CL_Drs_Header WHERE DrsId = @NewDrsId;

DELETE FROM CL_Docket_Status WHERE DocketId = @NewDocketId;
DELETE FROM CL_Docket_Charge_Detail WHERE DocketId = @NewDocketId;
DELETE FROM CL_Docket_Charge WHERE DocketId = @NewDocketId;
DELETE FROM CL_Docket_Invoice_Part WHERE DocketId = @NewDocketId;
DELETE FROM CL_Docket_Summary WHERE DocketId = @NewDocketId;
DELETE FROM CL_Docket_Detail WHERE DocketId = @NewDocketId;
DELETE FROM CL_Docket WHERE DocketId = @NewDocketId;

-- 4. INSERT CL_Drs_Header (Fully Schema-Mapped)
PRINT 'Inserting CL_Drs_Header (Verified Not-Nulls)...';
INSERT INTO CL_Drs_Header (
    DrsId, DrsNo, DrsDate, LocationId, IsBookedByBa, BookedBy, IsAdhoc, VendorId, VendorName,
    VehicleId, VehicleNo, VehicleTypeId, FtlTypeId, RegistrationDate, EngineNo, ChassisNo, RcBookNo,
    InsuranceValidityDate, FitnessValidityDate, PermitValidityDate, FirstDriverName, FirstDriverMobileNo,
    FirstDriverLicenseNo, FirstDriverLicenseIssueBy, FirstDriverLicenseValidityDate, StartKm, EndKm,
    OutgoingRemark, IsOverLoaded, WeightLoaded, CapacityUtilization, TotalDocket, TotalPackages,
    TotalActualWeight, ContractAmount, BalanceLocationId, AdvanceAmount, FinacialStatus,
    IsCancel, EntryBy, EntryDate, CompanyId, IsUpdated, OtherAmount, EwayBillNo, TransportModeId, IsOutCapacity
)
VALUES (
    @NewDrsId, @DrsNo, @Now, @LocId, 0, 1, 0, 1, 'Self Vendor',
    1, 'GPS-TEST-001', 1, 1, @Now, 'ENG-GEO-1', 'CH-GEO-1', 'RC-GEO-1',
    @Now, @Now, @Now, 'GPS Test Driver', '9890012345',
    'LIC-GEO-1', 'RTO-GEO', @Now, 0, 100,
    'Geofencing Test', 0, 25.0, 50.0, 1, 10,
    100.0, 0, @LocId, 0, 1,
    0, 1, @Now, @CompId, 0, 0, 'EWB-GEO-1', 1, 0
);

-- 5. INSERT CL_Docket (Verified Not-Nulls)
PRINT 'Inserting CL_Docket (Verified Not-Nulls)...';
INSERT INTO CL_Docket (
    DocketId, DocketNo, DocketDate, FromLocationId, ToLocationId, FromCityId, ToCityId,
    TransportModeId, PaybasId, Edd, Packages, ActualWeight, ChargedWeight, BusinessTypeId,
    ServiceTypeId, BillLocationId, EntryBy, EntryDate, IsCancel, CompanyId
)
VALUES (
    @NewDocketId, @DocketNo, @Now, @LocId, @LocId, 1, 1, 
    1, 1, DATEADD(DAY, 2, @Now), 10, 100.0, 100.0, 1, 
    1, 1, 1, @Now, 0, @CompId
);

-- 6. INSERT CL_Docket_Detail (WITH COORDINATES)
INSERT INTO CL_Docket_Detail (
    DocketId, ConsignorId, ConsigneeId, DocketDateTime, 
    ConsigneeLatitude, ConsigneeLongitude,
    ConsigneeName, ConsigneeAddress1, ConsigneeCityId, ConsigneePincode
)
VALUES (
    @NewDocketId, 101, 102, @Now, 
    @TargetLat, @TargetLong,
    'MK Foods - BKC Center', 'G-Block, BKC, Mumbai', 1, '400051'
);

-- 7. INSERT CL_Docket_Summary (Verified Not-Nulls)
PRINT 'Inserting CL_Docket_Summary...';
INSERT INTO CL_Docket_Summary (
    DocketId, DocketSuffix, ToLocationId, Packages, ActualWeight, LoadingSheetStatus, ManifestStatus, PrsStatus,
    IsDelivered, ArrivalPackages, DeliveredPackages, UnderDrs, CurrentLocationId, DocketStatus, StockType,
    ArrivalWeight, StockTypeId, IsSepd, Remarks, FlowTypeId, DeliveryProcessId, TripsheetStatus,
    ThcStatus, StatusId, IsTransit, IsDaccUpdated, IsRTO
)
VALUES (
    @NewDocketId, '.', @LocId, 10, 100.0, 0, 0, 0, 0, 10, 0, 1, @LocId, 'Out for Delivery', 'Delivery Stock', 100.0, 4, 0, 'Test', 4, 0, 0, 0, 5, 0, 0, 0
);

-- 8. LINK DOCKET TO DRS
PRINT 'Linking Docket to DRS...';
INSERT INTO CL_Drs_Detail (DrsId, DocketId, DocketSuffix, IsDelivered, DeliveredPackages, ArrivedPackages, IsClosed)
VALUES (@NewDrsId, @NewDocketId, '.', 0, 0, 10, 0);

PRINT '=======================================================';
PRINT 'SUCCESS! New Test Data Created:';
PRINT 'DRS No   : ' + @DrsNo;
PRINT 'Docket No: ' + @DocketNo;
PRINT 'Location : BKC, Mumbai (19.0674, 72.8687)';
PRINT '=======================================================';
GO
