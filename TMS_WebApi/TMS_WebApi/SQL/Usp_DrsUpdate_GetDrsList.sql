USE [MKFoods]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:      Antigravity
-- Create date: 2026-03-16
-- Description: Get active DRS list for an FE User. 
--              Ensures DRS stays visible if it has partially delivered dockets.
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[Usp_DrsUpdate_GetDrsList]
    @FromDate DATE,
    @ToDate DATE,
    @DrsNos VARCHAR(MAX),
    @LocationId INT,
    @CompanyId INT,
    @FEUserId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        h.DrsId,
        h.DrsNo,
        h.DrsDate,
        h.TotalDocket,
        h.TotalPackages,
        h.TotalActualWeight,
        h.VehicleNo,
        h.FirstDriverName AS DriverName,
        'N/A' AS VendorName,
        'Test Route' AS RouteName,
        CASE WHEN EXISTS (
            SELECT 1 FROM CL_Drs_Detail DD 
            INNER JOIN CL_Docket_Invoice_Part DIP ON DIP.DocketId = DD.DocketId 
            WHERE DD.DrsId = h.DrsId
        ) THEN 1 ELSE 0 END AS HasParts
    FROM CL_Drs_Header h
    WHERE h.LocationId = @LocationId 
      AND h.CompanyId = @CompanyId 
      AND h.IsCancel = 0 
      AND h.FEUserId = @FEUserId
      AND (
          (@DrsNos != '' AND h.DrsNo IN (SELECT Items FROM dbo.Split(@DrsNos, ',')))
          OR 
          (@DrsNos = '' AND h.DrsDate BETWEEN @FromDate AND @ToDate)
      )
      AND EXISTS (
          SELECT 1 FROM CL_Drs_Detail d 
          WHERE d.DrsId = h.DrsId 
          AND (
              -- Case 1: Not delivered at all
              (ISNULL(d.IsDelivered, 0) = 0 AND ISNULL(d.UndeliveredReasonId, 0) = 0)
              OR 
              -- Case 2: Partially delivered (some boxes remaining)
              (ISNULL(d.DeliveredPackages, 0) < ISNULL(d.ArrivedPackages, 0) AND ISNULL(d.UndeliveredReasonId, 0) = 0)
          )
      )
    ORDER BY h.DrsDate DESC;
    SET NOCOUNT OFF;
END;
GO
