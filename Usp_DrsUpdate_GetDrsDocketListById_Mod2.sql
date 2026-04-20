USE [MKFoods]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER OFF
GO
ALTER   PROCEDURE [dbo].[Usp_DrsUpdate_GetDrsDocketListById]
    @DrsId BIGINT, 
    @LocationId SMALLINT, 
    @CompanyId TINYINT,
    @FEUserId INT = 0
AS
BEGIN
    SET NOCOUNT ON;

    -- Update DRS headers
    SELECT  h.DrsNo, h.DrsDate, h.StartKm,
            h.FirstDriverName AS DriverName,
            h.VehicleNo, h.TotalDocket, h.TotalPackages, h.TotalActualWeight,
            ISNULL(fc.CityName,'') + CASE WHEN h.ToCityId > 0 THEN ' ~ ' + ISNULL(tc.CityName,'') ELSE '' END AS RouteName
    FROM    dbo.CL_Drs_Header h
    LEFT JOIN dbo.CL_Master_City fc ON fc.CityId = h.FromCityId AND h.FromCityId > 0
    LEFT JOIN dbo.CL_Master_City tc ON tc.CityId = h.ToCityId AND h.ToCityId > 0
    WHERE   h.DrsId = @DrsId 
            AND h.IsCancel = 0;

    -- Update Docket details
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
    WHERE   d.DrsId=@DrsId 
            AND DRSHeader.IsCancel=0;

    SET NOCOUNT OFF;
END;
GO
