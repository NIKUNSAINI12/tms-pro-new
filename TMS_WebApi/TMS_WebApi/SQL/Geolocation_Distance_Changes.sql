-- 1. Add AllowedDistance column to DashboardMenuAccess table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[DashboardMenuAccess]') AND name = 'AllowedDistance')
BEGIN
    ALTER TABLE dbo.DashboardMenuAccess ADD AllowedDistance INT NULL;
END
GO

-- 2. Add or configure the geolocation capability for users/companies
IF NOT EXISTS (SELECT 1 FROM dbo.DashboardMenuAccess WHERE MenuKey = 'geolocation_check')
BEGIN
    INSERT INTO dbo.DashboardMenuAccess (MenuKey, MenuTitle, Category, IsVisible, CompanyId, AllowedDistance)
    VALUES ('geolocation_check', 'Geolocation Validation', 'DRS', 1, NULL, 500);
END
ELSE
BEGIN
    UPDATE dbo.DashboardMenuAccess 
    SET AllowedDistance = ISNULL(AllowedDistance, 500)
    WHERE MenuKey = 'geolocation_check';
END
