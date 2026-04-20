USE [MKFoods]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
  Usp_Api_GetDashboardStats
  Returns live dashboard statistics and recent alerts for the mobile app.
  Result Set 1: Counts (Pending, In Transit, Delivered)
  Result Set 2: Recent Alerts (Top 5 latest docket statuses)
*/
CREATE OR ALTER PROCEDURE [dbo].[Usp_Api_GetDashboardStats]
    @UserId INT = 0
AS
BEGIN
    SET NOCOUNT ON;

    -- Result Set 1: Counts
    -- Booked  = StatusId = 1 (At Booking Location)
    -- In Transit = Not Delivered and StatusId > 1
    -- Delivered = IsDelivered = 1
    SELECT 
        ISNULL(SUM(CASE WHEN ISNULL(ds.IsDelivered, 0) = 0 AND ISNULL(ds.StatusId, 1) = 1 THEN 1 ELSE 0 END), 0) AS BookedCount,
        ISNULL(SUM(CASE WHEN ISNULL(ds.IsDelivered, 0) = 0 AND ISNULL(ds.StatusId, 1) > 1 THEN 1 ELSE 0 END), 0) AS InTransitCount,
        ISNULL(SUM(CASE WHEN ISNULL(ds.IsDelivered, 0) = 1 THEN 1 ELSE 0 END), 0) AS DeliveredCount
    FROM dbo.CL_Docket d
    INNER JOIN dbo.CL_Docket_Summary ds ON ds.DocketId = d.DocketId
    WHERE ISNULL(d.IsCancel, 0) = 0;

    -- Result Set 2: Recent Alerts (Last 5 statuses)
    SELECT TOP 5
        d.DocketNo,
        ISNULL(NULLIF(st.Status, ''), ISNULL(mg.CodeDescription, 'Status Updated')) AS StatusDesc,
        st.StatueDate AS AlertTime,
        ISNULL(loc.LocationName, 'Unknown') AS Location,
        ISNULL(st.Remark, '') AS Remark,
        ISNULL(ds.IsDelivered, 0) AS IsDelivered,
        ISNULL(st.StatusId, 0) AS StatusId
    FROM dbo.CL_Docket_Status st
    INNER JOIN dbo.CL_Docket d ON d.DocketId = st.DocketId
    INNER JOIN dbo.CL_Docket_Summary ds ON ds.DocketId = d.DocketId
    LEFT JOIN dbo.CL_Master_Location loc ON loc.LocationId = st.LocationId
    LEFT JOIN dbo.CL_Master_General mg ON mg.CodeTypeId = 77 AND mg.CodeId = st.StatusId
    WHERE ISNULL(d.IsCancel, 0) = 0
    ORDER BY st.StatueDate DESC;

    SET NOCOUNT OFF;
END;
GO
