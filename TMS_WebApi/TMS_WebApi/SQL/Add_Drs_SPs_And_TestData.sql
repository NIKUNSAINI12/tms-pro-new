-- ==========================================================
-- Migration Script: DRS, Dockets, and Items (Parts)
-- Includes Stored Procedures and Dummy Test Data
-- ==========================================================

USE [MKFoods]
GO

-- 1. Ensure Table Structures Exist (Guessing from SP usage)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'CL_Docket_Invoice_Part')
BEGIN
    CREATE TABLE [dbo].[CL_Docket_Invoice_Part](
        [DocketId] [bigint] NOT NULL,
        [InvoiceId] [bigint] NOT NULL,
        [PartId] [int] NOT NULL,
        [PartName] [varchar](200) NULL,
        [Quantity] [decimal](18, 2) NULL,
        [PartAmount] [decimal](18, 2) NULL,
        [IsCod] [bit] DEFAULT 0
    );
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'CL_Drs_Detail_Part')
BEGIN
    CREATE TABLE [dbo].[CL_Drs_Detail_Part](
        [Id] [bigint] IDENTITY(1,1) PRIMARY KEY,
        [DrsId] [bigint] NOT NULL,
        [DocketId] [bigint] NOT NULL,
        [DocketSuffix] [varchar](5) NULL,
        [InvoiceId] [bigint] NULL,
        [PartId] [int] NULL,
        [PartName] [varchar](200) NULL,
        [TotalQty] [decimal](18, 2) NULL,
        [DeliveredQty] [decimal](18, 2) NULL,
        [DriverName] [varchar](100) NULL,
        [DriverPhone] [varchar](20) NULL,
        [VehicleNo] [varchar](20) NULL,
        [Latitude] [varchar](50) NULL,
        [Longitude] [varchar](50) NULL,
        [DeliveredOn] [datetime] DEFAULT GETDATE()
    );
END
GO

-- 2. Create Stored Procedures
-- A. Usp_DrsUpdate_GetDrsList
CREATE OR ALTER PROCEDURE [dbo].[Usp_DrsUpdate_GetDrsList]
    @FromDate DATE,
    @ToDate DATE,
    @DrsNos VARCHAR(MAX),
    @LocationId INT,
    @CompanyId INT
AS
BEGIN
    SELECT 
        DH.DrsId,
        DH.DrsNo,
        DH.DrsDate,
        DH.TotalDocket,
        DH.TotalPackages,
        DH.TotalActualWeight,
        DH.VehicleNo,
        DH.FirstDriverName AS DriverName,
        'N/A' AS VendorName,
        'Test Route' AS RouteName,
        CASE WHEN EXISTS (
            SELECT 1 FROM CL_Drs_Detail DD 
            INNER JOIN CL_Docket_Invoice_Part DIP ON DIP.DocketId = DD.DocketId 
            WHERE DD.DrsId = DH.DrsId
        ) THEN 1 ELSE 0 END AS HasParts
    FROM CL_Drs_Header DH
    WHERE DH.LocationId = @LocationId
    AND DH.DrsDate BETWEEN @FromDate AND @ToDate
    AND (@DrsNos = '' OR DH.DrsNo LIKE '%' + @DrsNos + '%')
    ORDER BY DH.DrsDate DESC;
END;
GO

-- B. Usp_DrsUpdate_GetDrsDocketListById
CREATE OR ALTER PROCEDURE [dbo].[Usp_DrsUpdate_GetDrsDocketListById]
    @DrsId BIGINT,
    @LocationId INT,
    @CompanyId INT
AS
BEGIN
    -- Header
    SELECT DH.*, DH.FirstDriverName AS DriverName, 'Test Route' AS RouteName
    FROM CL_Drs_Header DH WHERE DH.DrsId = @DrsId;

    -- Dockets
    SELECT 
        D.DocketId,
        D.DocketNo,
        DS.DocketSuffix,
        D.DocketDate AS DocketDate,
        ISNULL(DD.ConsignorName, 'N/A') AS ConsignorName,
        ISNULL(DD.ConsigneeName, 'N/A') AS ConsigneeName,
        ISNULL(DI.TotalPackages, 0) AS [Packages],
        ISNULL(DI.TotalActualWeight, 0) AS ActualWeight,
        ISNULL(DI.TotalChargedWeight, 0) AS ChargedWeight,
        MLF.LocationName AS Origin,
        MLT.LocationName AS Destination,
        ISNULL(PG.CodeDescription, 'Paid') AS Paybas,
        DS.DeliveredPackages,
        DS.IsDelivered,
        ISNULL(DD.ConsigneeAddress1, '') AS ConsigneeAddress,
        ISNULL(DD.ConsigneePincode, '') AS ConsigneePincode,
        ISNULL(MC.CityName, '') AS ConsigneeCity,
        ISNULL(CAST(DD.ConsigneeLatitude AS VARCHAR(50)), '') AS Latitude,
        ISNULL(CAST(DD.ConsigneeLongitude AS VARCHAR(50)), '') AS Longitude
    FROM CL_Drs_Detail DD_L 
    INNER JOIN CL_Docket D ON D.DocketId = DD_L.DocketId
    LEFT JOIN CL_Docket_Detail DD ON DD.DocketId = D.DocketId
    LEFT JOIN CL_Docket_Summary DS ON DS.DocketId = D.DocketId
    LEFT JOIN CL_Master_Location MLF ON MLF.LocationId = D.FromLocationId
    LEFT JOIN CL_Master_Location MLT ON MLT.LocationId = D.ToLocationId
    LEFT JOIN CL_Master_City MC ON MC.CityId = DD.ConsigneeCityId
    LEFT JOIN CL_Master_General PG ON PG.CodeTypeId = 15 AND PG.CodeId = D.PaybasId
    OUTER APPLY (
        SELECT SUM(Packages) AS TotalPackages, SUM(ActualWeight) AS TotalActualWeight, SUM(ChargedWeight) AS TotalChargedWeight
        FROM CL_Docket_Invoice WHERE DocketId = D.DocketId
    ) DI
    WHERE DD_L.DrsId = @DrsId AND ISNULL(DS.IsDelivered, 0) = 0;
END;
GO

-- C. Usp_Drs_GetDocketParts
CREATE OR ALTER PROCEDURE [dbo].[Usp_Drs_GetDocketParts]
    @DocketId BIGINT
AS
BEGIN
    SELECT 
        IP.InvoiceId,
        IP.PartId,
        IP.PartName,
        IP.Quantity AS TotalQty,
        ISNULL((SELECT SUM(DeliveredQty) FROM CL_Drs_Detail_Part WHERE DocketId = @DocketId AND PartId = IP.PartId), 0) AS DeliveredSoFar,
        IP.Quantity - ISNULL((SELECT SUM(DeliveredQty) FROM CL_Drs_Detail_Part WHERE DocketId = @DocketId AND PartId = IP.PartId), 0) AS RemainingQty,
        CASE WHEN IP.Quantity <= ISNULL((SELECT SUM(DeliveredQty) FROM CL_Drs_Detail_Part WHERE DocketId = @DocketId AND PartId = IP.PartId), 0) THEN 1 ELSE 0 END AS IsFullyDelivered,
        IP.PartAmount,
        IP.IsCod
    FROM CL_Docket_Invoice_Part IP
    WHERE IP.DocketId = @DocketId;
END;
GO

-- D. Usp_Api_GetDrsReasons
CREATE OR ALTER PROCEDURE [dbo].[Usp_Api_GetDrsReasons]
AS
BEGIN
    -- Return some dummy reasons (these codes used in frontend: 40/41/42)
    SELECT 40 AS CodeTypeId, 1 AS ReasonId, 'Long Route' AS ReasonLabel
    UNION ALL SELECT 40, 2, 'Heavy Traffic' AS ReasonLabel
    UNION ALL SELECT 41, 3, 'Recipient Not Available' AS ReasonLabel
    UNION ALL SELECT 42, 4, 'Refused to Accept' AS ReasonLabel
    UNION ALL SELECT 42, 5, 'Address Not Found' AS ReasonLabel;
END;
GO

-- 3. Insert Dummy Test Data (Clean up before insert if necessary)
-- Master data (HQ)
IF NOT EXISTS (SELECT 1 FROM CL_Master_Location WHERE LocationId = 1)
    INSERT INTO CL_Master_Location (LocationId, LocationCode, LocationName, CityId, IsActive)
    VALUES (1, 'HQ', 'Headquarters', 1, 1);

DECLARE @Docket1Id BIGINT = 10001;
DECLARE @Docket2Id BIGINT = 10002;
DECLARE @DrsId BIGINT = 5001;

-- Reset previous test data
DELETE FROM CL_Drs_Detail WHERE DrsId = @DrsId;
DELETE FROM CL_Drs_Header WHERE DrsId = @DrsId;
DELETE FROM CL_Docket_Invoice_Part WHERE DocketId IN (@Docket1Id, @Docket2Id);
DELETE FROM CL_Docket_Invoice WHERE DocketId IN (@Docket1Id, @Docket2Id);
DELETE FROM CL_Docket_Summary WHERE DocketId IN (@Docket1Id, @Docket2Id);
DELETE FROM CL_Docket_Detail WHERE DocketId IN (@Docket1Id, @Docket2Id);
DELETE FROM CL_Docket WHERE DocketId IN (@Docket1Id, @Docket2Id);
DELETE FROM CL_Drs_Detail_Part WHERE DrsId = @DrsId;

-- DOCKET 1: Multiple Items
INSERT INTO CL_Docket (DocketId, DocketNo, FromLocationId, ToLocationId, CompanyId, Edd)
VALUES (@Docket1Id, 'HQTR-TEST-101', 1, 1, 1, DATEADD(DAY, 2, GETDATE()));

INSERT INTO CL_Docket_Detail (DocketId, ConsignorId, ConsigneeId, DocketDateTime)
VALUES (@Docket1Id, 101, 102, GETDATE());

INSERT INTO CL_Docket_Summary (DocketId, StatusId, StockTypeId, CurrentLocationId, UnderDrs, IsDelivered, DocketSuffix, DocketStatus)
VALUES (@Docket1Id, 5, 4, 1, 1, 0, '.', 'Gone For Delivery');

INSERT INTO CL_Docket_Invoice (DocketId, InvoiceNo, Packages, ActualWeight, ChargedWeight)
VALUES (@Docket1Id, 'INV-101', 3, 45.00, 50.00);

-- Items for Docket 1
INSERT INTO CL_Docket_Invoice_Part (DocketId, InvoiceId, PartId, PartName, Quantity, PartAmount, IsCod)
VALUES (@Docket1Id, 201, 1, 'Monitor 24 inch', 2, 8000.00, 1);
INSERT INTO CL_Docket_Invoice_Part (DocketId, InvoiceId, PartId, PartName, Quantity, PartAmount, IsCod)
VALUES (@Docket1Id, 201, 2, 'Keyboard Mechanical', 5, 1500.00, 1);
INSERT INTO CL_Docket_Invoice_Part (DocketId, InvoiceId, PartId, PartName, Quantity, PartAmount, IsCod)
VALUES (@Docket1Id, 202, 3, 'Gaming Mouse RGB', 10, 800.00, 0);

-- DOCKET 2: Single Item
INSERT INTO CL_Docket (DocketId, DocketNo, FromLocationId, ToLocationId, CompanyId, Edd)
VALUES (@Docket2Id, 'HQTR-TEST-102', 1, 1, 1, DATEADD(DAY, 1, GETDATE()));

INSERT INTO CL_Docket_Detail (DocketId, ConsignorId, ConsigneeId, DocketDateTime)
VALUES (@Docket2Id, 101, 102, GETDATE());

INSERT INTO CL_Docket_Summary (DocketId, StatusId, StockTypeId, CurrentLocationId, UnderDrs, IsDelivered, DocketSuffix, DocketStatus)
VALUES (@Docket2Id, 5, 4, 1, 1, 0, '.', 'Gone For Delivery');

INSERT INTO CL_Docket_Invoice (DocketId, InvoiceNo, Packages, ActualWeight, ChargedWeight)
VALUES (@Docket2Id, 'INV-102', 1, 12.00, 15.00);

INSERT INTO CL_Docket_Invoice_Part (DocketId, InvoiceId, PartId, PartName, Quantity, PartAmount, IsCod)
VALUES (@Docket2Id, 203, 1, 'Laser Printer L2', 1, 12000.00, 1);

-- DRS HEADER
INSERT INTO CL_Drs_Header (DrsId, DrsNo, DrsDate, LocationId, VendorId, FirstDriverName, FirstDriverMobileNo, VehicleNo, IsUpdated, TotalDocket, TotalPackages, TotalActualWeight)
VALUES (@DrsId, 'DRS-BOM-001', GETDATE(), 1, 1, 'Rahul Sharma', '9890012345', 'MH-04-AB-1234', 0, 2, 4, 57.00);

-- DRS DETAILS
INSERT INTO CL_Drs_Detail (DrsId, DocketId, DocketSuffix, IsDelivered, DeliveredPackages, IsClosed)
VALUES (@DrsId, @Docket1Id, '.', 0, 0, 0);

INSERT INTO CL_Drs_Detail (DrsId, DocketId, DocketSuffix, IsDelivered, DeliveredPackages, IsClosed)
VALUES (@DrsId, @Docket2Id, '.', 0, 0, 0);

PRINT 'Stored Procedures and Dummy Data for DRS/Items Successfully Implemented.';
GO
