USE [MKFoods]
GO

SET NOCOUNT ON;

-- ID Bumping to 8809 to stay clean
DECLARE @DrsId BIGINT = 8809;
DECLARE @DktId BIGINT = 88009;

-- 1. HEADER (Exhaustive match with your working script)
INSERT INTO CL_Drs_Header (
    DrsId, DrsNo, DrsDate, ManualDrsNo, LocationId, IsBookedByBa, BookedBy, IsAdhoc, VendorId, VendorName, VehicleId, VehicleNo,
    VehicleTypeId, FtlTypeId, RegistrationDate, EngineNo, ChassisNo, RcBookNo, InsuranceValidityDate, FitnessValidityDate,
    PermitValidityDate, FirstDriverName, FirstDriverMobileNo, FirstDriverLicenseNo, FirstDriverLicenseIssueBy,
    FirstDriverLicenseValidityDate, StartKm, EndKm, OutgoingRemark, IsOverLoaded, WeightLoaded, CapacityUtilization,
    TotalDocket, TotalPackages, TotalActualWeight, ContractAmount, BalanceLocationId, AdvanceAmount, FinacialStatus,
    IsCancel, EntryBy, EntryDate, CompanyId, IsUpdated, OtherAmount, EwayBillNo, TransportModeId, IsOutCapacity
) VALUES (
    @DrsId, 'DRS-CHARGE-TEST-V9', GETDATE(), 'M-889', 1, 0, 1, 0, 1, 'Test Logistics Vendor', 1, 'MH-01-XX-9999',
    1, 1, GETDATE(), 'ENG-888', 'CHA-888', 'RC-888', DATEADD(YEAR, 1, GETDATE()), DATEADD(YEAR, 1, GETDATE()),
    DATEADD(YEAR, 1, GETDATE()), 'Vikram Sharma', '9890012345', 'LIC-999', 'RTO',
    DATEADD(YEAR, 5, GETDATE()), 5000, 0, 'Testing Charge Alloc', 0, 120.0, 60.0,
    1, 5, 120.0, 1500.0, 1, 0, 0,
    0, 1, GETDATE(), 1, 0, 0, 'EWAY-889', 1, 0
);

-- 2. DOCKET
INSERT INTO CL_Docket (
    DocketId, DocketNo, DocketDate, FromLocationId, ToLocationId, FromCityId, ToCityId, TransportModeId,
    PaybasId, Edd, Packages, ActualWeight, ChargedWeight, BusinessTypeId, ServiceTypeId, BillLocationId,
    EntryBy, EntryDate, IsCancel, CompanyId
) VALUES (
    @DktId, 'DKT88009-V9', GETDATE(), 1, 1, 1, 1, 1,
    15, DATEADD(DAY, 2, GETDATE()), 5, 80.00, 85.00, 1, 1, 1,
    1, GETDATE(), 0, 1
);

-- 3. SUMMARY
INSERT INTO CL_Docket_Summary (
    DocketId, DocketSuffix, ToLocationId, Packages, ActualWeight, ChargedWeight, CurrentLocationId, 
    LoadingSheetStatus, ManifestStatus, PrsStatus, IsAvailableForDRS, IsDelivered, StatusId, StockTypeId, FlowTypeId,
    StockType, DocketStatus
) VALUES (
    @DktId, '.', 1, 5, 80.00, 85.00, 1, 
    0, 0, 0, 1, 0, 1, 4, 4,
    'Booking Stock', 'Booked'
);

-- 4. CHARGES (MATCHING YOUR WORKING SCRIPT EXACTLY)
INSERT INTO CL_Docket_Charge (DocketId, Freight, ContractCustomerId, ContractId, FtlTypeId, RateTypeId, FreightRate, SubTotal, TaxTotal, GrandTotal) 
VALUES (@DktId, 2500.00, 0, 0, 0, 1, 500.00, 2500.00, 0.00, 2500.00);

-- 5. PARTS
INSERT INTO CL_Docket_Invoice_Part (DocketId, InvoiceId, PartId, PartName, Quantity, PartAmount, IsCod)
VALUES (@DktId, 15, 1, 'LED Monitor 32"', 3, 27000.00, 1);
INSERT INTO CL_Docket_Invoice_Part (DocketId, InvoiceId, PartId, PartName, Quantity, PartAmount, IsCod)
VALUES (@DktId, 15, 2, 'Laser Printer', 2, 12000.00, 1);

INSERT INTO CL_Docket_Charge_Detail (DocketId, ChargeCode, ChargeAmount, ChargeRateTypeId) 
VALUES (@DktId, 64, 450.00, 1);

-- 6. DRS DETAIL
INSERT INTO CL_Drs_Detail (
    DrsId, DocketId, DocketSuffix, IsDelivered, ArrivedPackages, DeliveredPackages, IsClosed, IsRTO, isLabourBill, PendingAmount, AmountCollected
) VALUES 
(@DrsId, @DktId, '.', 0, 5, 0, 0, 0, 0, 39000, 0);

PRINT '--- TEST DATA 8809 CREATED SUCCESSFULLY ---'
GO
