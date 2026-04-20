ALTER PROCEDURE [dbo].[Usp_DrsUpdate_GetDrsList]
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
