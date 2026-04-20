USE [MKFoods]
GO

CREATE OR ALTER PROCEDURE [dbo].[Usp_Api_GetDocketStatus] 
    @DocketNo VARCHAR(30) 
AS 
BEGIN 
    SET NOCOUNT ON; 

    -- 1. Summary
    SELECT 
        d.DocketId, 
        d.DocketNo, 
        dd.DocketDateTime, 
        ISNULL(mg.CodeDescription, ISNULL(NULLIF(ds.DocketStatus, ''), 'At Booking Location')) AS DocketStatus, 
        ds.StatusId, 
        ds.StockTypeId, 
        ISNULL(ds.IsDelivered, 0) AS IsDelivered, 
        (ISNULL(fromCity.CityName + ' - ', '') + fromLoc.LocationName) AS Origin, 
        (ISNULL(toCity.CityName + ' - ', '') + toLoc.LocationName) AS Destination, 
        curLoc.LocationName AS CurrentLocation, 
        cons.CustomerName AS ConsignorName, 
        conee.CustomerName AS ConsigneeName, 
        ds.DeliveryDate AS DeliveryDateTime, 
        d.Edd AS EDD, 
        ISNULL((SELECT TOP 1 drsD.DeliveryPersonName FROM dbo.CL_Drs_Detail drsD INNER JOIN dbo.CL_Drs_Header drsH ON drsH.DrsId = drsD.DrsId WHERE drsD.DocketId = d.DocketId AND ISNULL(drsH.IsCancel, 0) = 0 AND ISNULL(ds.IsDelivered, 0) = 1), '') AS ReceiverName,
        ISNULL(CAST(dd.ConsigneeLatitude AS VARCHAR(50)), '') AS Latitude,
        ISNULL(CAST(dd.ConsigneeLongitude AS VARCHAR(50)), '') AS Longitude,
        ISNULL(dd.ConsigneeAddress1, '') AS ConsigneeAddress,
        ISNULL(dd.ConsigneePincode, '') AS ConsigneePincode,
        ISNULL(toCity.CityName, '') AS ConsigneeCity
    FROM dbo.CL_Docket d 
    INNER JOIN dbo.CL_Docket_Detail dd ON dd.DocketId = d.DocketId 
    INNER JOIN dbo.CL_Docket_Summary ds ON ds.DocketId = d.DocketId 
    INNER JOIN dbo.CL_Master_Location fromLoc ON fromLoc.LocationId = d.FromLocationId 
    INNER JOIN dbo.CL_Master_Location toLoc ON toLoc.LocationId = d.ToLocationId 
    LEFT JOIN dbo.CL_Master_City fromCity ON fromCity.CityId = d.FromCityId 
    LEFT JOIN dbo.CL_Master_City toCity ON toCity.CityId = d.ToCityId 
    INNER JOIN dbo.CL_Master_Location curLoc ON curLoc.LocationId = ds.CurrentLocationId 
    LEFT JOIN dbo.CL_Master_Customer cons ON cons.CustomerId = dd.ConsignorId 
    LEFT JOIN dbo.CL_Master_Customer conee ON conee.CustomerId = dd.ConsigneeId 
    LEFT JOIN dbo.CL_Master_General mg ON mg.CodeTypeId = 77 AND mg.CodeId = ds.StatusId 
    WHERE d.DocketNo = @DocketNo; 

    -- 2. Weight/Pkgs
    SELECT 
        ISNULL(d.Packages, 0) AS TotalPackages, 
        ISNULL(d.ActualWeight, 0) AS TotalActualWeight, 
        ISNULL(d.ChargedWeight, 0) AS TotalChargedWeight 
    FROM dbo.CL_Docket d 
    WHERE d.DocketNo = @DocketNo; 

    -- 3. History
    SELECT 
        ISNULL(mg2.CodeDescription, ISNULL(NULLIF(st.Status, ''), 'Unknown')) AS Status, 
        st.StatueDate AS StatusDate, 
        loc.LocationName AS Location, 
        ISNULL(st.Remark, '') AS Remark 
    FROM dbo.CL_Docket_Status st 
    INNER JOIN dbo.CL_Docket d ON d.DocketId = st.DocketId 
    LEFT JOIN dbo.CL_Master_Location loc ON loc.LocationId = st.LocationId 
    LEFT JOIN dbo.CL_Master_General mg2 ON mg2.CodeTypeId = 77 AND mg2.CodeId = st.StatusId 
    WHERE d.DocketNo = @DocketNo 
    ORDER BY st.StatueDate DESC; 

    -- 4. Pods
    SELECT 
        pod.PodId, 
        pod.DocumentName AS PodUrl, 
        pod.DocumentName, 
        pod.EntryDate AS UploadedOn 
    FROM dbo.CL_Pod pod 
    INNER JOIN dbo.CL_Docket d ON d.DocketId = pod.DocumentId 
    WHERE pod.DocumentTypeId = 1 AND d.DocketNo = @DocketNo 
    ORDER BY pod.EntryDate DESC; 

    -- 5. Parts
    SELECT 
        dp.Id, 
        h.DrsNo, 
        dp.PartName, 
        dp.TotalQty, 
        dp.DeliveredQty, 
        dp.EntryDate AS DeliveredOn 
    FROM dbo.CL_Drs_Detail_Part dp 
    INNER JOIN dbo.CL_Docket d ON d.DocketId = dp.DocketId 
    INNER JOIN dbo.CL_Drs_Header h ON h.DrsId = dp.DrsId 
    WHERE d.DocketNo = @DocketNo 
    ORDER BY dp.EntryDate DESC; 

    SET NOCOUNT OFF; 
END;
GO
