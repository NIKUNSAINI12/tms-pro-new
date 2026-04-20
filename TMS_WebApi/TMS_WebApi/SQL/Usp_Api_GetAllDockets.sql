USE [MKFoods]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ============================================================
-- Author:      TMS Dev
-- Description: Get all dockets regardless of summary status
--              Created for Tracking and Label Printing screens
-- ============================================================
CREATE OR ALTER PROCEDURE [dbo].[Usp_Api_GetAllDockets]
    @UserId       INT           = 0,
    @StatusFilter VARCHAR(20)   = 'ALL',
    @SearchText   VARCHAR(100)  = '',
    @ConsigneeFilter VARCHAR(100) = '',
    @RouteFilter  VARCHAR(100)  = '',
    @PageNumber   INT           = 1,
    @PageSize     INT           = 20
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        d.DocketId,
        d.DocketNo,
        ISNULL(ds.DocketSuffix, '') AS DocketSuffix,
        dd.DocketDateTime,

        -- Status label: dynamically look up from CL_Master_General via StatusId
        ISNULL(mg.CodeDescription, 'At Booking Location') AS DocketStatus,
        ISNULL(ds.StatusId, 0) AS StatusId,
        ISNULL(ds.StockTypeId, 0) AS StockTypeId,

        -- Locations
        fromLoc.LocationName  AS Origin,
        toLoc.LocationName    AS Destination,
        ISNULL(curLoc.LocationName, fromLoc.LocationName) AS CurrentLocation,

        -- Consignor / Consignee
        ISNULL(cons.CustomerName, dd.ConsignorName)   AS ConsignorName,
        ISNULL(conee.CustomerName, dd.ConsigneeName)  AS ConsigneeName,

        -- Delivery details
        ds.DeliveryDate       AS DeliveryDateTime,
        d.Edd                 AS EDD,

        CASE WHEN ISNULL(d.CustomerReferenceNo, '') = '' THEN 'NA'
             ELSE d.CustomerReferenceNo END AS ReferenceNo,

        -- POD image URL
        CASE WHEN pod.DocumentName IS NULL THEN ''
             ELSE ISNULL(podUrl.Value, '') + ISNULL(pod.DocumentName, '')
        END AS PodUrl,

        -- E-Signature URL
        CASE WHEN pod.ESignature IS NULL THEN ''
             ELSE ISNULL(podUrl.Value, '') + ISNULL(pod.ESignature, '')
        END AS SigUrl,

        -- Receiver who signed
        ISNULL((
            SELECT TOP 1 drsD.DeliveryPersonName
            FROM   dbo.CL_Drs_Detail drsD
            INNER JOIN dbo.CL_Drs_Header drsH ON drsH.DrsId = drsD.DrsId
            WHERE  drsD.DocketId    = d.DocketId
            AND    ISNULL(drsH.IsCancel, 0) = 0
            AND    ISNULL(ds.IsDelivered, 0) = 1
        ), '') AS ReceiverName,

        -- Pickup date
        prs.PrsDate AS PickupDate,

        -- Weight / packages (from invoice summary)
        ISNULL(inv.TotalPackages, 0)        AS TotalPackages,
        ISNULL(inv.TotalActualWeight, 0)    AS TotalActualWeight,
        ISNULL(inv.TotalChargedWeight, 0)   AS TotalChargedWeight,

        -- Is delivered flag
        ISNULL(ds.IsDelivered, 0) AS IsDelivered,

        -- Address Details
        ISNULL(dd.ConsigneeAddress1, '') AS ConsigneeAddress1,
        ISNULL(dd.ConsigneePincode, '') AS ConsigneePincode,
        ISNULL(toCity.CityName, '')     AS ConsigneeCity

    FROM dbo.CL_Docket d
    INNER JOIN dbo.CL_Docket_Detail   dd  ON dd.DocketId  = d.DocketId
    LEFT  JOIN dbo.CL_Docket_Summary  ds  ON ds.DocketId  = d.DocketId
    LEFT  JOIN dbo.CL_Master_Location fromLoc ON fromLoc.LocationId = d.FromLocationId
    LEFT  JOIN dbo.CL_Master_Location toLoc   ON toLoc.LocationId   = d.ToLocationId
    LEFT  JOIN dbo.CL_Master_Location curLoc  ON curLoc.LocationId  = ds.CurrentLocationId
    LEFT  JOIN dbo.CL_Master_City     toCity  ON toCity.CityId      = d.ToCityId
    LEFT  JOIN dbo.CL_Master_Customer cons    ON cons.CustomerId   = dd.ConsignorId
    LEFT  JOIN dbo.CL_Master_Customer conee   ON conee.CustomerId  = dd.ConsigneeId
    -- Dynamic status lookup from CL_Master_General (CodeTypeId=77)
    LEFT  JOIN dbo.CL_Master_General mg ON mg.CodeTypeId = 77 AND mg.CodeId = ds.StatusId

    -- POD document
    OUTER APPLY (
        SELECT TOP 1 DocumentName
        FROM   dbo.CL_Pod
        WHERE  DocumentTypeId = 1
        AND    DocumentId     = d.DocketId
    ) pod

    -- POD base URL from app settings
    OUTER APPLY (
        SELECT TOP 1 Value FROM dbo.CL_Master_Application_Setting WHERE Id = 8
    ) podUrl

    -- Pickup date from PRS
    OUTER APPLY (
        SELECT TOP 1 ph.PrsDate
        FROM   dbo.CL_Prs_Header ph
        INNER JOIN dbo.CL_Prs_Detail pd ON pd.PrsId = ph.PrsId
        WHERE  pd.DocketId = d.DocketId
    ) prs

    -- Invoice totals aggregated
    OUTER APPLY (
        SELECT
            SUM(i.Packages)       AS TotalPackages,
            SUM(i.ActualWeight)   AS TotalActualWeight,
            SUM(i.ChargedWeight)  AS TotalChargedWeight
        FROM dbo.CL_Docket_Invoice i
        WHERE i.DocketId = d.DocketId
    ) inv

    WHERE
        -- Status filter
        (
            @StatusFilter = 'ALL'
            OR (@StatusFilter = 'PENDING'   AND ISNULL(ds.IsDelivered, 0) = 0)
            OR (@StatusFilter = 'COMPLETED' AND ISNULL(ds.IsDelivered, 0) = 1)
        )
        -- Search filter
        AND (
            @SearchText = ''
            OR d.DocketNo LIKE '%' + @SearchText + '%'
            OR fromLoc.LocationName LIKE '%' + @SearchText + '%'
            OR toLoc.LocationName LIKE '%' + @SearchText + '%'
            OR cons.CustomerName LIKE '%' + @SearchText + '%'
            OR conee.CustomerName LIKE '%' + @SearchText + '%'
            OR dd.ConsignorName LIKE '%' + @SearchText + '%'
            OR dd.ConsigneeName LIKE '%' + @SearchText + '%'
        )
        -- Explicit Filters
        AND (
            @ConsigneeFilter = ''
            OR conee.CustomerName LIKE '%' + @ConsigneeFilter + '%'
            OR dd.ConsigneeName LIKE '%' + @ConsigneeFilter + '%'
        )
        AND (
            @RouteFilter = ''
            OR fromLoc.LocationName LIKE '%' + @RouteFilter + '%'
            OR toLoc.LocationName LIKE '%' + @RouteFilter + '%'
        )

    ORDER BY
        -- Pending (not delivered) first, then by docket date descending
        ISNULL(ds.IsDelivered, 0) ASC,
        dd.DocketDateTime DESC
        
    OFFSET (@PageNumber - 1) * @PageSize ROWS
    FETCH NEXT @PageSize ROWS ONLY;

    SET NOCOUNT OFF;
END;
GO
