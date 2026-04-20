USE [MKFoods]
GO

SET XACT_ABORT ON;

-- 1. Configuration
DECLARE @NewDrsNo VARCHAR(50) = 'DRS-AGENT-101';
DECLARE @NewDocketNo VARCHAR(50) = 'DOC-AGENT-101';
DECLARE @LocationId INT = 1;
DECLARE @CityId INT = 1;
DECLARE @ConsignorId INT = 101;
DECLARE @ConsigneeId INT = 102;
DECLARE @AdminId INT = 999;
DECLARE @CompanyId INT = 1;

-- 2. Cleanup (by No and by probable IDs)
DECLARE @ExistingDrsId BIGINT = (SELECT DrsId FROM CL_Drs_Header WHERE DrsNo = @NewDrsNo);
DECLARE @ExistingDocketId BIGINT = (SELECT DocketId FROM CL_Docket WHERE DocketNo = @NewDocketNo);

-- Also calculate the NEXT IDs to clean them up
DECLARE @NextDrsId BIGINT;
SELECT @NextDrsId = ISNULL(MAX(DrsId), 0) + 1 FROM CL_Drs_Header;
DECLARE @NextDocketId BIGINT;
SELECT @NextDocketId = ISNULL(MAX(DocketId), 0) + 1 FROM CL_Docket;

PRINT 'Cleaning up existing test data and potential ghost records...';

DELETE FROM CL_Drs_Detail_Part WHERE DrsId IN (@ExistingDrsId, @NextDrsId);
DELETE FROM CL_Docket_Invoice_Part WHERE DocketId IN (@ExistingDocketId, @NextDocketId);
DELETE FROM CL_Docket_Invoice WHERE DocketId IN (@ExistingDocketId, @NextDocketId);
DELETE FROM CL_Docket_Summary WHERE DocketId IN (@ExistingDocketId, @NextDocketId);
DELETE FROM CL_Drs_Detail WHERE DocketId IN (@ExistingDocketId, @NextDocketId);
DELETE FROM CL_Docket_Detail WHERE DocketId IN (@ExistingDocketId, @NextDocketId);
DELETE FROM CL_Docket WHERE DocketId IN (@ExistingDocketId, @NextDocketId);
DELETE FROM CL_Drs_Header WHERE DrsId IN (@ExistingDrsId, @NextDrsId);

BEGIN TRANSACTION;

-- 3. Recalculate IDs
DECLARE @CurrentDrsId BIGINT;
SELECT @CurrentDrsId = ISNULL(MAX(DrsId), 0) + 1 FROM CL_Drs_Header;

DECLARE @CurrentDocketId BIGINT;
SELECT @CurrentDocketId = ISNULL(MAX(DocketId), 0) + 1 FROM CL_Docket;

-- 4. Create DRS Header
INSERT INTO CL_Drs_Header (
    DrsId, DrsNo, DrsDate, ManualDrsNo, LocationId, IsBookedByBa, BookedBy, VendorId, VendorName, 
    VehicleId, VehicleNo, VehicleTypeId, FtlTypeId, RegistrationDate, EngineNo, ChassisNo, RcBookNo, 
    InsuranceValidityDate, FitnessValidityDate, PermitValidityDate, FirstDriverName, FirstDriverMobileNo, 
    FirstDriverLicenseNo, FirstDriverLicenseIssueBy, FirstDriverLicenseValidityDate, OutgoingRemark, 
    WeightLoaded, CapacityUtilization, TotalDocket, TotalPackages, TotalActualWeight, ContractAmount, 
    BalanceLocationId, AdvanceAmount, FinacialStatus, EntryBy, EntryDate, CompanyId, IsUpdated, OtherAmount, 
    EwayBillNo, TransportModeId
)
VALUES (
    @CurrentDrsId, @NewDrsNo, GETDATE(), '', @LocationId, 0, @AdminId, 1, 'Test Vendor', 
    1, 'TEST-01-AG', 1, 1, GETDATE(), 'ENG-TEST', 'CHA-TEST', 'RC-TEST', 
    DATEADD(YEAR, 1, GETDATE()), DATEADD(YEAR, 1, GETDATE()), DATEADD(YEAR, 1, GETDATE()), 'Agent Tester', '9999988888', 
    'LIC-TEST', 'TEST', DATEADD(YEAR, 1, GETDATE()), 'Test', 
    100.00, 50.00, 1, 17, 100.00, 1000.00, 
    @LocationId, 0.00, 1, @AdminId, GETDATE(), @CompanyId, 0, 0.00, 
    'EWAY-TEST', 1
);

-- 5. Create Docket
INSERT INTO CL_Docket (
    DocketId, DocketNo, DocketDate, FromLocationId, ToLocationId, FromCityId, ToCityId, TransportModeId, PaybasId,
    CompanyId, Edd, EntryBy, EntryDate, 
    Packages, ActualWeight, ChargedWeight, BusinessTypeId, ServiceTypeId, BillLocationId, 
    IsCancel, IsTpl, IsOld, isBABilled, StatusId, IsClosed, isBADeliveryBilled, isBADoorDeliveryBilled, IsQuickEntry
)
VALUES (
    @CurrentDocketId, @NewDocketNo, GETDATE(), @LocationId, @LocationId, @CityId, @CityId, 1, 1,
    @CompanyId, DATEADD(DAY, 3, GETDATE()), @AdminId, GETDATE(), 
    17, 100.00, 110.00, 1, 1, @LocationId, 
    0, 0, 0, 0, 5, 0, 0, 0, 0
);

-- 6. Create Docket Detail
INSERT INTO CL_Docket_Detail (DocketId, ConsignorId, ConsigneeId, DocketDateTime)
VALUES (@CurrentDocketId, @ConsignorId, @ConsigneeId, GETDATE());

-- 7. Create Docket Summary
INSERT INTO CL_Docket_Summary (
    DocketId, DocketSuffix, ToLocationId, Packages, ActualWeight, CurrentLocationId, 
    DocketStatus, StockType, StatusId, StockTypeId
)
VALUES (
    @CurrentDocketId, '.', @LocationId, 17, 100.00, @LocationId, 
    'Gone For Delivery', 'Booking Stock', 5, 4
);

-- 8. Associate Docket with DRS
INSERT INTO CL_Drs_Detail (DrsId, DocketId, DocketSuffix, IsDelivered, DeliveredPackages, ArrivedPackages, IsClosed)
VALUES (@CurrentDrsId, @CurrentDocketId, '.', 0, 0, 17, 0);

-- 9. Create Invoice Summary
INSERT INTO CL_Docket_Invoice (
    DocketId, InvoiceId, InvoiceNo, InvoiceDate, Packages, ActualWeight, ChargedWeight,
    TypeOfPackage, Length, Breadth, Height, InvoiceAmount, VolumetricWeight, EwayBillNo
)
VALUES (
    @CurrentDocketId, 1, @NewDocketNo + '-INV', GETDATE(), 17, 100.00, 110.00,
    1, 0, 0, 0, 1500.00, 0, 'EWAY-123'
);

-- 10. Create Parts with "1pc price" in PartAmount
INSERT INTO CL_Docket_Invoice_Part (DocketId, InvoiceId, PartId, PartName, Quantity, PartAmount)
VALUES (@CurrentDocketId, 1, 101, 'Widget A (Testing 1pc Price)', 5, 100.00);

INSERT INTO CL_Docket_Invoice_Part (DocketId, InvoiceId, PartId, PartName, Quantity, PartAmount)
VALUES (@CurrentDocketId, 1, 102, 'Gadget B (Testing 1pc Price)', 2, 250.00);

INSERT INTO CL_Docket_Invoice_Part (DocketId, InvoiceId, PartId, PartName, Quantity, PartAmount)
VALUES (@CurrentDocketId, 1, 103, 'Tool C (Testing 1pc Price)', 10, 50.00);

COMMIT TRANSACTION;

PRINT 'Test data for DRS-AGENT-101 inserted successfully (Generated DrsId: ' + CAST(@CurrentDrsId AS VARCHAR) + ', DocketId: ' + CAST(@CurrentDocketId AS VARCHAR) + ')';
GO
