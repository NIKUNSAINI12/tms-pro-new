-- =============================================
-- Author:      TMS App
-- Create date: 2026-02-25
-- Description: Gets Docket Details for POD Scan Screen
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[Usp_Api_GetDocketDetailsByNo] 
    @DocketNo varchar(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        hdr.DocketNo,
        hdr.DocketDate as DocketDateTime,
        dtl.ConsignorName,
        dtl.ConsigneeName,
        locFrom.LocationName as Origin,
        locTo.LocationName as Destination,
        smry.Packages as TotalPackages,
        smry.ActualWeight as TotalActualWeight,
        smry.ChargedWeight as TotalChargedWeight,
        stat.CodeDescription as DocketStatus,
        smry.StatusId,
        hdr.FromLocationId,
        hdr.FromCityId,
        hdr.ToLocationId,
        hdr.ToCityId,
        dtl.ConsigneePincode AS ToPincodeId,
        hdr.PaybasId,
        hdr.TransportModeId,
        dtl.ConsignorId,
        dtl.ConsigneeId,
        dtl.ConsignorAddress1,
        dtl.ConsignorPincode,
        dtl.ConsignorCityId,
        conCity.CityName AS ConsignorCityName,
        dtl.ConsigneeAddress1,
        dtl.ConsigneePincode,
        dtl.ConsigneeCityId,
        coneeCity.CityName AS ConsigneeCityName
    FROM 
        dbo.CL_Docket hdr
    INNER JOIN 
        dbo.CL_Docket_Detail dtl ON hdr.DocketId = dtl.DocketId
    LEFT JOIN
        dbo.CL_Master_Location locFrom ON hdr.FromLocationId = locFrom.LocationId
    LEFT JOIN
        dbo.CL_Master_Location locTo ON hdr.ToLocationId = locTo.LocationId
    LEFT JOIN
        dbo.CL_Docket_Summary smry ON hdr.DocketId = smry.DocketId
    LEFT JOIN 
        dbo.CL_Master_General stat ON smry.StatusId = stat.CodeId AND stat.CodeTypeId = 77
    LEFT JOIN
        dbo.CL_Master_City conCity ON dtl.ConsignorCityId = conCity.CityId
    LEFT JOIN
        dbo.CL_Master_City coneeCity ON dtl.ConsigneeCityId = coneeCity.CityId
    WHERE 
        hdr.DocketNo = @DocketNo;

END
GO
