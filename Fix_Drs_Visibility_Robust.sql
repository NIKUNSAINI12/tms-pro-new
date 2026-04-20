USE [MKFoods]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[Usp_DrsUpdate_GetDrsList]
    @FromDate DATE,
    @ToDate DATE,
    @DrsNos VARCHAR(MAX),
    @LocationId SMALLINT,
    @CompanyId TINYINT,
    @FEUserId INT = 0
AS
BEGIN
    SET NOCOUNT ON;
    SELECT  h.DrsId,
            h.DrsNo,
            h.DrsDate,
            (SELECT COUNT(*) 
             FROM CL_Drs_Detail d 
             INNER JOIN CL_Docket dk ON dk.DocketId = d.DocketId
             WHERE d.DrsId = h.DrsId 
               AND dk.IsCancel = 0
               AND ISNULL(d.IsDelivered, 0) = 0 
               AND ISNULL(d.UndeliveredReasonId, 0) = 0) AS TotalDocket,
            (SELECT SUM(ISNULL(d.ArrivedPackages, 0)) 
             FROM CL_Drs_Detail d 
             INNER JOIN CL_Docket dk ON dk.DocketId = d.DocketId
             WHERE d.DrsId = h.DrsId 
               AND dk.IsCancel = 0
               AND ISNULL(d.IsDelivered, 0) = 0 
               AND ISNULL(d.UndeliveredReasonId, 0) = 0) AS TotalPackages,
            (SELECT SUM(ISNULL(dk.ActualWeight, 0)) 
             FROM CL_Drs_Detail d 
             INNER JOIN CL_Docket dk ON dk.DocketId = d.DocketId
             WHERE d.DrsId = h.DrsId 
               AND dk.IsCancel = 0
               AND ISNULL(d.IsDelivered, 0) = 0 
               AND ISNULL(d.UndeliveredReasonId, 0) = 0) AS TotalActualWeight,
            h.VehicleNo,
            h.FirstDriverName AS DriverName,
            ISNULL(fc.CityName, '') + CASE WHEN h.ToCityId > 0 THEN ' ~ ' + ISNULL(tc.CityName,'') ELSE '' END AS RouteName
    FROM    dbo.CL_Drs_Header h
    LEFT JOIN dbo.CL_Master_City fc ON fc.CityId = h.FromCityId AND h.FromCityId > 0
    LEFT JOIN dbo.CL_Master_City tc ON tc.CityId = h.ToCityId AND h.ToCityId > 0
    WHERE   h.LocationId = @LocationId
            AND h.CompanyId = @CompanyId
            AND h.IsCancel = 0
            AND (@FEUserId = 0 OR h.FEUserId = @FEUserId)
            AND (
                    (h.DrsNo IN (SELECT Items FROM dbo.Split(@DrsNos, ',')) AND ISNULL(@DrsNos, '') != '')
                    OR
                    (ISNULL(@DrsNos, '') = '' AND h.DrsDate BETWEEN @FromDate AND @ToDate)
                )
            -- Show DRS only if at least one VALID docket is still pending
            AND EXISTS (
                SELECT 1 
                FROM dbo.CL_Drs_Detail d 
                INNER JOIN dbo.CL_Docket dk ON dk.DocketId = d.DocketId
                WHERE d.DrsId = h.DrsId 
                  AND dk.IsCancel = 0
                  AND ISNULL(d.IsDelivered, 0) = 0 
                  AND ISNULL(d.UndeliveredReasonId, 0) = 0
            );
    SET NOCOUNT OFF;
END;
GO

ALTER PROCEDURE [dbo].[Usp_DrsUpdate_GetDrsDocketListById]
    @DrsId BIGINT,
    @LocationId INT,
    @CompanyId INT,
    @FEUserId INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Header
    SELECT DH.*, DH.FirstDriverName AS DriverName, 
           ISNULL((SELECT CityName FROM CL_Master_City WHERE CityId = DH.FromCityId),'City '+CAST(DH.FromCityId AS VARCHAR)) 
           + ' - ' + 
           ISNULL((SELECT CityName FROM CL_Master_City WHERE CityId = DH.ToCityId),'City '+CAST(DH.ToCityId AS VARCHAR)) AS RouteName
    FROM CL_Drs_Header DH 
    WHERE DH.DrsId = @DrsId;

    -- Dockets
    SELECT 
        D.DocketId,
        D.DocketNo,
        DS.DocketSuffix,
        D.DocketDate,
        DD.ConsignorName,
        DD.ConsigneeName,
        ISNULL(DI.TotalPackages, 0) AS [Packages],
        ISNULL(DI.TotalActualWeight, 0) AS ActualWeight,
        ISNULL(DI.TotalChargedWeight, 0) AS ChargedWeight,
        ISNULL(MLF.LocationCode, CAST(D.FromLocationId AS VARCHAR)) AS Origin,
        ISNULL(MLT.LocationCode, CAST(D.ToLocationId AS VARCHAR)) AS Destination,
        ISNULL((SELECT TOP 1 CodeDescription FROM CL_Master_General WHERE CodeTypeId = 14 AND CodeId = D.PaybasId), '—') AS Paybas,
        DD_L.DeliveredPackages,
        DD_L.IsDelivered,
        DD.ConsigneeAddress1 AS ConsigneeAddress,
        DD.ConsigneePincode,
        MC.CityName AS ConsigneeCity
    FROM CL_Drs_Detail DD_L 
    INNER JOIN CL_Docket D ON D.DocketId = DD_L.DocketId
    LEFT JOIN CL_Docket_Detail DD ON DD.DocketId = D.DocketId
    LEFT JOIN CL_Docket_Summary DS ON DS.DocketId = D.DocketId
    LEFT JOIN CL_Master_Location MLF ON MLF.LocationId = D.FromLocationId
    LEFT JOIN CL_Master_Location MLT ON MLT.LocationId = D.ToLocationId
    LEFT JOIN CL_Master_City MC ON MC.CityId = DD.ConsigneeCityId
    OUTER APPLY (
        SELECT SUM(Packages) AS TotalPackages, SUM(ActualWeight) AS TotalActualWeight, SUM(ChargedWeight) AS TotalChargedWeight
        FROM CL_Docket_Invoice WHERE DocketId = D.DocketId
    ) DI
    WHERE DD_L.DrsId = @DrsId 
      AND D.IsCancel = 0
      AND ISNULL(DD_L.IsDelivered, 0) = 0 
      AND ISNULL(DD_L.UndeliveredReasonId, 0) = 0;
END;
GO
