

CREATE PROCEDURE [dbo].[Usp_Docket_GetRTODocketList]
    @FromDate DATE = NULL,
    @ToDate DATE = NULL,
    @OriginLocationId SMALLINT = NULL -- Optional: to filter by the original docket's origin location
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        D.DocketId, -- Crucial for passing to the "Create RTO Docket" action
        D.DocketNo,
        D.DocketDate AS DocketDate,
        DD.DeliveryDate AS ClosedDate,
        OriginLoc.LocationName AS OriginLocationName,
        C.CustomerName,
        C.CustomerCode
    FROM
        dbo.CL_Drs_Detail AS DD
    LEFT JOIN
        dbo.CL_Docket AS D ON DD.DocketId = D.DocketId 
    INNER JOIN
        dbo.CL_Master_Location AS OriginLoc ON D.FromLocationId = OriginLoc.LocationId 
    LEFT JOIN 
        dbo.CL_Docket_Charge AS DC ON D.DocketId = DC.DocketId
    LEFT JOIN 
        dbo.CL_Master_Customer AS C ON DC.ContractCustomerId = C.CustomerId
	left join cl_docket FD on D.DocketNo = FD.ForwordDocketNo
    WHERE
        ISNULL(DD.IsRTO, 0) = 1
        AND ISNULL(DD.IsClosed, 0) = 1
	 AND FD.ForwordDocketNo IS NULL
        AND (@FromDate IS NULL OR D.DocketDate >= @FromDate) -- Filter by docket date
        AND (@ToDate IS NULL OR D.DocketDate <= @ToDate)     -- Filter by docket date
        AND (@OriginLocationId IS NULL OR D.FromLocationId = @OriginLocationId) -- Filter by original docket's origin location
    ORDER BY
        D.DocketDate DESC, D.DocketNo DESC;

END;

