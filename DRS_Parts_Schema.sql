-- Step 1: Add missing columns to CL_Docket_Invoice_Part (align with reference schema)
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='CL_Docket_Invoice_Part' AND COLUMN_NAME='Length')
    ALTER TABLE CL_Docket_Invoice_Part ADD Length numeric(9,2) NULL;
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='CL_Docket_Invoice_Part' AND COLUMN_NAME='Breadth')
    ALTER TABLE CL_Docket_Invoice_Part ADD Breadth numeric(9,2) NULL;
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='CL_Docket_Invoice_Part' AND COLUMN_NAME='Height')
    ALTER TABLE CL_Docket_Invoice_Part ADD Height numeric(9,2) NULL;
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='CL_Docket_Invoice_Part' AND COLUMN_NAME='VolumetricWeight')
    ALTER TABLE CL_Docket_Invoice_Part ADD VolumetricWeight numeric(18,3) NULL;
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='CL_Docket_Invoice_Part' AND COLUMN_NAME='weight')
    ALTER TABLE CL_Docket_Invoice_Part ADD weight numeric(12,3) NULL;
PRINT 'CL_Docket_Invoice_Part columns updated.';

-- Step 2: Create history table for part-level delivery tracking
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME='CL_Drs_Detail_Part')
BEGIN
    CREATE TABLE dbo.CL_Drs_Detail_Part (
        Id           BIGINT IDENTITY(1,1) PRIMARY KEY,
        DrsId        BIGINT NOT NULL,
        DocketId     BIGINT NOT NULL,
        DocketSuffix VARCHAR(10) NOT NULL DEFAULT '.',
        InvoiceId    BIGINT NOT NULL,
        PartId       INT NOT NULL,
        PartName     NVARCHAR(100) NOT NULL,
        TotalQty     NUMERIC(12,3) NOT NULL,   -- original quantity on the docket part
        DeliveredQty NUMERIC(12,3) NOT NULL,   -- delivered in THIS DRS trip
        EntryDate    DATETIME NOT NULL DEFAULT GETDATE()
    );
    PRINT 'CL_Drs_Detail_Part created.';
END
ELSE
    PRINT 'CL_Drs_Detail_Part already exists.';
GO

-- Step 3: Create SP to get docket parts with remaining quantities
IF OBJECT_ID('dbo.Usp_Drs_GetDocketParts','P') IS NOT NULL
    DROP PROCEDURE dbo.Usp_Drs_GetDocketParts;
GO

CREATE PROCEDURE dbo.Usp_Drs_GetDocketParts
    @DocketId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        p.InvoiceId,
        p.PartId,
        p.PartName,
        p.Quantity              AS TotalQty,
        ISNULL(del.DeliveredSoFar, 0) AS DeliveredSoFar,
        p.Quantity - ISNULL(del.DeliveredSoFar, 0) AS RemainingQty,
        CASE WHEN p.Quantity - ISNULL(del.DeliveredSoFar, 0) <= 0 THEN 1 ELSE 0 END AS IsFullyDelivered
    FROM dbo.CL_Docket_Invoice_Part p
    OUTER APPLY (
        SELECT SUM(dp.DeliveredQty) AS DeliveredSoFar
        FROM dbo.CL_Drs_Detail_Part dp
        WHERE dp.DocketId = p.DocketId
          AND dp.InvoiceId = p.InvoiceId
          AND dp.PartId = p.PartId
    ) del
    WHERE p.DocketId = @DocketId
    ORDER BY p.InvoiceId, p.PartId;
END;
GO

PRINT 'Usp_Drs_GetDocketParts created.';
