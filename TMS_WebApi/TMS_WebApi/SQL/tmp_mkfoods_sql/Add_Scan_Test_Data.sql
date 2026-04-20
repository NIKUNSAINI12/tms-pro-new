-- ==========================================================
-- Migration Script: Scan Test Data (SCHEMA-VERIFIED)
-- REAL schema mapping from sys.columns verification
-- ==========================================================

USE [MKFoods]
GO

SET NOCOUNT ON;

-- configuration
DECLARE @DrsId BIGINT = 8888;
DECLARE @DocketId1 BIGINT = 9991;
DECLARE @DocketId2 BIGINT = 9992;
DECLARE @LocId INT = 1;
DECLARE @CompId INT = 1;
DECLARE @Now DATETIME = GETDATE();

PRINT 'Cleaning up existing records...';
DELETE FROM CL_Drs_Detail WHERE DrsId = @DrsId;
DELETE FROM CL_Drs_Header WHERE DrsId = @DrsId;
DELETE FROM CL_Docket_Invoice_Part WHERE DocketId IN (@DocketId1, @DocketId2);
DELETE FROM CL_Docket_Invoice WHERE DocketId IN (@DocketId1, @DocketId2);
DELETE FROM CL_Docket_Summary WHERE DocketId IN (@DocketId1, @DocketId2);
DELETE FROM CL_Docket_Detail WHERE DocketId IN (@DocketId1, @DocketId2);
DELETE FROM CL_Docket WHERE DocketId IN (@DocketId1, @DocketId2);

-- 1. Insert CL_Drs_Header
-- Verified NOT NULL columns for CL_Drs_Header:
-- DrsId, DrsDate, LocationId, IsBookedByBa, BookedBy, IsAdhoc, VendorId, VendorName
-- VehicleId, VehicleNo, VehicleTypeId, FtlTypeId, RegistrationDate, EngineNo, ChassisNo, RcBookNo
-- InsuranceValidityDate, FitnessValidityDate, PermitValidityDate, FirstDriverName, FirstDriverMobileNo
-- FirstDriverLicenseNo, FirstDriverLicenseIssueBy, FirstDriverLicenseValidityDate, StartKm, EndKm
-- OutgoingRemark, IsOverLoaded, WeightLoaded, CapacityUtilization, TotalDocket, TotalPackages
-- TotalActualWeight, ContractAmount, BalanceLocationId, AdvanceAmount, FinacialStatus
-- IsCancel, EntryBy, EntryDate, CompanyId, IsUpdated, OtherAmount, EwayBillNo, TransportModeId, IsOutCapacity

PRINT 'Inserting CL_Drs_Header (Fully Schema-Mapped)...';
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
    @DrsId, 'SCAN-TEST-001', @Now, @LocId, 0, 1, 0, 1, 'Self Vendor',
    1, 'TEST-SC-01', 1, 1, @Now, 'ENG-1234', 'CH-1234', 'RC-1234',
    @Now, @Now, @Now, 'Test Driver', '9999999999',
    'LIC-1234', 'RTO-HQ', @Now, 0, 100,
    'Test Remark', 0, 25.0, 50.0, 2, 5,
    25.0, 0, @LocId, 0, 1,
    0, 1, @Now, @CompId, 0, 0, 'EWB1234', 1, 0
);

-- 2. Insert CL_Docket
-- Verified NOT NULL columns for CL_Docket:
-- DocketId, DocketNo, DocketDate, FromLocationId, ToLocationId, FromCityId, ToCityId
-- TransportModeId, PaybasId, Edd, Packages, ActualWeight, ChargedWeight, BusinessTypeId
-- ServiceTypeId, BillLocationId, EntryBy, EntryDate, IsCancel, CompanyId
PRINT 'Inserting CL_Docket (Schema-Mapped)...';
INSERT INTO CL_Docket (
    DocketId, DocketNo, DocketDate, FromLocationId, ToLocationId, FromCityId, ToCityId,
    TransportModeId, PaybasId, Edd, Packages, ActualWeight, ChargedWeight, BusinessTypeId,
    ServiceTypeId, BillLocationId, EntryBy, EntryDate, IsCancel, CompanyId
)
VALUES 
    (@DocketId1, 'DOC-SCAN-101', @Now, @LocId, @LocId, 1, 1, 1, 1, @Now, 3, 45.0, 45.0, 1, 1, 1, 1, @Now, 0, @CompId),
    (@DocketId2, 'DOC-SCAN-102', @Now, @LocId, @LocId, 1, 1, 1, 1, @Now, 2, 12.0, 12.0, 1, 1, 1, 1, @Now, 0, @CompId);

-- 3. Insert CL_Docket_Detail
PRINT 'Inserting CL_Docket_Detail...';
INSERT INTO CL_Docket_Detail (DocketId, ConsignorId, ConsigneeId, DocketDateTime)
VALUES 
    (@DocketId1, 101, 102, @Now),
    (@DocketId2, 101, 102, @Now);

-- 4. Insert CL_Docket_Summary
-- Verified NOT NULL columns for CL_Docket_Summary:
-- DocketId, DocketSuffix, ToLocationId, Packages, ActualWeight, LoadingSheetStatus, ManifestStatus, PrsStatus
-- IsDelivered, ArrivalPackages, DeliveredPackages, UnderDrs, CurrentLocationId, DocketStatus, StockType
-- ArrivalWeight, StockTypeId, IsSepd, Remarks, FlowTypeId, DeliveryProcessId, TripsheetStatus
-- ThcStatus, StatusId, IsTransit, IsDaccUpdated, IsRTO
PRINT 'Inserting CL_Docket_Summary...';
INSERT INTO CL_Docket_Summary (
    DocketId, DocketSuffix, ToLocationId, Packages, ActualWeight, LoadingSheetStatus, ManifestStatus, PrsStatus,
    IsDelivered, ArrivalPackages, DeliveredPackages, UnderDrs, CurrentLocationId, DocketStatus, StockType,
    ArrivalWeight, StockTypeId, IsSepd, Remarks, FlowTypeId, DeliveryProcessId, TripsheetStatus,
    ThcStatus, StatusId, IsTransit, IsDaccUpdated, IsRTO
)
VALUES 
    (@DocketId1, '.', @LocId, 3, 45.0, 0, 0, 0, 0, 3, 0, 1, @LocId, 'Out For Delivery', 'Delivery Stock', 45.0, 4, 0, 'Test', 4, 0, 0, 0, 5, 0, 0, 0),
    (@DocketId2, '.', @LocId, 2, 12.0, 0, 0, 0, 0, 2, 0, 1, @LocId, 'Out For Delivery', 'Delivery Stock', 12.0, 4, 0, 'Test', 4, 0, 0, 0, 5, 0, 0, 0);

-- 5. Insert CL_Drs_Detail
PRINT 'Inserting CL_Drs_Detail...';
-- ArrivedPackages is mandatory
INSERT INTO CL_Drs_Detail (DrsId, DocketId, DocketSuffix, IsDelivered, DeliveredPackages, ArrivedPackages, IsClosed)
VALUES 
    (@DrsId, @DocketId1, '.', 0, 0, 3, 0),
    (@DrsId, @DocketId2, '.', 0, 0, 2, 0);

-- 6. Insert CL_Docket_Invoice
-- Verified NOT NULL columns for CL_Docket_Invoice:
-- DocketId, InvoiceId, InvoiceNo, InvoiceDate, PartNo, PartDescription, TypeOfPackage
-- Length, Breadth, Height, InvoiceAmount, Packages, VolumetricWeight, ActualWeight, ChargedWeight, EwayBillNo
PRINT 'Inserting CL_Docket_Invoice...';
INSERT INTO CL_Docket_Invoice (
    DocketId, InvoiceId, InvoiceNo, InvoiceDate, PartNo, PartDescription, TypeOfPackage,
    Length, Breadth, Height, InvoiceAmount, Packages, VolumetricWeight, ActualWeight, ChargedWeight, EwayBillNo
)
VALUES 
    (@DocketId1, 1, 'INV-101', @Now, '1', '-', 1, 0, 0, 0, 0, 3, 0, 45.0, 45.0, 'EWB123' ),
    (@DocketId2, 1, 'INV-102', @Now, '1', '-', 1, 0, 0, 0, 0, 2, 0, 12.0, 12.0, 'EWB456' );

-- 7. Insert CL_Docket_Invoice_Part
PRINT 'Inserting SNs...';
-- For DOC-SCAN-101
INSERT INTO CL_Docket_Invoice_Part (DocketId, InvoiceId, PartId, PartName, Quantity, PartAmount)
VALUES 
    (@DocketId1, 1, 1, 'SN-101-A', 1, 100),
    (@DocketId1, 1, 2, 'SN-101-B', 1, 100),
    (@DocketId1, 1, 3, 'SN-101-C', 1, 100);

-- For DOC-SCAN-102
INSERT INTO CL_Docket_Invoice_Part (DocketId, InvoiceId, PartId, PartName, Quantity, PartAmount)
VALUES 
    (@DocketId2, 1, 1, 'SN-202-X', 1, 150),
    (@DocketId2, 1, 2, 'SN-202-Y', 1, 150);

PRINT 'SUCCESS: Scan Test Data (SCAN-TEST-001) fully inserted after deep schema analysis.';
GO
