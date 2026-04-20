
create PROCEDURE [dbo].[Usp_Api_GetUpdateDocketList]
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
        ds.DocketSuffix,
        dd.DocketDateTime,

        -- Status (shortened to 3 words max)
        CASE 
            WHEN (LEN(ISNULL(mg.CodeDescription, 'At Booking Location')) - LEN(REPLACE(ISNULL(mg.CodeDescription, 'At Booking Location'), ' ', ''))) >= 3
            THEN LEFT(ISNULL(mg.CodeDescription, 'At Booking Location'), CHARINDEX(' ', ISNULL(mg.CodeDescription, 'At Booking Location') + ' ', CHARINDEX(' ', ISNULL(mg.CodeDescription, 'At Booking Location') + ' ', CHARINDEX(' ', ISNULL(mg.CodeDescription, 'At Booking Location') + ' ') + 1) + 1) - 1) + '...'
            ELSE ISNULL(mg.CodeDescription, 'At Booking Location')
        END AS DocketStatus,

        ds.StatusId,
        ds.StockTypeId,

        -- Locations
        fromLoc.LocationName  AS Origin,
        toLoc.LocationName    AS Destination,
        curLoc.LocationName   AS CurrentLocation,

        -- Full Names
        ISNULL(cons.CustomerName, dd.ConsignorName)   AS ConsignorName,
        ISNULL(conee.CustomerName, dd.ConsigneeName)  AS ConsigneeName,

        -- Delivery details
        ds.DeliveryDate       AS DeliveryDateTime,
        d.Edd                 AS EDD,

        CASE WHEN ISNULL(d.CustomerReferenceNo, '') = '' THEN 'NA'
             ELSE d.CustomerReferenceNo END AS ReferenceNo,

        -- POD URL
        CASE WHEN pod.DocumentName IS NULL THEN ''
             ELSE ISNULL(podUrl.Value, '') + ISNULL(pod.DocumentName, '')
        END AS PodUrl,

        -- Receiver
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

        -- Packages from Docket Header (fixes "0" bug)
        ISNULL(d.Packages, 0)        AS TotalPackages,
        ISNULL(d.ActualWeight, 0)    AS TotalActualWeight,
        ISNULL(d.ChargedWeight, 0)   AS TotalChargedWeight,

        ISNULL(ds.IsDelivered, 0) AS IsDelivered,

        -- Address
        ISNULL(dd.ConsigneeAddress1, '') AS ConsigneeAddress1,
        ISNULL(dd.ConsigneePincode, '') AS ConsigneePincode,
        ISNULL(toCity.CityName, '')     AS ConsigneeCity

    FROM dbo.CL_Docket d
    INNER JOIN dbo.CL_Docket_Detail dd ON dd.DocketId = d.DocketId

    -- FIXED: Pick only the latest summary using DocketSuffix
    OUTER APPLY (
        SELECT TOP 1 *
        FROM dbo.CL_Docket_Summary
        WHERE DocketId = d.DocketId
        ORDER BY DocketSuffix DESC
    ) ds

    INNER JOIN dbo.CL_Master_Location fromLoc ON fromLoc.LocationId = d.FromLocationId
    INNER JOIN dbo.CL_Master_Location toLoc   ON toLoc.LocationId   = d.ToLocationId
    INNER JOIN dbo.CL_Master_Location curLoc  ON curLoc.LocationId  = ds.CurrentLocationId
    LEFT  JOIN dbo.CL_Master_City     toCity  ON toCity.CityId      = d.ToCityId
    LEFT  JOIN dbo.CL_Master_Customer cons    ON cons.CustomerId    = dd.ConsignorId
    LEFT  JOIN dbo.CL_Master_Customer conee   ON conee.CustomerId   = dd.ConsigneeId
    LEFT  JOIN dbo.CL_Master_General mg ON mg.CodeTypeId = 77 AND mg.CodeId = ds.StatusId

    OUTER APPLY (
        SELECT TOP 1 DocumentName FROM dbo.CL_Pod WHERE DocumentTypeId = 1 AND DocumentId = d.DocketId
    ) pod

    OUTER APPLY (
        SELECT Value FROM dbo.CL_Master_Application_Setting WHERE Id = 8
    ) podUrl

    OUTER APPLY (
        SELECT TOP 1 ph.PrsDate
        FROM   dbo.CL_Prs_Header ph
        INNER JOIN dbo.CL_Prs_Detail pd ON pd.PrsId = ph.PrsId
        WHERE  pd.DocketId = d.DocketId
    ) prs

    WHERE
        (
            @StatusFilter = 'ALL'
            OR (@StatusFilter = 'PENDING'   AND ISNULL(ds.IsDelivered, 0) = 0)
            OR (@StatusFilter = 'COMPLETED' AND ISNULL(ds.IsDelivered, 0) = 1)
        )
        AND (
            @SearchText = ''
            OR d.DocketNo LIKE '%' + @SearchText + '%'
            OR conee.CustomerName LIKE '%' + @SearchText + '%'
            OR dd.ConsigneeName LIKE '%' + @SearchText + '%'
        )

    ORDER BY
        ISNULL(ds.IsDelivered, 0) ASC,
        dd.DocketDateTime DESC

    OFFSET (@PageNumber - 1) * @PageSize ROWS
    FETCH NEXT @PageSize ROWS ONLY;

    SET NOCOUNT OFF;
END;

