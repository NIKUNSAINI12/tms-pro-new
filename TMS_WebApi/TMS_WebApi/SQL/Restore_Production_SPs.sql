USE [MKFoods]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- 1. Usp_DrsUpdate_GetDrsList
CREATE OR ALTER PROCEDURE [dbo].[Usp_DrsUpdate_GetDrsList]
    @FromDate DATE,
    @ToDate DATE,
    @DrsNos VARCHAR(MAX),
    @LocationId SMALLINT,
    @CompanyId TINYINT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT  h.DrsId,
            h.DrsNo,
            h.DrsDate,
            h.TotalDocket,
            h.TotalPackages,
            h.TotalActualWeight,
            h.VehicleNo,
            h.FirstDriverName AS DriverName,
            ISNULL(fc.CityName, '') + CASE WHEN h.ToCityId > 0 THEN ' ~ ' + ISNULL(tc.CityName,'') ELSE '' END AS RouteName
    FROM    dbo.CL_Drs_Header h
    LEFT JOIN dbo.CL_Master_City fc ON fc.CityId = h.FromCityId AND h.FromCityId > 0
    LEFT JOIN dbo.CL_Master_City tc ON tc.CityId = h.ToCityId AND h.ToCityId > 0
    WHERE   h.LocationId = @LocationId
            AND h.CompanyId = @CompanyId
            AND h.IsCancel = 0
            AND (
                    (h.DrsNo IN (SELECT Items FROM dbo.Split(@DrsNos, ',')) AND ISNULL(@DrsNos, '') != '')
                    OR
                    (ISNULL(@DrsNos, '') = '' AND h.DrsDate BETWEEN @FromDate AND @ToDate)
                )
            -- Show DRS only if at least one docket is still pending/partially delivered
            AND EXISTS (
                SELECT 1 
                FROM dbo.CL_Drs_Detail d 
                WHERE d.DrsId = h.DrsId 
                  AND ISNULL(d.IsDelivered, 0) = 0 
                  AND ISNULL(d.UndeliveredReasonId, 0) = 0
            );
    SET NOCOUNT OFF;
END;
GO

-- 2. Usp_DrsUpdate_GetDrsDocketListById
CREATE OR ALTER PROCEDURE [dbo].[Usp_DrsUpdate_GetDrsDocketListById]
    @DrsId BIGINT, @LocationId SMALLINT, @CompanyId TINYINT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT  h.DrsNo, h.DrsDate, h.StartKm,
            h.FirstDriverName AS DriverName,
            h.VehicleNo, h.TotalDocket, h.TotalPackages, h.TotalActualWeight,
            ISNULL(fc.CityName,'') + CASE WHEN h.ToCityId > 0 THEN ' ~ ' + ISNULL(tc.CityName,'') ELSE '' END AS RouteName
    FROM    dbo.CL_Drs_Header h
    LEFT JOIN dbo.CL_Master_City fc ON fc.CityId = h.FromCityId AND h.FromCityId > 0
    LEFT JOIN dbo.CL_Master_City tc ON tc.CityId = h.ToCityId AND h.ToCityId > 0
    WHERE   h.DrsId = @DrsId AND h.LocationId = @LocationId AND h.CompanyId = @CompanyId AND h.IsCancel = 0;
    SELECT  DocketId      = d.DocketId,
            DocketSuffix  = d.DocketSuffix,
            DocketNo      = dk.DocketNo,
            DocketDate    = dk.DocketDate,
            ConsignorName = dd.ConsignorName,
            ConsigneeName = dd.ConsigneeName,
            Paybas        = pb.CodeDescription,
            Origin        = fl.LocationCode,
            Destination   = tl.LocationCode,
            Edd           = dk.Edd,
            BookedPackages  = dk.Packages,
            ArrivedPackages = d.ArrivedPackages,
            PendingPackages = d.ArrivedPackages,
            Packages        = dk.Packages,
            ActualWeight    = dk.ActualWeight,
            ISNULL(STUFF((SELECT ',' + CONVERT(varchar,b.BarCode) FROM CL_BarCode_Trn b
                WHERE b.documentId=dk.DocketId AND b.documentType='Docket' FOR XML PATH('')),1,1,''),'--') DocketNoBarcode,
            '' DocketNoBarcodeScan
    FROM    dbo.CL_Drs_Detail d
    CROSS APPLY (SELECT dh.DrsId,dh.LocationId,dh.CompanyId,dh.IsCancel FROM dbo.CL_Drs_Header dh WHERE dh.DrsId=d.DrsId) DRSHeader
    CROSS APPLY (SELECT dk.DocketId,dk.DocketNo,dk.DocketDate,dk.FromLocationId,dk.ToLocationId,dk.PaybasId,dk.Edd,dk.Packages,dk.ActualWeight FROM CL_Docket dk WHERE dk.DocketId=d.DocketId) dk
    CROSS APPLY (SELECT dd.ConsignorName,dd.ConsigneeName FROM dbo.CL_Docket_Detail dd WHERE dd.DocketId=d.DocketId) dd
    CROSS APPLY (SELECT fl.LocationCode FROM dbo.CL_Master_Location fl WHERE fl.LocationId=dk.FromLocationId) fl
    CROSS APPLY (SELECT tl.LocationCode FROM dbo.CL_Master_Location tl WHERE tl.LocationId=dk.ToLocationId) tl
    CROSS APPLY (SELECT pb.CodeDescription FROM dbo.CL_Master_General pb WHERE pb.CodeTypeId=14 AND pb.CodeId=dk.PaybasId) pb
    WHERE   d.DrsId=@DrsId AND DRSHeader.LocationId=@LocationId AND DRSHeader.CompanyId=@CompanyId AND DRSHeader.IsCancel=0;
    SET NOCOUNT OFF;
END;
GO

-- 3. Usp_Drs_GetDocketParts
CREATE OR ALTER PROCEDURE dbo.Usp_Drs_GetDocketParts @DocketId BIGINT AS BEGIN SET NOCOUNT ON; SELECT p.InvoiceId, p.PartId, p.PartName, p.Quantity AS TotalQty, ISNULL(del.DeliveredSoFar, 0) AS DeliveredSoFar, p.Quantity - ISNULL(del.DeliveredSoFar, 0) AS RemainingQty, CASE WHEN p.Quantity - ISNULL(del.DeliveredSoFar, 0) <= 0 THEN 1 ELSE 0 END AS IsFullyDelivered, ISNULL(p.PartAmount, 0) AS PartAmount, ISNULL(p.IsCod, 0) AS IsCod FROM dbo.CL_Docket_Invoice_Part p OUTER APPLY (SELECT SUM(dp.DeliveredQty) AS DeliveredSoFar FROM dbo.CL_Drs_Detail_Part dp WHERE dp.DocketId = p.DocketId AND dp.InvoiceId = p.InvoiceId AND dp.PartId = p.PartId) del WHERE p.DocketId = @DocketId ORDER BY p.InvoiceId, p.PartId; END;
GO

-- 4. Usp_Api_GetDrsReasons
CREATE OR ALTER PROCEDURE [dbo].[Usp_Api_GetDrsReasons]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        CodeTypeId,
        CodeId AS ReasonId,
        CodeDescription AS ReasonLabel
    FROM dbo.CL_Master_General
    WHERE CodeTypeId IN (40, 41, 42)
      AND IsActive = 1
    ORDER BY CodeTypeId, CodeId;
    SET NOCOUNT OFF;
END;
GO
