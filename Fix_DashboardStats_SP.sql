ALTER PROCEDURE [dbo].[Usp_Api_GetDashboardStats]
    @UserId   INT  = 0,
    @FromDate DATE = NULL,
    @ToDate   DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @F DATE = ISNULL(@FromDate, CAST(GETDATE() AS DATE));
    DECLARE @T DATE = ISNULL(@ToDate,   CAST(GETDATE() AS DATE));

    -- Result Set 1: Stats (unchanged)
    SELECT
        ISNULL(SUM(CASE WHEN ISNULL(ds.IsDelivered,0)=0 AND ISNULL(d.IsCancel,0)=0 AND ISNULL(ds.StatusId,1)=1  THEN 1 ELSE 0 END),0) AS BookedCount,
        ISNULL(SUM(CASE WHEN ISNULL(ds.IsDelivered,0)=0 AND ISNULL(d.IsCancel,0)=0 AND ISNULL(ds.StatusId,1)>1  THEN 1 ELSE 0 END),0) AS InTransitCount,
        ISNULL(SUM(CASE WHEN ISNULL(ds.IsDelivered,0)=1                                                          THEN 1 ELSE 0 END),0) AS DeliveredCount
    FROM dbo.CL_Docket d
    INNER JOIN dbo.CL_Docket_Summary ds ON ds.DocketId = d.DocketId
    WHERE ISNULL(d.IsCancel,0) = 0;

    -- Result Set 2: Alerts filtered by date (today by default), up to 50
    -- Includes DRS delivery updates (inserted into CL_Docket_Status by CloseDrsAsync)
    SELECT TOP 50
        d.DocketNo,
        ISNULL(NULLIF(st.Status,''), ISNULL(mg.CodeDescription,'Status Updated')) AS StatusDesc,
        st.StatueDate  AS AlertTime,
        ISNULL(loc.LocationName,'Unknown') AS Location,
        ISNULL(st.Remark,'')     AS Remark,
        ISNULL(ds.IsDelivered,0) AS IsDelivered,
        ISNULL(st.StatusId,0)    AS StatusId
    FROM dbo.CL_Docket_Status st
    INNER JOIN dbo.CL_Docket         d   ON d.DocketId   = st.DocketId
    INNER JOIN dbo.CL_Docket_Summary ds  ON ds.DocketId  = d.DocketId
    LEFT  JOIN dbo.CL_Master_Location loc ON loc.LocationId = st.LocationId
    LEFT  JOIN dbo.CL_Master_General  mg  ON mg.CodeTypeId = 77 AND mg.CodeId = st.StatusId
    WHERE ISNULL(d.IsCancel,0) = 0
      AND CAST(st.StatueDate AS DATE) BETWEEN @F AND @T
    ORDER BY st.StatueDate DESC;

    SET NOCOUNT OFF;
END;
