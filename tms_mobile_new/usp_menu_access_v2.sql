CREATE PROCEDURE [dbo].[Usp_Api_GetMenuAccess_v2]
    @UserId INT = 0,
    @CompanyId INT = 1
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CompId TINYINT = ISNULL(NULLIF(@CompanyId, 0), 1);

    SELECT MenuKey, IsVisible, Category, AllowedDistance, IsRequired
    FROM dbo.DashboardMenuAccess
    WHERE (CompanyId = @CompId OR CompanyId IS NULL)
      AND (UserId = @UserId OR UserId IS NULL)
    ORDER BY UserId DESC, Id ASC;

    SET NOCOUNT OFF;
END;
