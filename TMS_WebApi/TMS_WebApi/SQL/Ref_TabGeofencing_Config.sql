-- Reference Script to add Tab-Wise Geofencing Keys
-- Run this to enable/disable geofencing per tab for a specific Company/User

-- 1. DELIVERED GEOFENCING
IF NOT EXISTS (SELECT 1 FROM DashboardMenuAccess WHERE MenuKey = 'delivered_geofencing')
BEGIN
    INSERT INTO DashboardMenuAccess (MenuKey, MenuTitle, Category, IsVisible, AllowedDistance)
    VALUES ('delivered_geofencing', 'Delivered Tab Geofencing', 'DRS', 1, 500)
END
ELSE
BEGIN
    UPDATE DashboardMenuAccess SET IsVisible = 1, AllowedDistance = 500 WHERE MenuKey = 'delivered_geofencing'
END

-- 2. PARTIAL GEOFENCING
IF NOT EXISTS (SELECT 1 FROM DashboardMenuAccess WHERE MenuKey = 'partial_geofencing')
BEGIN
    INSERT INTO DashboardMenuAccess (MenuKey, MenuTitle, Category, IsVisible, AllowedDistance)
    VALUES ('partial_geofencing', 'Partial Tab Geofencing', 'DRS', 1, 500)
END
ELSE
BEGIN
    UPDATE DashboardMenuAccess SET IsVisible = 1, AllowedDistance = 500 WHERE MenuKey = 'partial_geofencing'
END

-- 3. UNDELIVERED GEOFENCING
IF NOT EXISTS (SELECT 1 FROM DashboardMenuAccess WHERE MenuKey = 'undelivered_geofencing')
BEGIN
    INSERT INTO DashboardMenuAccess (MenuKey, MenuTitle, Category, IsVisible, AllowedDistance)
    VALUES ('undelivered_geofencing', 'Undelivered Tab Geofencing', 'DRS', 0, 5000)
END
ELSE
BEGIN
    UPDATE DashboardMenuAccess SET IsVisible = 0, AllowedDistance = 5000 WHERE MenuKey = 'undelivered_geofencing'
END

-- Verification
SELECT MenuKey, MenuTitle, IsVisible, AllowedDistance FROM DashboardMenuAccess WHERE MenuKey LIKE '%geofencing';
