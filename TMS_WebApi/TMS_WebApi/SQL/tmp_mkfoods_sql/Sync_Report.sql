/*******************************************************************************
   API STORED PROCEDURE DIFFERENCE REPORT: TMS_2026 vs MKFoods
   Comparing 18 USPs used by the TMS React App API
*******************************************************************************/
USE [MKFoods]
GO

-- Procedure: Usp_Api_GetDeliveryDockets
-- NOTE: Missing in MKFoods
CREATE   PROCEDURE [dbo].[Usp_Api_GetDeliveryDockets]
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
        ISNULL(mg.CodeDescription, 'At Booking Location') AS DocketStatus,
        ds.StatusId,
        ds.StockTypeId,
        fromLoc.LocationName  AS Origin,
        toLoc.LocationName    AS Destination,
        curLoc.LocationName   AS CurrentLocation,
        cons.CustomerName     AS ConsignorName,
        conee.CustomerName    AS ConsigneeName,
        ds.DeliveryDate       AS DeliveryDateTime,
        d.Edd                 AS EDD,
        CASE WHEN ISNULL(d.CustomerReferenceNo, '') = '' THEN 'NA'
             ELSE d.CustomerReferenceNo END AS ReferenceNo,
        CASE WHEN pod.DocumentName IS NULL THEN ''
             ELSE ISNULL(podUrl.Value, '') + ISNULL(pod.DocumentName, '')
        END AS PodUrl,
        ISNULL((
            SELECT TOP 1 drsD.DeliveryPersonName
            FROM   dbo.CL_Drs_Detail drsD
            INNER JOIN dbo.CL_Drs_Header drsH ON drsH.DrsId = drsD.DrsId
            WHERE  drsD.DocketId    = d.DocketId
            AND    ISNULL(drsH.IsCancel, 0) = 0
            AND    ISNULL(ds.IsDelivered, 0) = 1
        ), '') AS ReceiverName,
        prs.PrsDate AS PickupDate,
        ISNULL(inv.TotalPackages, 0)        AS TotalPackages,
        ISNULL(inv.TotalActualWeight, 0)    AS TotalActualWeight,
        ISNULL(inv.TotalChargedWeight, 0)   AS TotalChargedWeight,
        ISNULL(ds.IsDelivered, 0) AS IsDelivered
    FROM dbo.CL_Docket d
    INNER JOIN dbo.CL_Docket_Detail   dd  ON dd.DocketId  = d.DocketId
    INNER JOIN dbo.CL_Docket_Summary  ds  ON ds.DocketId  = d.DocketId
    INNER JOIN dbo.CL_Master_Location fromLoc ON fromLoc.LocationId = d.FromLocationId
    INNER JOIN dbo.CL_Master_Location toLoc   ON toLoc.LocationId   = d.ToLocationId
    INNER JOIN dbo.CL_Master_Location curLoc  ON curLoc.LocationId  = ds.CurrentLocationId
    LEFT  JOIN dbo.CL_Master_Customer cons    ON cons.CustomerId   = dd.ConsignorId
    LEFT  JOIN dbo.CL_Master_Customer conee   ON conee.CustomerId  = dd.ConsigneeId
    LEFT  JOIN dbo.CL_Master_General mg ON mg.CodeTypeId = 77 AND mg.CodeId = ds.StatusId
    OUTER APPLY (
        SELECT TOP 1 DocumentName FROM dbo.CL_Pod
        WHERE DocumentTypeId = 1 AND DocumentId = d.DocketId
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
    OUTER APPLY (
        SELECT
            SUM(i.Packages)       AS TotalPackages,
            SUM(i.ActualWeight)   AS TotalActualWeight,
            SUM(i.ChargedWeight)  AS TotalChargedWeight
        FROM dbo.CL_Docket_Invoice i
        WHERE i.DocketId = d.DocketId
    ) inv
    WHERE
        -- HIDE dockets currently inside a DRS from standalone deliveries list
        ISNULL(ds.UnderDrs, 0) = 0 
        AND (
            @StatusFilter = 'ALL'
            OR (@StatusFilter = 'PENDING'   AND ISNULL(ds.IsDelivered, 0) = 0)
            OR (@StatusFilter = 'COMPLETED' AND ISNULL(ds.IsDelivered, 0) = 1)
        )
        AND (
            @SearchText = ''
            OR d.DocketNo LIKE '%' + @SearchText + '%'
            OR fromLoc.LocationName LIKE '%' + @SearchText + '%'
            OR toLoc.LocationName LIKE '%' + @SearchText + '%'
            OR cons.CustomerName LIKE '%' + @SearchText + '%'
            OR conee.CustomerName LIKE '%' + @SearchText + '%'
        )
        AND (@ConsigneeFilter = '' OR conee.CustomerName LIKE '%' + @ConsigneeFilter + '%')
        AND (@RouteFilter = '' OR fromLoc.LocationName LIKE '%' + @RouteFilter + '%' OR toLoc.LocationName LIKE '%' + @RouteFilter + '%')
    ORDER BY
        d.DocketId DESC
    OFFSET (@PageNumber - 1) * @PageSize ROWS
    FETCH NEXT @PageSize ROWS ONLY;
    SET NOCOUNT OFF;
END;

GO

-- Procedure: Usp_Api_GetDocketStatus
-- NOTE: Missing in MKFoods
CREATE PROCEDURE [dbo].[Usp_Api_GetDocketStatus] @DocketNo VARCHAR(30) AS BEGIN SET NOCOUNT ON; SELECT d.DocketId, d.DocketNo, dd.DocketDateTime, ISNULL(mg.CodeDescription, ISNULL(NULLIF(ds.DocketStatus, ''), 'At Booking Location')) AS DocketStatus, ds.StatusId, ds.StockTypeId, ISNULL(ds.IsDelivered, 0) AS IsDelivered, (ISNULL(fromCity.CityName + ' - ', '') + fromLoc.LocationName) AS Origin, (ISNULL(toCity.CityName + ' - ', '') + toLoc.LocationName) AS Destination, curLoc.LocationName AS CurrentLocation, cons.CustomerName AS ConsignorName, conee.CustomerName AS ConsigneeName, ds.DeliveryDate AS DeliveryDateTime, d.Edd AS EDD, ISNULL((SELECT TOP 1 drsD.DeliveryPersonName FROM dbo.CL_Drs_Detail drsD INNER JOIN dbo.CL_Drs_Header drsH ON drsH.DrsId = drsD.DrsId WHERE drsD.DocketId = d.DocketId AND ISNULL(drsH.IsCancel, 0) = 0 AND ISNULL(ds.IsDelivered, 0) = 1), '') AS ReceiverName FROM dbo.CL_Docket d INNER JOIN dbo.CL_Docket_Detail dd ON dd.DocketId = d.DocketId INNER JOIN dbo.CL_Docket_Summary ds ON ds.DocketId = d.DocketId INNER JOIN dbo.CL_Master_Location fromLoc ON fromLoc.LocationId = d.FromLocationId INNER JOIN dbo.CL_Master_Location toLoc ON toLoc.LocationId = d.ToLocationId LEFT JOIN dbo.CL_Master_City fromCity ON fromCity.CityId = d.FromCityId LEFT JOIN dbo.CL_Master_City toCity ON toCity.CityId = d.ToCityId INNER JOIN dbo.CL_Master_Location curLoc ON curLoc.LocationId = ds.CurrentLocationId LEFT JOIN dbo.CL_Master_Customer cons ON cons.CustomerId = dd.ConsignorId LEFT JOIN dbo.CL_Master_Customer conee ON conee.CustomerId = dd.ConsigneeId LEFT JOIN dbo.CL_Master_General mg ON mg.CodeTypeId = 77 AND mg.CodeId = ds.StatusId WHERE d.DocketNo = @DocketNo; SELECT ISNULL(d.Packages, 0) AS TotalPackages, ISNULL(d.ActualWeight, 0) AS TotalActualWeight, ISNULL(d.ChargedWeight, 0) AS TotalChargedWeight FROM dbo.CL_Docket d WHERE d.DocketNo = @DocketNo; SELECT ISNULL(mg2.CodeDescription, ISNULL(NULLIF(st.Status, ''), 'Unknown')) AS Status, st.StatueDate AS StatusDate, loc.LocationName AS Location, ISNULL(st.Remark, '') AS Remark FROM dbo.CL_Docket_Status st INNER JOIN dbo.CL_Docket d ON d.DocketId = st.DocketId LEFT JOIN dbo.CL_Master_Location loc ON loc.LocationId = st.LocationId LEFT JOIN dbo.CL_Master_General mg2 ON mg2.CodeTypeId = 77 AND mg2.CodeId = st.StatusId WHERE d.DocketNo = @DocketNo ORDER BY st.StatueDate DESC; SELECT pod.PodId, pod.DocumentName AS PodUrl, pod.DocumentName, pod.EntryDate AS UploadedOn FROM dbo.CL_Pod pod INNER JOIN dbo.CL_Docket d ON d.DocketId = pod.DocumentId WHERE pod.DocumentTypeId = 1 AND d.DocketNo = @DocketNo ORDER BY pod.EntryDate DESC; SELECT dp.Id, h.DrsNo, dp.PartName, dp.TotalQty, dp.DeliveredQty, dp.EntryDate AS DeliveredOn FROM dbo.CL_Drs_Detail_Part dp INNER JOIN dbo.CL_Docket d ON d.DocketId = dp.DocketId INNER JOIN dbo.CL_Drs_Header h ON h.DrsId = dp.DrsId WHERE d.DocketNo = @DocketNo ORDER BY dp.EntryDate DESC; SET NOCOUNT OFF; END;

GO

-- Procedure: Usp_Api_GetDocketDetailsByNo
-- NOTE: Missing in MKFoods
-- =============================================
-- Author:      TMS App
-- Create date: 2026-02-25
-- Description: Gets Docket Details for POD Scan Screen
-- =============================================
CREATE   PROCEDURE [dbo].[Usp_Api_GetDocketDetailsByNo] 
    @DocketNo varchar(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        hdr.DocketNo,
        hdr.DocketDate as DocketDateTime,
        dtl.ConsignorName,
        dtl.ConsigneeName,
        locFrom.LocationName as Origin,
        locTo.LocationName as Destination,
        smry.Packages as TotalPackages,
        smry.ActualWeight as TotalActualWeight,
        smry.ChargedWeight as TotalChargedWeight,
        stat.CodeDescription as DocketStatus,
        smry.StatusId,
        hdr.FromLocationId,
        hdr.FromCityId,
        hdr.ToLocationId,
        hdr.ToCityId,
        dtl.ConsigneePincode AS ToPincodeId,
        hdr.PaybasId,
        hdr.TransportModeId,
        dtl.ConsignorId,
        dtl.ConsigneeId,
        dtl.ConsignorAddress1,
        dtl.ConsignorPincode,
        dtl.ConsignorCityId,
        conCity.CityName AS ConsignorCityName,
        dtl.ConsigneeAddress1,
        dtl.ConsigneePincode,
        dtl.ConsigneeCityId,
        coneeCity.CityName AS ConsigneeCityName
    FROM 
        dbo.CL_Docket hdr
    INNER JOIN 
        dbo.CL_Docket_Detail dtl ON hdr.DocketId = dtl.DocketId
    LEFT JOIN
        dbo.CL_Master_Location locFrom ON hdr.FromLocationId = locFrom.LocationId
    LEFT JOIN
        dbo.CL_Master_Location locTo ON hdr.ToLocationId = locTo.LocationId
    LEFT JOIN
        dbo.CL_Docket_Summary smry ON hdr.DocketId = smry.DocketId
    LEFT JOIN 
        dbo.CL_Master_General stat ON smry.StatusId = stat.CodeId AND stat.CodeTypeId = 77
    LEFT JOIN
        dbo.CL_Master_City conCity ON dtl.ConsignorCityId = conCity.CityId
    LEFT JOIN
        dbo.CL_Master_City coneeCity ON dtl.ConsigneeCityId = coneeCity.CityId
    WHERE 
        hdr.DocketNo = @DocketNo;
END

GO

-- Procedure: Usp_Api_UpdateDocketStatus
-- NOTE: Missing in MKFoods
CREATE   PROCEDURE [dbo].[Usp_Api_UpdateDocketStatus] 
    @DocketNo varchar(30),
    @StatusId INT, -- Sent from the app as CodeId
    @Remarks varchar(max),
    @ArrivalPackages INT = NULL,
    @DriverId BIGINT,
    @PodDocumentBase64 varchar(max) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        DECLARE @DocketId BIGINT;
        DECLARE @CurrentLocationId BIGINT;
        DECLARE @CurrentDate DATETIME = GETDATE();
        DECLARE @StatusDesc VARCHAR(100);
        DECLARE @IsDelivered BIT = 0;
        -- 1. Find DocketId and Current Location from CL_Docket / CL_Docket_Summary
        SELECT 
            @DocketId = D.DocketId,
            @CurrentLocationId = DS.ToLocationId 
        FROM CL_Docket D
        INNER JOIN CL_Docket_Summary DS ON D.DocketId = DS.DocketId
        WHERE D.DocketNo = @DocketNo;
        IF @DocketId IS NULL
        BEGIN
            SELECT 0 AS DocumentId, @DocketNo AS DocumentNo, 0 AS IsSuccessfull, 'Docket Not Found' AS ErrorMessage;
            RETURN;
        END
        -- 2. Dynamically Fetch Status Description from CL_Master_General (CodeTypeId = 77)
        SELECT 
            @StatusDesc = CodeDescription
        FROM CL_Master_General
        WHERE CodeTypeId = 77 
          AND CodeId = @StatusId;
        IF @StatusDesc IS NULL
        BEGIN
            SELECT 0 AS DocumentId, @DocketNo AS DocumentNo, 0 AS IsSuccessfull, 'Invalid Status Code ID' AS ErrorMessage;
            RETURN;
        END
        -- Determine if this status means "Delivered" based on previous logic 
        -- (e.g., CodeId = 7 usually maps to Delivered, or checking description text)
        IF LOWER(@StatusDesc) LIKE '%delivered%'
        BEGIN
            SET @IsDelivered = 1;
        END
        -- 3. Update the Master Summary Table (CL_Docket_Summary)
        UPDATE dbo.CL_Docket_Summary
        SET 
            DocketStatus = @StatusDesc,
            StatusId = @StatusId,
            IsDelivered = CASE WHEN @IsDelivered = 1 THEN 1 ELSE IsDelivered END,
            ArrivalDate = CASE WHEN @IsDelivered = 1 THEN @CurrentDate ELSE ArrivalDate END,
            DeliveredPackages = CASE WHEN @ArrivalPackages IS NOT NULL THEN @ArrivalPackages ELSE DeliveredPackages END,
            Remarks = CASE WHEN @Remarks IS NOT NULL AND LEN(@Remarks) > 0 THEN @Remarks ELSE Remarks END
        WHERE DocketId = @DocketId;
        -- 4. Insert into the Tracking History Table (CL_Docket_Status)
        -- NOTE: Ensure 'Remark' column is created in CL_Docket_Status on your SQL Server first:
        -- ALTER TABLE CL_Docket_Status ADD Remark VARCHAR(MAX);
        INSERT INTO dbo.CL_Docket_Status
        (
            DocketId,
            DocketSuffix,
            StatueDate,    -- Original typo preserved for schema match
            Status,
            EntryDate,
            LocationId,
            StatusId,
            Remark         -- New Column
        )
        VALUES
        (
            @DocketId,
            '.',
            @CurrentDate,
            @StatusDesc,
            @CurrentDate,
            @CurrentLocationId,
            @StatusId,
            @Remarks       -- Value mapped from App
        );
        -- Return Success
        SELECT 
            @DocketId AS DocumentId,
            @DocketNo AS DocumentNo,
            1 AS IsSuccessfull,
            'Status Updated Successfully' AS ErrorMessage;
    END TRY
    BEGIN CATCH
        DECLARE @ErrorMessage NVARCHAR(MAX) = ERROR_MESSAGE(); 
        -- Return Failure
        SELECT 
            0 AS DocumentId,
            @DocketNo AS DocumentNo,
            0 AS IsSuccessfull,
            @ErrorMessage AS ErrorMessage;
    END CATCH; 
END;

GO

-- Procedure: Usp_Docket_ScanPOD_Insert
-- NOTE: Missing in MKFoods
/*
-- v1.2		03 July 2022	Added changes for IsMilkrunHrsPerDayEnabled
-- v1.2		19 Sep 2022		Added changes for IsLaneEnabled
*/
CREATE PROCEDURE [dbo].[Usp_Docket_ScanPOD_Insert] 
(
	@DocumentId bigint,
	@DocumentName varchar(500),
	@EntryBy bigint,
	@CompanyId int,
	@LocationId bigint,
	@SignatureName varchar(500) = NULL
)
AS
BEGIN
    BEGIN TRY
		-- If record exists, we might want to update it to preserve existing data, 
		-- but the current logic is Delete then Insert. I'll maintain that for consistency.
		Delete from [dbo].[CL_Pod] where DocumentTypeId = 1 And DocumentId = @DocumentId and isnull(IsForward,0) = 0
		
		Insert Into [dbo].[CL_Pod]
		(
			PodId,	DocumentTypeId,	DocumentId,	ManualNo,	DocumentName,	LocationId,	IsForward,	EntryBy,	EntryDate,	CompanyId,	Signature
		)
		select 	(select isnull(max(PodId),0) + 1 from [dbo].[CL_Pod]) PodId,	
		1 DocumentTypeId,  @DocumentId DocumentId, null	ManualNo, @DocumentName	DocumentName, @LocationId	LocationId,	
		null IsForward, @EntryBy EntryBy, getdate() EntryDate,	@CompanyId CompanyId, @SignatureName Signature
        SELECT  1 AS IsSuccessfull, 'Record save successfully' ErrorMessage ;
    END TRY
    BEGIN CATCH
        DECLARE @ErrorMessage NVARCHAR(MAX) = ERROR_MESSAGE(); 
        RAISERROR(@ErrorMessage, 16, 1);
    END CATCH; 
END;

GO

-- Procedure: Usp_Api_GetDocketStatuses
-- NOTE: Missing in MKFoods
/*
  Usp_Api_GetDocketStatuses
  Returns all active docket statuses from CL_Master_General for CodeTypeId = 77.
  Used by the React Native mobile app to populate the status dropdown dynamically.
*/
CREATE   PROCEDURE [dbo].[Usp_Api_GetDocketStatuses]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        CodeId,
        CodeDescription AS CodeDesc
    FROM CL_Master_General
    WHERE CodeTypeId = 77
    ORDER BY CodeId;
END;

GO

-- Procedure: Usp_Api_SearchLocations
-- NOTE: Missing in MKFoods
CREATE   PROCEDURE Usp_Api_SearchLocations @SearchText VARCHAR(100) AS BEGIN SET NOCOUNT ON; SELECT TOP 20 LocationId, LocationCode, LocationName, CityId FROM CL_Master_Location WHERE (LocationCode LIKE '%' + @SearchText + '%' OR LocationName LIKE '%' + @SearchText + '%') END

GO

-- Procedure: Usp_Api_SearchCustomers
-- NOTE: Missing in MKFoods
CREATE   PROCEDURE Usp_Api_SearchCustomers @SearchText VARCHAR(100) AS BEGIN SET NOCOUNT ON; SELECT TOP 20 CustomerId, CustomerCode, CustomerName FROM CL_Master_Customer WHERE (CustomerCode LIKE '%' + @SearchText + '%' OR CustomerName LIKE '%' + @SearchText + '%') AND ISNULL(IsActive, 1) = 1 END

GO

-- Procedure: Usp_Api_SearchPincodes
-- NOTE: Missing in MKFoods
-- =============================================
-- Author:      TMS API
-- Create date: 2026-02-27
-- Description: Search Pincodes and return CityName
-- =============================================
CREATE   PROCEDURE [dbo].[Usp_Api_SearchPincodes]
    @SearchText VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 20 
        p.PincodeId, 
        p.Pincode, 
        p.CityId,
        c.CityName
    FROM 
        dbo.CL_Master_Pincode p
    LEFT JOIN
        dbo.CL_Master_City c ON p.CityId = c.CityId
    WHERE 
        p.Pincode LIKE @SearchText + '%' 
        AND ISNULL(p.IsActive, 1) = 1
END

GO

-- Procedure: Usp_Api_SearchCities
-- NOTE: Missing in MKFoods
-- =============================================
-- Author:      TMS API
-- Create date: 2026-02-27
-- Description: Search Cities by Name
-- =============================================
CREATE   PROCEDURE [dbo].[Usp_Api_SearchCities]
    @SearchText VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 20 
        CityId, 
        CityName 
    FROM 
        dbo.CL_Master_City
    WHERE 
        IsActive = 1 
        AND CityName LIKE '%' + @SearchText + '%'
    ORDER BY 
        CityName ASC;
END

GO

-- Procedure: Usp_Api_GetCityByPincode
-- NOTE: Missing in MKFoods
-- =============================================
-- Author:      TMS API
-- Create date: 2026-02-27
-- Description: Get City details by Pincode
-- =============================================
CREATE   PROCEDURE [dbo].[Usp_Api_GetCityByPincode]
    @Pincode VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 1 
        c.CityId, 
        c.CityName 
    FROM 
        dbo.CL_Master_Pincode p
    INNER JOIN
        dbo.CL_Master_City c ON p.CityId = c.CityId
    WHERE 
        p.IsActive = 1 
        AND p.Pincode = @Pincode;
END

GO

-- Procedure: Usp_Docket_InsertforQuickDocket
-- NOTE: Missing in MKFoods
CREATE PROCEDURE [dbo].[Usp_Docket_InsertforQuickDocket] @XmlTripsheet XML
AS
BEGIN
    BEGIN TRY
        		Declare @CustomerId BIGINT,@ConsigneeId BIGINT,@ConsignorId BIGINT,@FromLocationId BIGINT,@ToLocationId BIGINT,@FromCityId BIGINT,
		@ToCityId BIGINT,@ToPincodeId BIGINT,@PaybasId BIGINT,@TransportModeId BIGINT,@NoofPkt BIGINT,@ActualWeight numeric(18,2),@EntryBy BIGINT,
		@DocketType varchar(15), @CurrentDate datetime, @DocketNo varchar(30), @DocketId BIGINT, @IsConsignorWalking bit, @IsConsigneeWalking bit,
		@ConsignorName varchar(150), @ConsignorAddress1 varchar(500), @ConsignorPincode varchar(20), @ConsignorCityId BIGINT,
        @ConsigneeName varchar(150), @ConsigneeAddress1 varchar(500), @ConsigneePincode varchar(20), @ConsigneeCityId BIGINT,
        @ServiceTypeId BIGINT
    	Set @CurrentDate = getdate()
		SELECT @DocketId = ISNULL(MAX(DocketId), 0) + 1 FROM dbo.CL_Docket
			SELECT @CustomerId = CustomerId,@ConsigneeId = ConsigneeId,@ConsignorId = ConsignorId,
			@FromLocationId = FromLocationId,@ToLocationId = ToLocationId,@FromCityId= FromCityId,
			@ToCityId = ToCityId,@ToPincodeId = ToPincodeId,@PaybasId = PaybasId,@TransportModeId = TransportModeId,
			@NoofPkt = NoofPkt,@ActualWeight = ActualWeight,@EntryBy = EntryBy, @DocketType = DocketType,
			@DocketNo = DocketNo, @IsConsignorWalking = IsConsignorWalking, @IsConsigneeWalking = IsConsigneeWalking,
			@ConsignorName = ConsignorName, @ConsignorAddress1 = ConsignorAddress1, @ConsignorPincode = ConsignorPincode, @ConsignorCityId = ConsignorCityId,
            @ConsigneeName = ConsigneeName, @ConsigneeAddress1 = ConsigneeAddress1, @ConsigneePincode = ConsigneePincode, @ConsigneeCityId = ConsigneeCityId,
            @ServiceTypeId = ServiceTypeId
        	FROM    ( SELECT   
                    t.value('CustomerId[1]', 'BIGINT') AS CustomerId,
                    t.value('ConsigneeId[1]', 'BIGINT') AS ConsigneeId,
                    t.value('ConsignorId[1]', 'BIGINT') AS ConsignorId,
                    t.value('FromLocationId[1]', 'BIGINT') AS FromLocationId,
                    t.value('ToLocationId[1]', 'BIGINT') AS ToLocationId,
                    t.value('FromCityId[1]', 'BIGINT') AS FromCityId,
                    t.value('ToCityId[1]', 'BIGINT') AS ToCityId,
                    t.value('ToPincodeId[1]', 'BIGINT') AS ToPincodeId,
                    t.value('PaybasId[1]', 'BIGINT') AS PaybasId,
                    t.value('TransportModeId[1]', 'BIGINT') AS TransportModeId,
                    t.value('NoofPkt[1]', 'INT') AS NoofPkt,
                    t.value('ActualWeight[1]', 'numeric(18,2)') AS ActualWeight,
                    t.value('EntryBy[1]', 'BIGINT') AS EntryBy,
                    t.value('DocketType[1]', 'varchar(15)') AS DocketType,
                    t.value('DocketNo[1]', 'varchar(30)') AS DocketNo,
                    t.value('IsConsignorWalking[1]', 'bit') AS IsConsignorWalking,
                    t.value('IsConsigneeWalking[1]', 'bit') AS IsConsigneeWalking,
                    t.value('ConsignorName[1]', 'varchar(150)') AS ConsignorName,
                    t.value('ConsignorAddress1[1]', 'varchar(500)') AS ConsignorAddress1,
                    t.value('ConsignorPincode[1]', 'varchar(20)') AS ConsignorPincode,
                    t.value('ConsignorCityId[1]', 'BIGINT') AS ConsignorCityId,
                    t.value('ConsigneeName[1]', 'varchar(150)') AS ConsigneeName,
                    t.value('ConsigneeAddress1[1]', 'varchar(500)') AS ConsigneeAddress1,
                    t.value('ConsigneePincode[1]', 'varchar(20)') AS ConsigneePincode,
                    t.value('ConsigneeCityId[1]', 'BIGINT') AS ConsigneeCityId,
                    t.value('ServiceTypeId[1]', 'BIGINT') AS ServiceTypeId
            FROM      @XmlTripsheet.nodes('ModelMainApi')
                    AS x ( t )
        ) C;
        -- Fallback LocationId because Quick Docket UI now uses City and Pincode instead of explicit Location dropdown
        DECLARE @ActualFromLocationId BIGINT = @FromLocationId;
        IF (@ActualFromLocationId = 0)
        BEGIN
            SELECT TOP 1 @ActualFromLocationId = LocationId FROM CL_Master_Location WHERE CityId = @FromCityId AND IsActive=1;
            IF (@ActualFromLocationId IS NULL OR @ActualFromLocationId = 0) SET @ActualFromLocationId = 1;
        END
        DECLARE @ActualToLocationId BIGINT = @ToLocationId;
        IF (@ActualToLocationId = 0)
        BEGIN
            SELECT TOP 1 @ActualToLocationId = LocationId FROM CL_Master_Location WHERE CityId = @ToCityId AND IsActive=1;
            IF (@ActualToLocationId IS NULL OR @ActualToLocationId = 0) SET @ActualToLocationId = 1;
        END
		Insert into CL_Docket
		(
		DocketId, DocketNo, DocketDate, FromLocationId, ToLocationId, FromCityId, ToCityId, 
		TransportModeId, PaybasId, Edd, Packages, ActualWeight, ChargedWeight, BusinessTypeId,
		ServiceTypeId, BillLocationId, EntryBy, EntryDate, IsCancel, CompanyId
		)
		 SELECT @DocketId,
            COALESCE(
                CASE
                    WHEN @DocketType = 'CMP' THEN
                        dbo.Ufn_OperationDocumentNomenclature_GetNextDocumentCode(@ActualFromLocationId, @CurrentDate, 1, 0)
                    ELSE
                        @DocketNo
                END,
                'TMP-' + CAST(@DocketId AS varchar(20))
            ),
			Convert(varchar, @CurrentDate, 106),
           @ActualFromLocationId FromLocationId, @ActualToLocationId ToLocationId, @FromCityId FromCityId, @ToCityId ToCityId, 
		   @TransportModeId  TransportModeId, @PaybasId PaybasId, Convert(varchar, @CurrentDate, 106) Edd, 
		   @NoofPkt Packages, @ActualWeight ActualWeight, @ActualWeight ChargedWeight, 1 BusinessTypeId,
		   ISNULL(@ServiceTypeId, 1) ServiceTypeId, 1 BillLocationId, @EntryBy, @CurrentDate EntryDate, 0 IsCancel, 1 CompanyId
		   Insert Into CL_Docket_Charge
		   (
		   DocketId, ContractCustomerId, ContractId, ProductTypeId, PackagingTypeId, FtlTypeId, RateTypeId,
		   Freight, FreightRate, SubTotal, TaxTotal, GrandTotal, GstAmount, IsBillingPartyGstPayer
		   )
          SELECT @DocketId DocketId, @CustomerId ContractCustomerId, 1 ContractId, 1 ProductTypeId, 1 PackagingTypeId, 1 FtlTypeId, 1 RateTypeId,
		   0 Freight, 0 FreightRate, 0 SubTotal, 0 TaxTotal, 0 GrandTotal, 0 GstAmount, 0 IsBillingPartyGstPayer
		   Insert Into CL_Docket_Detail
		   (
		   DocketId, PickupDeliveryTypeId, LoadTypeId, IndustryId, DivisionId, 
		   IsLocal, IsOda, IsDeferment, IsVolumetric, IsCod, IsDacc, IsPermit, 
		   IsMultiPickup, IsMultiDelivery, ConsignorId, ConsignorName, ConsignorAddress1,
		   ConsignorCityId, ConsignorPincode, ConsignorMobileNo, ConsignorEmailId,ConsignorGstTinNo,
		   ConsigneeId, ConsigneeName, ConsigneeAddress1, ConsigneeCityId, ConsigneePincode, ConsigneeMobileNo, PincodeId
		   )
		   Select 
		   @DocketId DocketId, 0 PickupDeliveryTypeId, 0 LoadTypeId, 0 IndustryId, 0 DivisionId, 
		   0 IsLocal, 0 IsOda, 0 IsDeferment, 1 IsVolumetric, 0 IsCod, 0 IsDacc, 0 IsPermit, 
		   0 IsMultiPickup, 0 IsMultiDelivery, 
           @ConsignorId ConsignorId, 
		   @ConsignorName ConsignorName, 
		   @ConsignorAddress1 ConsignorAddress1,
		   @ConsignorCityId ConsignorCityId,
		   @ConsignorPincode ConsignorPincode,
		   Case when @IsConsignorWalking = 1 then null else ConD.MobileNo end  ConsignorMobileNo,
		   Case when @IsConsignorWalking = 1 then null else ConD.EmailId end  ConsignorEmailId,
		   Case when @IsConsignorWalking = 1 then null else ConD.GstTinNo end  ConsignorGstTinNo,
		   @ConsigneeId ConsigneeId, 
		   @ConsigneeName ConsigneeName, 
		   @ConsigneeAddress1 ConsigneeAddress1, 
		   @ConsigneeCityId ConsigneeCityId, 
		   @ConsigneePincode ConsigneePincode, 
		   Case when @IsConsigneeWalking = 1 then null else ConeeD.MobileNo end ConsigneeMobileNo,
		   @ToPincodeId
		   From CL_Master_Customer Con
		   left Join CL_Master_Customer_Detail ConD ON ConD.CustomerId = Con.CustomerId
		   Inner Join CL_Master_Customer Conee ON Conee.CustomerId = @ConsigneeId
		   left Join CL_Master_Customer_Detail ConeeD ON ConeeD.CustomerId = Conee.CustomerId
		   Where Con.CustomerId = @ConsignorId
        INSERT INTO dbo.CL_Docket_Summary
        (
            DocketId,
            DocketSuffix,
            ToLocationId,
            Packages,
            ActualWeight,
            ChargedWeight,
            CurrentLocationId,
            DocketStatus,
            StockType,
            ArrivalPackages,
            ArrivalWeight,
            StockTypeId,
            FlowTypeId,
            StatusId,
            ArrivalDate,
            DeliveryProcessId,
            IsAvailableForDRS,
            IsDelivered
        )
        SELECT @DocketId DocketId,
               '.',
               @ActualToLocationId ToLocationId,
               @NoofPkt Packages,
               @ActualWeight ActualWeight,
               @ActualWeight ChargedWeight,
               @ActualFromLocationId FromLocationId,
				'Booked',
               'Booking Stock',
               @NoofPkt,
               @ActualWeight,
                    4,
                    4,
                    1,
               NULL,
               0,
               0 IsAvailableForDRS,
               0 
        INSERT INTO dbo.CL_Docket_Status
        (
            DocketId,
            DocketSuffix,
            StatueDate,
            Status,
            EntryDate,
            LocationId,
            StatusId
        )
        SELECT @DocketId,
               '.',
               @CurrentDate DocketDateTime,
               'Booked',
               GETDATE(),
               @ActualFromLocationId,
               1
			INSERT INTO [dbo].[CL_Docket_Tax_Detail]
			(
				DocketId, TaxCode, TaxAmount, TaxPercentage
			)
			Select @DocketId, 7 TaxCode, 0 TaxAmount, 0 TaxPercentage
			INSERT INTO [dbo].[CL_Docket_Tax_Detail]
			(
				DocketId, TaxCode, TaxAmount, TaxPercentage
			)
			Select @DocketId, 8 TaxCode, 0 TaxAmount, 0 TaxPercentage
			INSERT INTO [dbo].[CL_Docket_Tax_Detail]
			(
				DocketId, TaxCode, TaxAmount, TaxPercentage
			)
			Select @DocketId, 9 TaxCode, 0 TaxAmount, 0 TaxPercentage
			Insert Into [dbo].[CL_Docket_Invoice]
			(
			   DocketId, InvoiceId, InvoiceNo, InvoiceDate, PartNo, PartDescription, TypeOfPackage, 
			   Length, Breadth, Height, InvoiceAmount, Packages, VolumetricWeight, ActualWeight, ChargedWeight, EwayBillNo
			)
			Select @DocketId, 1 InvoiceId, 'INV-1' InvoiceNo, Convert(varchar, @CurrentDate, 106) InvoiceDate, 
			'1' PartNo, '-' PartDescription, 1 TypeOfPackage, 
			  0 Length, 0 Breadth, 0 Height, 0 InvoiceAmount, @NoofPkt Packages, 0 VolumetricWeight, @ActualWeight ActualWeight, 
			  @ActualWeight ChargedWeight,  '-' EwayBillNo
		   exec CL_BarCode_Ins  @DocketId, 'Docket'
			Select @DocketId AS DocumentId ,
            DocketNo AS DocumentNo ,
            1 AS IsSuccessfull 
			from CL_Docket Where DocketId = @DocketId
    END TRY
    BEGIN CATCH
        DECLARE @ErrorMessage NVARCHAR(MAX) = ERROR_MESSAGE(); 
        RAISERROR(@ErrorMessage, 16, 1);
    END CATCH; 
END;

GO

-- Procedure: Usp_Api_GetDashboardStats
-- NOTE: Missing in MKFoods
CREATE PROCEDURE [dbo].[Usp_Api_GetDashboardStats]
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

GO

-- Procedure: Usp_Api_UpdateDocket
-- NOTE: Missing in MKFoods
CREATE   PROCEDURE [dbo].[Usp_Api_UpdateDocket]
    @DocketNo       VARCHAR(50),
    @ConsignorId    BIGINT,
    @ConsignorName  NVARCHAR(200),
    @ConsigneeId    BIGINT,
    @ConsigneeName  NVARCHAR(200),
    @FromLocationId BIGINT,
    @FromCityId     BIGINT,
    @ToLocationId   BIGINT,
    @ToCityId       BIGINT,
    @ConsignorAddress1 NVARCHAR(500),
    @ConsignorPincode  NVARCHAR(20),
    @ConsignorCityId   BIGINT,
    @ConsigneeAddress1 NVARCHAR(500),
    @ConsigneePincode  NVARCHAR(20),
    @ConsigneeCityId   BIGINT,
    @NoofPkt        INT,
    @ActualWeight   DECIMAL(18,2),
    @PaybasId       BIGINT,
    @TransportModeId BIGINT,
    @UpdatedBy      BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    -- Block update if docket is exactly Delivered (StatusId = 6)
    DECLARE @StatusId INT;
    SELECT @StatusId = ds.StatusId
    FROM dbo.CL_Docket d
    INNER JOIN dbo.CL_Docket_Summary ds ON ds.DocketId = d.DocketId
    WHERE d.DocketNo = @DocketNo AND ISNULL(d.IsCancel, 0) = 0;
    IF @StatusId IS NULL
    BEGIN
        SELECT 0 AS IsSuccessfull, 'Docket not found or cancelled.' AS ErrorMessage;
        RETURN;
    END
    IF @StatusId = 6
    BEGIN
        SELECT 0 AS IsSuccessfull, 'Cannot update a delivered docket.' AS ErrorMessage;
        RETURN;
    END
    DECLARE @DocketId BIGINT;
    SELECT @DocketId = DocketId FROM dbo.CL_Docket WHERE DocketNo = @DocketNo;
    -- Fallback LocationId because Quick Docket UI now uses City and Pincode instead of explicit Location dropdown
    DECLARE @ActualFromLocationId BIGINT = @FromLocationId;
    IF (@ActualFromLocationId = 0)
    BEGIN
        SELECT TOP 1 @ActualFromLocationId = LocationId FROM CL_Master_Location WHERE CityId = @FromCityId AND IsActive=1;
        IF (@ActualFromLocationId IS NULL OR @ActualFromLocationId = 0) SET @ActualFromLocationId = 1;
    END
    DECLARE @ActualToLocationId BIGINT = @ToLocationId;
    IF (@ActualToLocationId = 0)
    BEGIN
        SELECT TOP 1 @ActualToLocationId = LocationId FROM CL_Master_Location WHERE CityId = @ToCityId AND IsActive=1;
        IF (@ActualToLocationId IS NULL OR @ActualToLocationId = 0) SET @ActualToLocationId = 1;
    END
    -- Update CL_Docket main table
    UPDATE dbo.CL_Docket SET
        FromLocationId   = @ActualFromLocationId,
        ToLocationId     = @ActualToLocationId,
        FromCityId       = @FromCityId,
        ToCityId         = @ToCityId,
        TransportModeId  = @TransportModeId,
        PaybasId         = @PaybasId,
        Packages         = @NoofPkt,
        ActualWeight     = @ActualWeight,
        ChargedWeight    = @ActualWeight
    WHERE DocketId = @DocketId;
    -- Update CL_Docket_Detail (consignor / consignee names & details)
    UPDATE dbo.CL_Docket_Detail SET
        ConsignorId       = @ConsignorId,
        ConsignorName     = @ConsignorName,
        ConsignorAddress1 = @ConsignorAddress1,
        ConsignorPincode  = @ConsignorPincode,
        ConsignorCityId   = @ConsignorCityId,
        ConsigneeId       = @ConsigneeId,
        ConsigneeName     = @ConsigneeName,
        ConsigneeAddress1 = @ConsigneeAddress1,
        ConsigneePincode  = @ConsigneePincode,
        ConsigneeCityId   = @ConsigneeCityId
    WHERE DocketId = @DocketId;
    -- Update CL_Docket_Summary (keep packages/weights in sync)
    UPDATE dbo.CL_Docket_Summary SET
        Packages         = @NoofPkt,
        ActualWeight     = @ActualWeight,
        ChargedWeight    = @ActualWeight
    WHERE DocketId = @DocketId;
    SELECT 1 AS IsSuccessfull, 'Docket updated successfully.' AS ErrorMessage;
END

GO

-- Procedure: Usp_DrsUpdate_GetDrsList
-- NOTE: Missing in MKFoods
CREATE PROCEDURE [dbo].[Usp_DrsUpdate_GetDrsList]
    @FromDate DATE,
    @ToDate DATE,
    @DrsNos VARCHAR(MAX),
    @LocationId SMALLINT,
    @CompanyId TINYINT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT  h.DrsId,
            h.DrsNo,
            h.DrsDate,
            h.TotalDocket,
            h.TotalPackages,
            h.TotalActualWeight,
            h.VehicleNo,
            h.FirstDriverName AS DriverName,
            ISNULL(fc.CityName, '') + CASE WHEN h.ToCityId > 0 THEN ' ~ ' + ISNULL(tc.CityName,'') ELSE '' END AS RouteName
    FROM    dbo.CL_Drs_Header h
    LEFT JOIN dbo.CL_Master_City fc ON fc.CityId = h.FromCityId AND h.FromCityId > 0
    LEFT JOIN dbo.CL_Master_City tc ON tc.CityId = h.ToCityId AND h.ToCityId > 0
    WHERE   h.LocationId = @LocationId
            AND h.CompanyId = @CompanyId
            AND h.IsCancel = 0
            AND (
                    (h.DrsNo IN (SELECT Items FROM dbo.Split(@DrsNos, ',')) AND ISNULL(@DrsNos, '') != '')
                    OR
                    (ISNULL(@DrsNos, '') = '' AND h.DrsDate BETWEEN @FromDate AND @ToDate)
                )
            -- Show DRS only if at least one docket is still pending/partially delivered
            AND EXISTS (
                SELECT 1 
                FROM dbo.CL_Drs_Detail d 
                WHERE d.DrsId = h.DrsId 
                  AND ISNULL(d.IsDelivered, 0) = 0 
                  AND ISNULL(d.UndeliveredReasonId, 0) = 0
            );
    SET NOCOUNT OFF;
END;

GO

-- Procedure: Usp_DrsUpdate_GetDrsDocketListById
-- NOTE: Different from MKFoods
CREATE PROCEDURE [dbo].[Usp_DrsUpdate_GetDrsDocketListById]
    @DrsId BIGINT, @LocationId SMALLINT, @CompanyId TINYINT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT  h.DrsNo, h.DrsDate, h.StartKm,
            h.FirstDriverName AS DriverName,
            h.VehicleNo, h.TotalDocket, h.TotalPackages, h.TotalActualWeight,
            ISNULL(fc.CityName,'') + CASE WHEN h.ToCityId > 0 THEN ' ~ ' + ISNULL(tc.CityName,'') ELSE '' END AS RouteName
    FROM    dbo.CL_Drs_Header h
    LEFT JOIN dbo.CL_Master_City fc ON fc.CityId = h.FromCityId AND h.FromCityId > 0
    LEFT JOIN dbo.CL_Master_City tc ON tc.CityId = h.ToCityId AND h.ToCityId > 0
    WHERE   h.DrsId = @DrsId AND h.LocationId = @LocationId AND h.CompanyId = @CompanyId AND h.IsCancel = 0;
    SELECT  DocketId      = d.DocketId,
            DocketSuffix  = d.DocketSuffix,
            DocketNo      = dk.DocketNo,
            DocketDate    = dk.DocketDate,
            ConsignorName = dd.ConsignorName,
            ConsigneeName = dd.ConsigneeName,
            Paybas        = pb.CodeDescription,
            Origin        = fl.LocationCode,
            Destination   = tl.LocationCode,
            Edd           = dk.Edd,
            BookedPackages  = dk.Packages,
            ArrivedPackages = d.ArrivedPackages,
            PendingPackages = d.ArrivedPackages,
            Packages        = dk.Packages,
            ActualWeight    = dk.ActualWeight,
            ISNULL(STUFF((SELECT ',' + CONVERT(varchar,b.BarCode) FROM CL_BarCode_Trn b
                WHERE b.documentId=dk.DocketId AND b.documentType='Docket' FOR XML PATH('')),1,1,''),'--') DocketNoBarcode,
            '' DocketNoBarcodeScan
    FROM    dbo.CL_Drs_Detail d
    CROSS APPLY (SELECT dh.DrsId,dh.LocationId,dh.CompanyId,dh.IsCancel FROM dbo.CL_Drs_Header dh WHERE dh.DrsId=d.DrsId) DRSHeader
    CROSS APPLY (SELECT dk.DocketId,dk.DocketNo,dk.DocketDate,dk.FromLocationId,dk.ToLocationId,dk.PaybasId,dk.Edd,dk.Packages,dk.ActualWeight FROM CL_Docket dk WHERE dk.DocketId=d.DocketId) dk
    CROSS APPLY (SELECT dd.ConsignorName,dd.ConsigneeName FROM dbo.CL_Docket_Detail dd WHERE dd.DocketId=d.DocketId) dd
    CROSS APPLY (SELECT fl.LocationCode FROM dbo.CL_Master_Location fl WHERE fl.LocationId=dk.FromLocationId) fl
    CROSS APPLY (SELECT tl.LocationCode FROM dbo.CL_Master_Location tl WHERE tl.LocationId=dk.ToLocationId) tl
    CROSS APPLY (SELECT pb.CodeDescription FROM dbo.CL_Master_General pb WHERE pb.CodeTypeId=14 AND pb.CodeId=dk.PaybasId) pb
    WHERE   d.DrsId=@DrsId AND DRSHeader.LocationId=@LocationId AND DRSHeader.CompanyId=@CompanyId AND DRSHeader.IsCancel=0;
    SET NOCOUNT OFF;
END;

GO

-- Procedure: Usp_Drs_GetDocketParts
-- NOTE: Missing in MKFoods
CREATE PROCEDURE dbo.Usp_Drs_GetDocketParts @DocketId BIGINT AS BEGIN SET NOCOUNT ON; SELECT p.InvoiceId, p.PartId, p.PartName, p.Quantity AS TotalQty, ISNULL(del.DeliveredSoFar, 0) AS DeliveredSoFar, p.Quantity - ISNULL(del.DeliveredSoFar, 0) AS RemainingQty, CASE WHEN p.Quantity - ISNULL(del.DeliveredSoFar, 0) <= 0 THEN 1 ELSE 0 END AS IsFullyDelivered, ISNULL(p.PartAmount, 0) AS PartAmount, ISNULL(p.IsCod, 0) AS IsCod FROM dbo.CL_Docket_Invoice_Part p OUTER APPLY (SELECT SUM(dp.DeliveredQty) AS DeliveredSoFar FROM dbo.CL_Drs_Detail_Part dp WHERE dp.DocketId = p.DocketId AND dp.InvoiceId = p.InvoiceId AND dp.PartId = p.PartId) del WHERE p.DocketId = @DocketId ORDER BY p.InvoiceId, p.PartId; END;

GO

-- Procedure: Usp_Api_GetDrsReasons
-- NOTE: Missing in MKFoods
CREATE PROCEDURE [dbo].[Usp_Api_GetDrsReasons]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        CodeTypeId,
        CodeId AS ReasonId,
        CodeDescription AS ReasonLabel
    FROM dbo.CL_Master_General
    WHERE CodeTypeId IN (40, 41, 42)
      AND IsActive = 1
    ORDER BY CodeTypeId, CodeId;
    SET NOCOUNT OFF;
END;

GO

