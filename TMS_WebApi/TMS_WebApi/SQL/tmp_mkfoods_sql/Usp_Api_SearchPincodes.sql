-- =============================================
-- Author:      TMS API
-- Create date: 2026-02-27
-- Description: Search Pincodes and return CityName
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[Usp_Api_SearchPincodes]
    @SearchText VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 20 
        p.PincodeId, 
        p.Pincode, 
        p.CityId,
        c.CityName
    FROM 
        dbo.CL_Master_Pincode p
    LEFT JOIN
        dbo.CL_Master_City c ON p.CityId = c.CityId
    WHERE 
        p.Pincode LIKE @SearchText + '%' 
        AND ISNULL(p.IsActive, 1) = 1
END
GO
