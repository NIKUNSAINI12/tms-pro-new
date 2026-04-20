-- ==============================================================
-- Script to Insert Dummy Data for DRS, Dockets, and Parts
-- Use this for testing the TMS Mobile App
-- ==============================================================

USE [TMS_2026]
GO

-- 1. Ensure minimal master data exists
IF NOT EXISTS (SELECT 1 FROM CL_Master_Location WHERE LocationId = 1)
    INSERT INTO CL_Master_Location (LocationId, LocationCode, LocationName, CityId, IsActive)
    VALUES (1, 'HQ', 'Headquarters', 1, 1);

IF NOT EXISTS (SELECT 1 FROM CL_Master_Customer WHERE CustomerId = 101)
    INSERT INTO CL_Master_Customer (CustomerId, CustomerCode, CustomerName, IsActive)
    VALUES (101, 'C001', 'Test Consignor', 1);

IF NOT EXISTS (SELECT 1 FROM CL_Master_Customer WHERE CustomerId = 102)
    INSERT INTO CL_Master_Customer (CustomerId, CustomerCode, CustomerName, IsActive)
    VALUES (102, 'C002', 'Test Consignee', 1);

-- 2. Create Dummy Dockets
DECLARE @Docket1Id BIGINT = 10001;
DECLARE @Docket2Id BIGINT = 10002;
DECLARE @DrsId BIGINT = 5001;

IF NOT EXISTS (SELECT 1 FROM CL_Docket WHERE DocketId = @Docket1Id)
BEGIN
    -- Docket 1: HQTR-TEST-001
    INSERT INTO CL_Docket (DocketId, DocketNo, FromLocationId, ToLocationId, CompanyId, Edd)
    VALUES (@Docket1Id, 'HQTR-TEST-001', 1, 1, 1, DATEADD(DAY, 2, GETDATE()));

    INSERT INTO CL_Docket_Detail (DocketId, ConsignorId, ConsigneeId, DocketDateTime)
    VALUES (@Docket1Id, 101, 102, GETDATE());

    INSERT INTO CL_Docket_Summary (DocketId, DocketNo, StatusId, StockTypeId, CurrentLocationId, UnderDrs, IsDelivered, DocketSuffix, DocketStatus)
    VALUES (@Docket1Id, 'HQTR-TEST-001', 5, 4, 1, 1, 0, '.', 'Gone For Delivery');

    -- Parts for Docket 1
    INSERT INTO CL_Docket_Invoice_Part (DocketId, InvoiceId, PartId, PartName, Quantity, PartAmount)
    VALUES (@Docket1Id, 9001, 1, 'Engine Component A', 10, 5000.00);
    INSERT INTO CL_Docket_Invoice_Part (DocketId, InvoiceId, PartId, PartName, Quantity, PartAmount)
    VALUES (@Docket1Id, 9001, 2, 'Brake Pad X', 20, 1200.00);
    INSERT INTO CL_Docket_Invoice_Part (DocketId, InvoiceId, PartId, PartName, Quantity, PartAmount)
    VALUES (@Docket1Id, 9002, 3, 'Oil Filter Z', 5, 800.00);
    
    -- Also insert into CL_Docket_Invoice for summary weights used in some SPs
    INSERT INTO CL_Docket_Invoice (DocketId, InvoiceNo, Packages, ActualWeight, ChargedWeight)
    VALUES (@Docket1Id, 'INV-001', 35, 150.50, 160.00);
END

IF NOT EXISTS (SELECT 1 FROM CL_Docket WHERE DocketId = @Docket2Id)
BEGIN
    -- Docket 2: HQTR-TEST-002
    INSERT INTO CL_Docket (DocketId, DocketNo, FromLocationId, ToLocationId, CompanyId, Edd)
    VALUES (@Docket2Id, 'HQTR-TEST-002', 1, 1, 1, DATEADD(DAY, 1, GETDATE()));

    INSERT INTO CL_Docket_Detail (DocketId, ConsignorId, ConsigneeId, DocketDateTime)
    VALUES (@Docket2Id, 101, 102, GETDATE());

    INSERT INTO CL_Docket_Summary (DocketId, DocketNo, StatusId, StockTypeId, CurrentLocationId, UnderDrs, IsDelivered, DocketSuffix, DocketStatus)
    VALUES (@Docket2Id, 'HQTR-TEST-002', 5, 4, 1, 1, 0, '.', 'Gone For Delivery');

    -- Part for Docket 2
    INSERT INTO CL_Docket_Invoice_Part (DocketId, InvoiceId, PartId, PartName, Quantity, PartAmount)
    VALUES (@Docket2Id, 9003, 1, 'Electronic Control Unit', 1, 25000.00);

    INSERT INTO CL_Docket_Invoice (DocketId, InvoiceNo, Packages, ActualWeight, ChargedWeight)
    VALUES (@Docket2Id, 'INV-002', 1, 12.00, 15.00);
END

-- 3. Create Dummy DRS
IF NOT EXISTS (SELECT 1 FROM CL_Drs_Header WHERE DrsId = @DrsId)
BEGIN
    INSERT INTO CL_Drs_Header (DrsId, DrsNo, DrsDate, LocationId, VendorId, FirstDriverId, FirstDriverName, FirstDriverMobileNo, VehicleNo, IsUpdated, TotalDocket, TotalPackages, TotalActualWeight)
    VALUES (@DrsId, 'DRS-TEST-001', GETDATE(), 1, 1, 1, 'Test Driver', '9876543210', 'MH-12-PQ-1234', 0, 2, 36, 162.50);

    -- Associate Dockets with DRS
    INSERT INTO CL_Drs_Detail (DrsId, DocketId, DocketSuffix, IsDelivered, DeliveredPackages, IsClosed)
    VALUES (@DrsId, @Docket1Id, '.', 0, 0, 0);

    INSERT INTO CL_Drs_Detail (DrsId, DocketId, DocketSuffix, IsDelivered, DeliveredPackages, IsClosed)
    VALUES (@DrsId, @Docket2Id, '.', 0, 0, 0);
END

PRINT 'Dummy Data Successfully Inserted.';
GO
