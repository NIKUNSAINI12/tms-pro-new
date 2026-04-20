USE [MKFoods]
GO

-- =============================================
-- SCRIPT: Create Test DRS (V9 - Handling Registration and Audit fields)
-- =============================================

DECLARE @LocationId INT = 1; -- HQ
DECLARE @CityId INT = 1;     -- Default City
DECLARE @CompanyId INT = 1;
DECLARE @UserId INT = 1;
DECLARE @VendorId INT = 1;
DECLARE @VehicleId INT = 1;
DECLARE @VehicleTypeId INT = 1;
-- Use a very large ID to avoid conflicts
DECLARE @DrsId BIGINT = 99999;
DECLARE @DrsNo VARCHAR(30) = 'DRS-TEST-BREAKDOWN';

-- Cleanup
IF EXISTS (SELECT 1 FROM CL_Drs_Header WHERE DrsNo = @DrsNo)
BEGIN
    DECLARE @OldDrsId BIGINT;
    SELECT @OldDrsId = DrsId FROM CL_Drs_Header WHERE DrsNo = @DrsNo;
    DELETE FROM CL_Drs_Detail WHERE DrsId = @OldDrsId;
    DELETE FROM CL_Drs_Header WHERE DrsId = @OldDrsId;
END

-- 1. HEADER (RegistrationDate, EntryBy, etc.)
INSERT INTO CL_Drs_Header (DrsId, DrsNo, DrsDate, LocationId, CompanyId, FirstDriverName, FirstDriverMobileNo, VehicleNo, IsUpdated, TotalDocket, TotalPackages, TotalActualWeight, BookedBy, VendorId, VendorName, VehicleId, VehicleTypeId, FtlTypeId, RegistrationDate, EntryBy, EntryDate)
VALUES (@DrsId, @DrsNo, GETDATE(), @LocationId, @CompanyId, 'Vikram Singh', '9876543210', 'MH-12-RS-9999', 0, 2, 8, 120.00, @UserId, @VendorId, 'Test Logistics Vendor', @VehicleId, @VehicleTypeId, 0, GETDATE(), @UserId, GETDATE());


-- -------------------------------------------------------------
-- DOCKET 1: Electronic Goods
-- -------------------------------------------------------------
DECLARE @Dkt1Id BIGINT = 999991;
DECLARE @Dkt1No VARCHAR(30) = 'D-ELC-101';

DELETE FROM CL_Docket_Charge WHERE DocketId = @Dkt1Id;
DELETE FROM CL_Docket_Charge_Detail WHERE DocketId = @Dkt1Id;
DELETE FROM CL_Docket_Invoice_Part WHERE DocketId = @Dkt1Id;
DELETE FROM CL_Docket_Summary WHERE DocketId = @Dkt1Id;
DELETE FROM CL_Docket_Detail WHERE DocketId = @Dkt1Id;
DELETE FROM CL_Docket WHERE DocketId = @Dkt1Id;

INSERT INTO CL_Docket (DocketId, DocketNo, DocketDate, FromLocationId, ToLocationId, CompanyId, PaybasId, TransportModeId, Packages, ActualWeight, FromCityId, ToCityId, Edd, ChargedWeight, EntryBy, EntryDate)
VALUES (@Dkt1Id, @Dkt1No, GETDATE(), @LocationId, @LocationId, @CompanyId, 15, 1, 5, 80.00, @CityId, @CityId, DATEADD(DAY, 3, GETDATE()), 85.00, @UserId, GETDATE());

INSERT INTO CL_Docket_Detail (DocketId, ConsignorName, ConsigneeName, ConsigneeAddress1, ConsigneeCityId, ConsigneePincode, ConsignorId, ConsigneeId)
VALUES (@Dkt1Id, 'Samsung India', 'Reliance Digital', 'Main Street Mall, Ground Floor', 1, '400001', 0, 0);

INSERT INTO CL_Docket_Summary (DocketId, StatusId, StockTypeId, IsDelivered, DocketSuffix, DocketStatus, ToLocationId, Packages, ActualWeight, CurrentLocationId, StockType)
VALUES (@Dkt1Id, 5, 4, 0, '.', 'Gone For Delivery', @LocationId, 5, 80.00, @LocationId, 'Stationery Stock');

INSERT INTO CL_Docket_Charge (DocketId, Freight, ContractCustomerId, ContractId, FtlTypeId, RateTypeId, FreightRate) 
VALUES (@Dkt1Id, 2500.00, 0, 0, 0, 1, 500.00);

INSERT INTO CL_Docket_Charge_Detail (DocketId, ChargeCode, ChargeAmount, ChargeRateTypeId) 
VALUES (@Dkt1Id, 64, 450.00, 1);

INSERT INTO CL_Docket_Invoice_Part (DocketId, InvoiceId, PartId, PartName, Quantity, PartAmount, IsCod)
VALUES (@Dkt1Id, 30101, 1, 'LED Monitor 32"', 2, 12000.00, 1);
INSERT INTO CL_Docket_Invoice_Part (DocketId, InvoiceId, PartId, PartName, Quantity, PartAmount, IsCod)
VALUES (@Dkt1Id, 30101, 2, 'Laser Printer', 3, 15000.00, 1);

INSERT INTO CL_Drs_Detail (DrsId, DocketId, DocketSuffix, IsDelivered, DeliveredPackages, IsClosed, ArrivedPackages)
VALUES (@DrsId, @Dkt1Id, '.', 0, 0, 0, 5);


-- -------------------------------------------------------------
-- DOCKET 2: Stationery Supplies
-- -------------------------------------------------------------
DECLARE @Dkt2Id BIGINT = 999992;
DECLARE @Dkt2No VARCHAR(30) = 'D-STN-102';

DELETE FROM CL_Docket_Charge WHERE DocketId = @Dkt2Id;
DELETE FROM CL_Docket_Charge_Detail WHERE DocketId = @Dkt2Id;
DELETE FROM CL_Docket_Invoice_Part WHERE DocketId = @Dkt2Id;
DELETE FROM CL_Docket_Summary WHERE DocketId = @Dkt2Id;
DELETE FROM CL_Docket_Detail WHERE DocketId = @Dkt2Id;
DELETE FROM CL_Docket WHERE DocketId = @Dkt2Id;

INSERT INTO CL_Docket (DocketId, DocketNo, DocketDate, FromLocationId, ToLocationId, CompanyId, PaybasId, TransportModeId, Packages, ActualWeight, FromCityId, ToCityId, Edd, ChargedWeight, EntryBy, EntryDate)
VALUES (@Dkt2Id, @Dkt2No, GETDATE(), @LocationId, @LocationId, @CompanyId, 15, 1, 3, 40.00, @CityId, @CityId, DATEADD(DAY, 3, GETDATE()), 45.00, @UserId, GETDATE());

INSERT INTO CL_Docket_Detail (DocketId, ConsignorName, ConsigneeName, ConsigneeAddress1, ConsigneeCityId, ConsigneePincode, ConsignorId, ConsigneeId)
VALUES (@Dkt2Id, 'Classmate Ltd', 'Office Depot', 'Business Park Avenue, Suite 404', 1, '400013', 0, 0);

INSERT INTO CL_Docket_Summary (DocketId, StatusId, StockTypeId, IsDelivered, DocketSuffix, DocketStatus, ToLocationId, Packages, ActualWeight, CurrentLocationId, StockType)
VALUES (@Dkt2Id, 5, 4, 0, '.', 'Gone For Delivery', @LocationId, 3, 40.00, @LocationId, 'Stationery Stock');

INSERT INTO CL_Docket_Charge (DocketId, Freight, ContractCustomerId, ContractId, FtlTypeId, RateTypeId, FreightRate) 
VALUES (@Dkt2Id, 800.00, 0, 0, 0, 1, 250.00);

INSERT INTO CL_Docket_Charge_Detail (DocketId, ChargeCode, ChargeAmount, ChargeRateTypeId) 
VALUES (@Dkt2Id, 64, 120.00, 1);

INSERT INTO CL_Docket_Invoice_Part (DocketId, InvoiceId, PartId, PartName, Quantity, PartAmount, IsCod)
VALUES (@Dkt2Id, 40101, 1, 'A4 Paper Rims', 10, 250.00, 1);
INSERT INTO CL_Docket_Invoice_Part (DocketId, InvoiceId, PartId, PartName, Quantity, PartAmount, IsCod)
VALUES (@Dkt2Id, 40101, 2, 'Luxury Pen Sets', 5, 1200.00, 1);

INSERT INTO CL_Drs_Detail (DrsId, DocketId, DocketSuffix, IsDelivered, DeliveredPackages, IsClosed, ArrivedPackages)
VALUES (@DrsId, @Dkt2Id, '.', 0, 0, 0, 3);

PRINT 'Final Test DRS Created: ' + @DrsNo;
GO
