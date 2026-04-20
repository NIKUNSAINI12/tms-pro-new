USE [MKFoods]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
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
        MLF.LocationName AS Origin,
        MLT.LocationName AS Destination,
        (SELECT TOP 1 CodeDescription FROM CL_Master_General WHERE CodeTypeId = 14 AND CodeId = D.PaybasId) AS Paybas,
        DS.DeliveredPackages,
        DS.IsDelivered,
        DD.ConsigneeAddress1 AS ConsigneeAddress,
        DD.ConsigneePincode,
        MC.CityName AS ConsigneeCity
    FROM CL_Drs_Detail DD_L 
    INNER JOIN CL_Docket D ON D.DocketId = DD_L.DocketId
    INNER JOIN CL_Docket_Detail DD ON DD.DocketId = D.DocketId
    INNER JOIN CL_Docket_Summary DS ON DS.DocketId = D.DocketId
    INNER JOIN CL_Master_Location MLF ON MLF.LocationId = D.FromLocationId
    INNER JOIN CL_Master_Location MLT ON MLT.LocationId = D.ToLocationId
    LEFT JOIN CL_Master_City MC ON MC.CityId = DD.ConsigneeCityId
    OUTER APPLY (
        SELECT SUM(Packages) AS TotalPackages, SUM(ActualWeight) AS TotalActualWeight, SUM(ChargedWeight) AS TotalChargedWeight
        FROM CL_Docket_Invoice WHERE DocketId = D.DocketId
    ) DI
    WHERE DD_L.DrsId = @DrsId AND ISNULL(DS.IsDelivered, 0) = 0;
END;
GO
