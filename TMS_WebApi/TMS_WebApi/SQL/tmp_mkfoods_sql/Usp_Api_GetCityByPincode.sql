-- =============================================
-- Author:      TMS API
-- Create date: 2026-02-27
-- Description: Get City details by Pincode
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[Usp_Api_GetCityByPincode]
    @Pincode VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 1 
        c.CityId, 
        c.CityName 
    FROM 
        dbo.CL_Master_Pincode p
    INNER JOIN
        dbo.CL_Master_City c ON p.CityId = c.CityId
    WHERE 
        p.IsActive = 1 
        AND p.Pincode = @Pincode;
END
GO
