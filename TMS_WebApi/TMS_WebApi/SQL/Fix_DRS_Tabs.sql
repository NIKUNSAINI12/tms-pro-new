-- Fix missing DRS Status Tabs by making them global (CompanyId = NULL)
-- This ensures they show up for all companies.

UPDATE dbo.DashboardMenuAccess
SET CompanyId = NULL, IsVisible = 1
WHERE MenuKey IN ('drs_status_delivered', 'drs_status_undelivered');

-- Ensure Partial is also there but maybe toggle default visibility if desired
-- Usually, Partial should also be visible if permission is given
IF NOT EXISTS (SELECT 1 FROM dbo.DashboardMenuAccess WHERE MenuKey = 'drs_status_partial')
BEGIN
    INSERT INTO dbo.DashboardMenuAccess (MenuKey, MenuTitle, Category, IsVisible, CompanyId)
    VALUES ('drs_status_partial', 'DRS: Partial Delivery Tab', 'DRS', 1, NULL);
END
ELSE
BEGIN
    UPDATE dbo.DashboardMenuAccess
    SET CompanyId = NULL, IsVisible = 1
    WHERE MenuKey = 'drs_status_partial';
END

-- Verify the changes
SELECT * FROM dbo.DashboardMenuAccess WHERE MenuKey LIKE 'drs_status_%';
