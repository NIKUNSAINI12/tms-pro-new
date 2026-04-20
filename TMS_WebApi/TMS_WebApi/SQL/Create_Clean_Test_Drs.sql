USE [MKFoods]
GO

-- 1. CLEANUP PREVIOUS TEST IF EXISTS
DELETE FROM CL_Drs_Collection_History WHERE DrsId = 9900;
DELETE FROM CL_Drs_Detail_Part WHERE DrsId = 9900;
DELETE FROM CL_Drs_Detail WHERE DrsId = 9900;
DELETE FROM CL_Drs_Header WHERE DrsId = 9900;
DELETE FROM CL_Docket_Status WHERE DocketId IN (99001, 99002);
DELETE FROM CL_Docket_Summary WHERE DocketId IN (99001, 99002);
DELETE FROM CL_Docket_Charge_Detail WHERE DocketId IN (99001, 99002);
DELETE FROM CL_Docket_Charge WHERE DocketId IN (99001, 99002);
DELETE FROM CL_Docket_Invoice_Part WHERE DocketId IN (99001, 99002);
DELETE FROM CL_Docket WHERE DocketId IN (99001, 99002);

-- 2. CREATE NEW DRS HEADER
INSERT INTO CL_Drs_Header (DrsId, DrsNo, DrsDate, VehicleNo, VehicleTypeId, FirstDriverName, FirstDriverMobileNo, LocationId, VendorId, VendorName, BookedBy, EntryBy, EntryDate, CompanyId)
VALUES (9900, 'DRS-FINAL-TEST-001', GETDATE(), 'MH-01-TEST', 1, 'Final Tester', '9999999999', 1, 1, 'TEST VENDOR', 1, 1, GETDATE(), 1);

-- 3. DOCKET 99001
INSERT INTO CL_Docket (DocketId, DocketNo, DocketDate, FromLocationId, ToLocationId, FromCityId, ToCityId, Packages, ActualWeight, ChargedWeight, Edd, EntryBy, EntryDate, CompanyId)
VALUES (99001, 'DKT99001', GETDATE(), 1, 1, 10, 20, 5, 100, 100, DATEADD(DAY, 3, GETDATE()), 1, GETDATE(), 1);

INSERT INTO CL_Docket_Summary (DocketId, DocketSuffix, ToLocationId, Packages, ActualWeight, ChargedWeight, UnderDrs, IsDelivered, CurrentLocationId, StatusId, DocketStatus, StockType, StockTypeId, EntryBy, EntryDate)
VALUES (99001, '.', 1, 5, 100, 100, 1, 0, 1, 5, 'Out for Delivery', 'Standard', 1, 1, GETDATE());

INSERT INTO CL_Docket_Invoice_Part (DocketId, InvoiceId, PartId, PartName, Quantity, PartAmount, EntryBy, EntryDate)
VALUES 
(99001, 101, 1, 'Part A (High Value)', 2, 6000, 1, GETDATE()),
(99001, 101, 2, 'Part B (Low Value)', 3, 4000, 1, GETDATE());

INSERT INTO CL_Docket_Charge (DocketId, Freight, ServiceTax, DocketCharge, EntryBy, EntryDate)
VALUES (99001, 1000, 0, 0, 1, GETDATE());

INSERT INTO CL_Docket_Charge_Detail (DocketId, ChargeCode, ChargeAmount, EntryBy, EntryDate)
VALUES (99001, 64, 200, 1, GETDATE());

-- 4. DOCKET 99002
INSERT INTO CL_Docket (DocketId, DocketNo, DocketDate, FromLocationId, ToLocationId, FromCityId, ToCityId, Packages, ActualWeight, ChargedWeight, Edd, EntryBy, EntryDate, CompanyId)
VALUES (99002, 'DKT99002', GETDATE(), 1, 1, 10, 20, 5, 200, 200, DATEADD(DAY, 3, GETDATE()), 1, GETDATE(), 1);

INSERT INTO CL_Docket_Summary (DocketId, DocketSuffix, ToLocationId, Packages, ActualWeight, ChargedWeight, UnderDrs, IsDelivered, CurrentLocationId, StatusId, DocketStatus, StockType, StockTypeId, EntryBy, EntryDate)
VALUES (99002, '.', 1, 5, 200, 200, 1, 0, 1, 5, 'Out for Delivery', 'Standard', 1, 1, GETDATE());

INSERT INTO CL_Docket_Invoice_Part (DocketId, InvoiceId, PartId, PartName, Quantity, PartAmount, EntryBy, EntryDate)
VALUES (99002, 102, 1, 'Heavy Machine', 1, 20000, 1, GETDATE());

INSERT INTO CL_Docket_Charge (DocketId, Freight, ServiceTax, DocketCharge, EntryBy, EntryDate)
VALUES (99002, 1000, 0, 0, 1, GETDATE());

INSERT INTO CL_Docket_Charge_Detail (DocketId, ChargeCode, ChargeAmount, EntryBy, EntryDate)
VALUES (99002, 64, 200, 1, GETDATE());

-- 5. LINK DOCKETS TO DRS
INSERT INTO CL_Drs_Detail (DrsId, DocketId, DocketSuffix, ItemPackages, DeliveredPackages, IsDelivered, IsClosed, PendingAmount, AmountCollected, EntryBy, EntryDate)
VALUES 
(9900, 99001, '.', 5, 0, 0, 0, 10000, 0, 1, GETDATE()),
(9900, 99002, '.', 5, 0, 0, 0, 20000, 0, 1, GETDATE());

PRINT '--- CLEAN TEST DRS CREATED SUCCESSFULLY ---'
PRINT 'DRS ID: 9900 (DRS-FINAL-TEST-001)'
GO
