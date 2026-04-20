-- ================================================
-- RTO Schema Changes for TMS_2026
-- Step 1: Add missing columns
-- ================================================

-- Add IsRTO to CL_Drs_Detail (the flag set during DRS close)
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CL_Drs_Detail' AND COLUMN_NAME = 'IsRTO')
    ALTER TABLE CL_Drs_Detail ADD IsRTO BIT NULL DEFAULT 0;

-- Add IsClosed to CL_Drs_Detail (needed to track if a DRS entry was closed)
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CL_Drs_Detail' AND COLUMN_NAME = 'IsClosed')
    ALTER TABLE CL_Drs_Detail ADD IsClosed BIT NULL DEFAULT 0;

-- Add ForwordDocketNo to CL_Docket (same spelling as CJDarcl: "Forword" not "Forward")
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CL_Docket' AND COLUMN_NAME = 'ForwordDocketNo')
    ALTER TABLE CL_Docket ADD ForwordDocketNo VARCHAR(50) NULL;

-- Add IsRTO to CL_Docket for the new return docket
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CL_Docket' AND COLUMN_NAME = 'IsRTO')
    ALTER TABLE CL_Docket ADD IsRTO BIT NULL DEFAULT 0;

PRINT 'Schema changes applied.';

-- ================================================
-- Step 2: Create Usp_Docket_GetRTODocketList
-- ================================================
IF OBJECT_ID('dbo.Usp_Docket_GetRTODocketList', 'P') IS NOT NULL
    DROP PROCEDURE dbo.Usp_Docket_GetRTODocketList;
GO

CREATE PROCEDURE [dbo].[Usp_Docket_GetRTODocketList]
    @FromDate DATE = NULL,
    @ToDate   DATE = NULL,
    @LocationId SMALLINT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        D.DocketId,
        D.DocketNo,
        D.DocketDate,
        DD.DeliveryDate     AS ClosedDate,
        ISNULL(OriginLoc.LocationName, '') AS OriginLocationName,
        ISNULL(DD2.ConsignorName, '')       AS ConsignorName,
        ISNULL(DD2.ConsigneeName, '')       AS ConsigneeName,
        ISNULL(DD2.ConsignorAddress1, '')   AS ConsignorAddress1,
        ISNULL(DD2.ConsigneeAddress1, '')   AS ConsigneeAddress1,
        ISNULL(DD2.ConsignorMobileNo, '')   AS ConsignorMobileNo,
        ISNULL(DD2.ConsigneeMobileNo, '')   AS ConsigneeMobileNo,
        D.Packages,
        D.ActualWeight,
        D.ToLocationId,
        D.FromLocationId,
        D.FromCityId,
        D.ToCityId,
        D.PaybasId,
        D.TransportModeId
    FROM
        dbo.CL_Drs_Detail AS DD
    INNER JOIN
        dbo.CL_Docket AS D ON DD.DocketId = D.DocketId
    INNER JOIN
        dbo.CL_Master_Location AS OriginLoc ON D.FromLocationId = OriginLoc.LocationId
    LEFT JOIN
        dbo.CL_Docket_Detail AS DD2 ON D.DocketId = DD2.DocketId
    LEFT JOIN
        dbo.CL_Docket FD ON D.DocketNo = FD.ForwordDocketNo
    WHERE
        ISNULL(DD.IsRTO, 0) = 1
        AND ISNULL(DD.IsClosed, 0) = 1
        AND FD.ForwordDocketNo IS NULL         -- not yet processed into a new docket
        AND (@FromDate IS NULL OR D.DocketDate >= @FromDate)
        AND (@ToDate IS NULL OR D.DocketDate <= @ToDate)
        AND (@LocationId IS NULL OR D.ToLocationId = @LocationId)
    ORDER BY
        D.DocketDate DESC, D.DocketNo DESC;
END;
GO

PRINT 'Usp_Docket_GetRTODocketList created.';
