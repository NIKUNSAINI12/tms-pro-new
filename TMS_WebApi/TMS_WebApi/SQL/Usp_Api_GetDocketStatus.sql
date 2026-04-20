USE [MKFoods]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
  Usp_Api_GetDocketStatus
  Returns full tracking details for a single docket.
  Result Set 1: Docket Summary (no PodUrl — pods returned separately)
  Result Set 2: Invoice totals
  Result Set 3: Status history (newest first)
  Result Set 4: ALL POD images (for gallery, supports partial delivery multi-pod)
*/
CREATE OR ALTER PROCEDURE [dbo].[Usp_Api_GetDocketStatus]
    @DocketNo VARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;

    -- Result Set 1: Docket Summary
    SELECT
        d.DocketId,
        d.DocketNo,
        dd.DocketDateTime,

        ISNULL(
            NULLIF(ds.DocketStatus, ''),
            ISNULL(mg.CodeDescription, 'At Booking Location')
        ) AS DocketStatus,
        ds.StatusId,
        ds.StockTypeId,
        ISNULL(ds.IsDelivered, 0) AS IsDelivered,

        fromLoc.LocationName    AS Origin,
        toLoc.LocationName      AS Destination,
        curLoc.LocationName     AS CurrentLocation,

        cons.CustomerName       AS ConsignorName,
        conee.CustomerName      AS ConsigneeName,

        ds.DeliveryDate         AS DeliveryDateTime,
        d.Edd                   AS EDD,

        ISNULL((
            SELECT TOP 1 drsD.DeliveryPersonName
            FROM   dbo.CL_Drs_Detail drsD
            INNER JOIN dbo.CL_Drs_Header drsH ON drsH.DrsId = drsD.DrsId
            WHERE  drsD.DocketId = d.DocketId
            AND    ISNULL(drsH.IsCancel, 0)  = 0
            AND    ISNULL(ds.IsDelivered, 0) = 1
        ), '') AS ReceiverName

    FROM dbo.CL_Docket d
    INNER JOIN dbo.CL_Docket_Detail   dd      ON dd.DocketId      = d.DocketId
    LEFT  JOIN dbo.CL_Docket_Summary  ds      ON ds.DocketId      = d.DocketId
    LEFT  JOIN dbo.CL_Master_Location fromLoc ON fromLoc.LocationId = d.FromLocationId
    LEFT  JOIN dbo.CL_Master_Location toLoc   ON toLoc.LocationId   = d.ToLocationId
    LEFT  JOIN dbo.CL_Master_Location curLoc  ON curLoc.LocationId  = ds.CurrentLocationId
    LEFT  JOIN dbo.CL_Master_Customer cons    ON cons.CustomerId    = dd.ConsignorId
    LEFT  JOIN dbo.CL_Master_Customer conee   ON conee.CustomerId   = dd.ConsigneeId
    LEFT  JOIN dbo.CL_Master_General  mg      ON mg.CodeTypeId = 77 AND mg.CodeId = ds.StatusId
    WHERE d.DocketNo = @DocketNo;

    -- Result Set 2: Packages and weight directly from CL_Docket (always populated)
    SELECT
        ISNULL(d.Packages, 0)       AS TotalPackages,
        ISNULL(d.ActualWeight, 0)   AS TotalActualWeight,
        ISNULL(d.ChargedWeight, 0)  AS TotalChargedWeight
    FROM dbo.CL_Docket d
    WHERE d.DocketNo = @DocketNo;

    -- Result Set 3: Status history (newest first, unaggregated)
    SELECT
        CONVERT(VARCHAR, st.StatueDate, 121) AS HistoryId,
        ISNULL(NULLIF(st.Status, ''), ISNULL(mg.CodeDescription, 'Unknown')) AS Status,
        st.StatueDate AS StatusDate,
        loc.LocationName AS Location,
        st.Remark,
        ISNULL(st.IsActive, 1) AS IsActive
    FROM dbo.CL_Docket_Status st
    INNER JOIN dbo.CL_Docket d ON d.DocketId = st.DocketId
    LEFT  JOIN dbo.CL_Master_Location loc ON loc.LocationId = st.LocationId
    LEFT  JOIN dbo.CL_Master_General mg ON mg.CodeTypeId = 77 AND mg.CodeId = st.StatusId
    WHERE d.DocketNo = @DocketNo
      AND ISNULL(st.IsActive, 1) = 1
    ORDER BY st.StatueDate DESC;

    -- Result Set 4: ALL POD images (supports multiple for partial delivery)
    -- Note: PodUrl is just the filename; frontend constructs the full URL using the local API base
    SELECT
        pod.PodId,
        pod.DocumentName                   AS PodUrl,
        pod.DocumentName,
        pod.ESignature,
        pod.EntryDate                      AS UploadedOn
    FROM dbo.CL_Pod pod
    INNER JOIN dbo.CL_Docket d ON d.DocketId = pod.DocumentId
    WHERE pod.DocumentTypeId = 1
      AND d.DocketNo = @DocketNo
    ORDER BY pod.EntryDate DESC;

    SET NOCOUNT OFF;
END;
GO
