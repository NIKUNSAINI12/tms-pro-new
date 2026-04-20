USE [MKFoods]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[Usp_DrsUpdate_GetDrsDocketListById]
    @DrsId BIGINT, 
    @LocationId SMALLINT = 0, 
    @CompanyId TINYINT = 0,
    @FEUserId INT = 0
AS
BEGIN
    SET NOCOUNT ON;

    -- 1. DRS Header Query
    SELECT  h.DrsId,
            h.DrsNo, 
            h.DrsDate, 
            h.StartKm,
            h.FirstDriverName AS DriverName,
            h.VehicleNo, 
            h.TotalDocket, 
            h.TotalPackages, 
            h.TotalActualWeight,
            ISNULL(fc.CityName,'') + CASE WHEN h.ToCityId > 0 THEN ' ~ ' + ISNULL(tc.CityName,'') ELSE '' END AS RouteName
    FROM    dbo.CL_Drs_Header h
    LEFT JOIN dbo.CL_Master_City fc ON fc.CityId = h.FromCityId AND h.FromCityId > 0
    LEFT JOIN dbo.CL_Master_City tc ON tc.CityId = h.ToCityId AND h.ToCityId > 0
    WHERE   h.DrsId = @DrsId 
            AND h.IsCancel = 0;

    -- 2. Docket Details Query
    SELECT  d.DocketId,
            d.DocketSuffix,
            dk.DocketNo,
            dk.DocketDate,
            dd.ConsignorName,
            dd.ConsigneeName,
            dk.Packages,
            dk.ActualWeight,
            dk.ChargedWeight,
            fl.LocationCode AS Origin,
            tl.LocationCode AS Destination,
            pb.CodeDescription AS Paybas,
            d.DeliveredPackages,
            ISNULL(d.IsDelivered, 0) AS IsDelivered,
            dd.ConsigneeAddress1 AS ConsigneeAddress,
            dd.ConsigneePincode,
            ct.CityName AS ConsigneeCity,
            ISNULL(STUFF((SELECT ',' + CONVERT(varchar,b.BarCode) FROM CL_BarCode_Trn b
                WHERE b.documentId=dk.DocketId AND b.documentType='Docket' FOR XML PATH('')),1,1,''),'--') DocketNoBarcode,
            '' AS DocketNoBarcodeScan
    FROM    dbo.CL_Drs_Detail d
    INNER JOIN dbo.CL_Docket dk ON dk.DocketId = d.DocketId
    LEFT JOIN dbo.CL_Docket_Detail dd ON dd.DocketId = d.DocketId
    LEFT JOIN dbo.CL_Master_Location fl ON fl.LocationId = dk.FromLocationId
    LEFT JOIN dbo.CL_Master_Location tl ON tl.LocationId = dk.ToLocationId
    LEFT JOIN dbo.CL_Master_General pb ON pb.CodeTypeId = 14 AND pb.CodeId = dk.PaybasId
    LEFT JOIN dbo.CL_Master_City ct ON ct.CityId = dd.ConsigneeCityId
    WHERE   d.DrsId = @DrsId;

    SET NOCOUNT OFF;
END;
GO
