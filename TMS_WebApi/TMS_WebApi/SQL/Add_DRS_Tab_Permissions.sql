-- Add company-wide permission keys for DRS Status Tabs (UserId is NULL)
-- Defaulting to IsVisible = 1 so the tabs are visible by default for Company 1

IF NOT EXISTS (SELECT 1 FROM DashboardMenuAccess WHERE MenuKey = 'drs_status_delivered' AND (CompanyId = 1 OR CompanyId IS NULL))
    INSERT INTO DashboardMenuAccess (MenuKey, MenuTitle, Category, IsVisible, CompanyId, UserId) 
    VALUES ('drs_status_delivered', 'DRS: Delivered Tab', 'DRS', 1, 1, NULL);

IF NOT EXISTS (SELECT 1 FROM DashboardMenuAccess WHERE MenuKey = 'drs_status_partial' AND (CompanyId = 1 OR CompanyId IS NULL))
    INSERT INTO DashboardMenuAccess (MenuKey, MenuTitle, Category, IsVisible, CompanyId, UserId) 
    VALUES ('drs_status_partial', 'DRS: Partial Delivery Tab', 'DRS', 1, 1, NULL);

IF NOT EXISTS (SELECT 1 FROM DashboardMenuAccess WHERE MenuKey = 'drs_status_undelivered' AND (CompanyId = 1 OR CompanyId IS NULL))
    INSERT INTO DashboardMenuAccess (MenuKey, MenuTitle, Category, IsVisible, CompanyId, UserId) 
    VALUES ('drs_status_undelivered', 'DRS: Undelivered Tab', 'DRS', 1, 1, NULL);

-- Ensure the SP handles User-Specific Overrides by sorting UserId DESC
-- This puts rows with a specific UserId before the rows with UserId IS NULL (Company-wide)
GO

CREATE OR ALTER PROCEDURE [dbo].[Usp_Api_GetDashboardStats]
    @UserId INT = 0,
    @FromDate DATE = NULL,
    @ToDate DATE = NULL,
    @CompanyId TINYINT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CompId TINYINT = ISNULL(NULLIF(@CompanyId, 0), 1);
    DECLARE @F DATE = ISNULL(@FromDate, DATEADD(DAY, -30, GETDATE()));
    DECLARE @T DATE = ISNULL(@ToDate,   GETDATE());

    -- Result Set 1: Docket Stats
    SELECT
        ISNULL(SUM(CASE WHEN ISNULL(ds.IsDelivered,0)=0 AND ISNULL(ds.StatusId,1)=1  THEN 1 ELSE 0 END),0) AS BookedCount,
        ISNULL(SUM(CASE WHEN ISNULL(ds.IsDelivered,0)=0 AND ISNULL(ds.StatusId,1)>1  THEN 1 ELSE 0 END),0) AS InTransitCount,
        ISNULL(SUM(CASE WHEN ISNULL(ds.IsDelivered,0)=1                              THEN 1 ELSE 0 END),0) AS DeliveredCount
    FROM dbo.CL_Docket d
    INNER JOIN dbo.CL_Docket_Summary ds ON ds.DocketId = d.DocketId
    WHERE ISNULL(d.IsCancel,0) = 0
      AND (d.CompanyId = @CompId);

    -- Result Set 2: Recent Alerts
    SELECT TOP 50
        d.DocketNo,
        ISNULL(NULLIF(st.Status,''), ISNULL(mg.CodeDescription,'Status Updated')) AS StatusDesc,
        st.StatueDate AS AlertTime,
        ISNULL(loc.LocationName,'Unknown') AS Location,
        ISNULL(st.Remark,'') AS Remark,
        ISNULL(ds.IsDelivered,0) AS IsDelivered,
        ISNULL(st.StatusId,0) AS StatusId
    FROM dbo.CL_Docket_Status st
    INNER JOIN dbo.CL_Docket d ON d.DocketId = st.DocketId
    INNER JOIN dbo.CL_Docket_Summary ds ON ds.DocketId = d.DocketId
    LEFT JOIN dbo.CL_Master_Location loc ON loc.LocationId = st.LocationId
    LEFT JOIN dbo.CL_Master_General mg ON mg.CodeTypeId = 77 AND mg.CodeId = st.StatusId
    WHERE ISNULL(d.IsCancel,0) = 0
      AND CAST(st.StatueDate AS DATE) BETWEEN @F AND @T
      AND (d.CompanyId = @CompId)
      AND (@UserId = 0 OR EXISTS (
          SELECT 1 FROM dbo.CL_Drs_Detail dd
          INNER JOIN dbo.CL_Drs_Header dh ON dh.DrsId = dd.DrsId
          WHERE dd.DocketId = d.DocketId AND dh.FEUserId = @UserId AND ISNULL(dh.IsCancel,0) = 0
      ))
    ORDER BY st.StatueDate DESC;

    -- Result Set 3: DRS Stats
    SELECT
        ISNULL(SUM(CASE WHEN dd.IsDelivered = 1 THEN 1 ELSE 0 END), 0) AS DeliveredCount,
        ISNULL(SUM(CASE WHEN dd.IsDelivered = 0 AND dd.UndeliveredReasonId > 0 THEN 1 ELSE 0 END), 0) AS UndeliveredCount,
        ISNULL(SUM(CASE WHEN dd.IsDelivered = 0 AND dd.DeliveredPackages > 0 AND dd.DeliveredPackages < dd.ArrivedPackages THEN 1 ELSE 0 END), 0) AS PartiallyDeliveredCount,
        ISNULL(SUM(CASE WHEN dd.IsDelivered = 0 AND (dd.UndeliveredReasonId = 0 OR dd.UndeliveredReasonId IS NULL) AND (dd.DeliveredPackages = 0 OR dd.DeliveredPackages IS NULL) THEN 1 ELSE 0 END), 0) AS BookedCount
    FROM dbo.CL_Drs_Detail dd
    INNER JOIN dbo.CL_Drs_Header dh ON dh.DrsId = dd.DrsId
    WHERE ISNULL(dh.IsCancel, 0) = 0
      AND (dh.CompanyId = @CompId)
      AND (dh.FEUserId = @UserId OR @UserId = 0);

    -- Result Set 4: Menu Access (Sorted by UserId DESC to allow User-specific overrides)
    SELECT MenuKey, IsVisible, Category
    FROM dbo.DashboardMenuAccess
    WHERE (CompanyId = @CompId OR CompanyId IS NULL)
      AND (UserId = @UserId OR UserId IS NULL)
    ORDER BY UserId DESC, Id ASC;

    SET NOCOUNT OFF;
END;
