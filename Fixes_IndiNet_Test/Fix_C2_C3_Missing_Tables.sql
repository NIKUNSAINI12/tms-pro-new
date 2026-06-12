-- ================================================================================
-- FIX C2 + C3: Create missing tables in [IndiNet_Test]
-- Tables: CL_Drs_Detail_Part, CL_Drs_Collection_History
-- Required by: Usp_Api_CloseDrs (MERGE statements crash without these tables)
-- Run on: IndiNet_Test database
-- ================================================================================

USE [IndiNet_Test];
GO

-- TABLE 1: CL_Drs_Detail_Part
IF OBJECT_ID('dbo.CL_Drs_Detail_Part', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[CL_Drs_Detail_Part] (
        [Id]             BIGINT         IDENTITY(1,1) NOT NULL CONSTRAINT PK_CL_Drs_Detail_Part PRIMARY KEY,
        [DrsId]          BIGINT         NOT NULL,
        [DocketId]       BIGINT         NOT NULL,
        [DocketSuffix]   VARCHAR(5)     NULL,
        [InvoiceId]      BIGINT         NOT NULL,
        [PartId]         INT            NOT NULL,
        [PartName]       VARCHAR(200)   NULL,
        [TotalQty]       DECIMAL(18,2)  NULL CONSTRAINT DF_CL_Drs_Detail_Part_TotalQty DEFAULT(0),
        [DeliveredQty]   DECIMAL(18,2)  NULL CONSTRAINT DF_CL_Drs_Detail_Part_DeliveredQty DEFAULT(0),
        [DriverName]     NVARCHAR(100)  NULL,
        [DriverPhone]    VARCHAR(20)    NULL,
        [VehicleNo]      VARCHAR(20)    NULL,
        [Latitude]       VARCHAR(50)    NULL,
        [Longitude]      VARCHAR(50)    NULL,
        [EntryDate]      DATETIME       NULL CONSTRAINT DF_CL_Drs_Detail_Part_EntryDate DEFAULT(GETDATE())
    );
    PRINT 'Created table: CL_Drs_Detail_Part';
END
ELSE
    PRINT 'Table already exists: CL_Drs_Detail_Part (skipped)';
GO

-- TABLE 2: CL_Drs_Collection_History
IF OBJECT_ID('dbo.CL_Drs_Collection_History', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[CL_Drs_Collection_History] (
        [Id]              BIGINT         IDENTITY(1,1) NOT NULL CONSTRAINT PK_CL_Drs_Collection_History PRIMARY KEY,
        [DrsId]           BIGINT         NOT NULL,
        [DocketId]        BIGINT         NOT NULL,
        [DocketSuffix]    VARCHAR(5)     NULL,
        [InvoiceId]       BIGINT         NULL,
        [PartId]          INT            NULL,
        [PartName]        VARCHAR(200)   NULL,
        [CollectedAmount] DECIMAL(18,2)  NULL CONSTRAINT DF_CL_Drs_Collection_Amount DEFAULT(0),
        [UpdateBy]        BIGINT         NULL,
        [CollectionDate]  DATETIME       NULL CONSTRAINT DF_CL_Drs_Collection_Date DEFAULT(GETDATE()),
        [DriverName]      NVARCHAR(100)  NULL,
        [DriverPhone]     VARCHAR(20)    NULL,
        [VehicleNo]       VARCHAR(20)    NULL,
        [Latitude]        VARCHAR(50)    NULL,
        [Longitude]       VARCHAR(50)    NULL
    );
    PRINT 'Created table: CL_Drs_Collection_History';
END
ELSE
    PRINT 'Table already exists: CL_Drs_Collection_History (skipped)';
GO

PRINT 'Fix C2+C3 Applied: Both DRS tables created successfully.';
GO
