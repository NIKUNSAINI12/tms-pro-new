USE [MKFoods]
GO

CREATE OR ALTER PROCEDURE [dbo].[Usp_DrsUpdate_GetDrsDocketListById]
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
        ISNULL((SELECT TOP 1 CodeDescription FROM CL_Master_General WHERE CodeTypeId = 14 AND CodeId = D.PaybasId), '-') AS Paybas,
        DD_L.DeliveredPackages,
        DD_L.IsDelivered,
        ISNULL(DD_L.PartDeliveryReasonId, 0) AS PartDeliveryReasonId,
        ISNULL(DD_L.UndeliveredReasonId, 0) AS UndeliveredReasonId,
        DD.ConsigneeAddress1 AS ConsigneeAddress,
        DD.ConsigneePincode,
        DD.ConsigneeMobileNo,
        MC.CityName AS ConsigneeCity,
        ISNULL(CAST(DD.ConsigneeLatitude AS VARCHAR(50)), '') AS Latitude,
        ISNULL(CAST(DD.ConsigneeLongitude AS VARCHAR(50)), '') AS Longitude,
        CASE WHEN EXISTS (SELECT 1 FROM CL_Docket_Invoice_Part WHERE DocketId = D.DocketId) THEN 1 ELSE 0 END AS HasParts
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
      AND ISNULL(DD_L.UndeliveredReasonId, 0) = 0
      AND ISNULL(DD_L.PartDeliveryReasonId, 0) = 0;
END;
GO
