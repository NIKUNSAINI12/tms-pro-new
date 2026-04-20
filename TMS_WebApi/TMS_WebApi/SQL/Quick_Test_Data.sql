USE [MKFoods]
GO

SET NOCOUNT ON;

-- 1. CLEANUP PREVIOUS ATTEMPTS (Full Dependency Tree)
DELETE FROM CL_Drs_Collection_History WHERE DrsId = 8802;
DELETE FROM CL_Drs_Detail_Part WHERE DrsId = 8802;
DELETE FROM CL_Drs_Charge_Detail WHERE DrsId = 8802; -- Added this
DELETE FROM CL_Drs_Detail WHERE DrsId = 8802;
DELETE FROM CL_Drs_Header WHERE DrsId = 8802;

DELETE FROM CL_Docket_Status WHERE DocketId = 88002;
DELETE FROM CL_Docket_Charge_Detail WHERE DocketId = 88002;
DELETE FROM CL_Docket_Charge WHERE DocketId = 88002;
DELETE FROM CL_Docket_Invoice_Part WHERE DocketId = 88002;
DELETE FROM CL_Docket_Summary WHERE DocketId = 88002;
DELETE FROM CL_Docket WHERE DocketId = 88002;

-- 2. INSERT NEW DRS 8802
INSERT INTO CL_Drs_Header (DrsId, DrsNo, DrsDate, VehicleNo, VehicleTypeId, FirstDriverName, FirstDriverMobileNo, LocationId, VendorId, VendorName, BookedBy, CompanyId) 
VALUES (8802, 'DRS-CHARGE-TEST-V3', GETDATE(), 'MH-01-XX-9999', 1, 'Vikram Sharma', '9890012345', 1, 1, 'Balaji Transports', 1, 1);

-- 3. INSERT DOCKET 88002
INSERT INTO CL_Docket (DocketId, DocketNo, DocketDate, FromLocationId, ToLocationId, FromCityId, ToCityId, Packages, ActualWeight, ChargedWeight, Edd, CompanyId) 
VALUES (88002, '88001-V3', GETDATE(), 1, 1, 10, 20, 5, 250, 250, DATEADD(DAY, 5, GETDATE()), 1);

INSERT INTO CL_Docket_Summary (DocketId, DocketSuffix, ToLocationId, Packages, ActualWeight, ChargedWeight, UnderDrs, IsDelivered, CurrentLocationId, StatusId, DocketStatus, StockType, StockTypeId) 
VALUES (88002, '.', 1, 5, 250, 250, 1, 0, 1, 5, 'Out for Delivery', 'Standard', 1);

INSERT INTO CL_Docket_Invoice_Part (DocketId, InvoiceId, PartId, PartName, Quantity, PartAmount) 
VALUES 
(88002, 10, 1, 'LED Monitor 32"', 3, 27000), 
(88002, 10, 2, 'Laser Printer', 2, 12000);

INSERT INTO CL_Docket_Charge (DocketId, Freight) 
VALUES (88002, 2500);

INSERT INTO CL_Docket_Charge_Detail (DocketId, ChargeCode, ChargeAmount) 
VALUES (88002, 64, 450);

-- INSERT DOCKET TO DRS
INSERT INTO CL_Drs_Detail (DrsId, DocketId, DocketSuffix, ArrivedPackages, DeliveredPackages, IsDelivered, IsClosed, PendingAmount, AmountCollected) 
VALUES (8802, 88002, '.', 5, 0, 0, 0, 39000, 0);

PRINT '--- NEW TEST DATA CREATED: DRS 8802 ---'
GO
