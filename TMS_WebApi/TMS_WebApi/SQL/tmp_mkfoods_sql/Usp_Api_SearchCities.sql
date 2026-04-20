-- =============================================
-- Author:      TMS API
-- Create date: 2026-02-27
-- Description: Search Cities by Name
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[Usp_Api_SearchCities]
    @SearchText VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 20 
        CityId, 
        CityName 
    FROM 
        dbo.CL_Master_City
    WHERE 
        IsActive = 1 
        AND CityName LIKE '%' + @SearchText + '%'
    ORDER BY 
        CityName ASC;
END
GO
