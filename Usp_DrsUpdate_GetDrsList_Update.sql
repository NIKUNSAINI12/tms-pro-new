USE [MKFoods]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[Usp_DrsUpdate_GetDrsList]
    @FromDate DATE,
    @ToDate DATE,
    @DrsNos VARCHAR(MAX) = '',
    @LocationId SMALLINT = 0,
    @CompanyId TINYINT = 0,
    @FEUserId INT = 0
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
    WHERE   h.IsCancel = 0
            AND h.FEUserId = @FEUserId
            -- Only show DRS screen if there is at least ONE pending docket
            AND EXISTS (
                SELECT 1 FROM dbo.CL_Drs_Detail d
                WHERE d.DrsId = h.DrsId
                AND ISNULL(d.IsClosed, 0) = 0
                AND d.DeliveryDateTime IS NULL
                AND ISNULL(d.IsDelivered, 0) = 0
                AND ISNULL(d.PartDeliveryReasonId, 0) = 0
                AND ISNULL(d.UndeliveredReasonId, 0) = 0
            )
            AND (
                (h.DrsNo IN (SELECT Items FROM dbo.Split(@DrsNos, ',')) AND ISNULL(@DrsNos, '') != '')
                OR
                (ISNULL(@DrsNos, '') = '')
            )
    ORDER BY h.DrsDate DESC;

    SET NOCOUNT OFF;
END;
GO
