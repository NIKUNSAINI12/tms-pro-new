
CREATE PROCEDURE [dbo].[Usp_DrsUpdate_GetDrsDocketListById]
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
            CASE 
                WHEN h.FromCityId > 0 OR h.ToCityId > 0 THEN 
                    ISNULL(fc.CityName, '') + CASE WHEN h.ToCityId > 0 THEN ' ~ ' + ISNULL(tc.CityName,'') ELSE '' END
                ELSE 
                    ISNULL(lc.CityName, ml.LocationCode)
            END AS RouteName
    FROM    dbo.CL_Drs_Header h
    LEFT JOIN dbo.CL_Master_City fc ON fc.CityId = h.FromCityId AND h.FromCityId > 0
    LEFT JOIN dbo.CL_Master_City tc ON tc.CityId = h.ToCityId AND h.ToCityId > 0
    LEFT JOIN dbo.CL_Master_Location ml ON ml.LocationId = h.LocationId
    LEFT JOIN dbo.CL_Master_City lc ON lc.CityId = ml.CityId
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
            CAST(CASE WHEN ISNULL(d.IsClosed, 0) = 1
                          OR d.DeliveryDateTime IS NOT NULL 
                          OR ISNULL(d.IsDelivered, 0) = 1 
                          OR ISNULL(d.PartDeliveryReasonId, 0) > 0 
                          OR ISNULL(d.UndeliveredReasonId, 0) > 0 
                     THEN 1 ELSE 0 END AS BIT) AS IsProcessed,
            ISNULL(CAST(dd.ConsigneeLatitude AS VARCHAR(50)), '') AS Latitude,
            ISNULL(CAST(dd.ConsigneeLongitude AS VARCHAR(50)), '') AS Longitude,
            ISNULL(STUFF((SELECT ',' + CONVERT(varchar,b.BarCode) FROM CL_BarCode_Trn b
                WHERE b.documentId=dk.DocketId AND b.documentType='Docket' FOR XML PATH('')),1,1,''),'--') DocketNoBarcode,
            '' AS DocketNoBarcodeScan,
            ISNULL(dd.ConsigneeAddress1, '') + ' ' + ISNULL(dd.ConsigneeAddress2, '') AS ConsigneeAddress,
            ISNULL(cc.CityName, '') AS ConsigneeCity,
            ISNULL(dd.ConsigneePincode, '') AS ConsigneePincode,
            ISNULL(dd.ConsigneeMobileNo, '') AS ConsigneeMobileNo
    FROM    dbo.CL_Drs_Detail d
    INNER JOIN dbo.CL_Docket dk ON dk.DocketId = d.DocketId
    LEFT JOIN dbo.CL_Docket_Detail dd ON dd.DocketId = d.DocketId
    LEFT JOIN dbo.CL_Master_Location fl ON fl.LocationId = dk.FromLocationId
    LEFT JOIN dbo.CL_Master_Location tl ON tl.LocationId = dk.ToLocationId
    LEFT JOIN dbo.CL_Master_General pb ON pb.CodeTypeId = 14 AND pb.CodeId = dk.PaybasId
    LEFT JOIN dbo.CL_Master_City cc ON cc.CityId = dd.ConsigneeCityId
    WHERE   d.DrsId = @DrsId
            AND ISNULL(d.IsClosed, 0) = 0
            AND d.DeliveryDateTime IS NULL
            AND ISNULL(d.IsDelivered, 0) = 0
            AND ISNULL(d.PartDeliveryReasonId, 0) = 0
            AND ISNULL(d.UndeliveredReasonId, 0) = 0;

    SET NOCOUNT OFF;
END;