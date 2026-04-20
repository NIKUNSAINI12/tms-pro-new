USE [MKFoods]
GO


-- =============================================
-- 1. ALTER COMMANDS FOR EXTRA COLUMNS IN TMS_2026
-- =============================================

IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name = N'Remark' AND Object_ID = Object_ID(N'CL_Docket_Status'))
BEGIN
    ALTER TABLE CL_Docket_Status ADD Remark varchar(MAX) NULL;
END
GO

IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name = N'PartDeliveryReasonId' AND Object_ID = Object_ID(N'CL_Docket_Summary'))
BEGIN
    ALTER TABLE CL_Docket_Summary ADD PartDeliveryReasonId int NULL;
END
GO

IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name = N'UndeliveredReasonId' AND Object_ID = Object_ID(N'CL_Docket_Summary'))
BEGIN
    ALTER TABLE CL_Docket_Summary ADD UndeliveredReasonId int NULL;
END
GO

IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name = N'IsRTO' AND Object_ID = Object_ID(N'CL_Docket_Summary'))
BEGIN
    ALTER TABLE CL_Docket_Summary ADD IsRTO bit NOT NULL DEFAULT 0;
END
GO

IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name = N'ScanPkt' AND Object_ID = Object_ID(N'CL_Drs_Detail'))
BEGIN
    ALTER TABLE CL_Drs_Detail ADD ScanPkt numeric(18, 2) NULL;
END
GO

IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name = N'IsClosed' AND Object_ID = Object_ID(N'CL_Drs_Detail'))
BEGIN
    ALTER TABLE CL_Drs_Detail ADD IsClosed bit NULL;
END
GO

IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name = N'PendingAmount' AND Object_ID = Object_ID(N'CL_Drs_Detail'))
BEGIN
    ALTER TABLE CL_Drs_Detail ADD PendingAmount decimal(18, 2) NULL;
END
GO

IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name = N'AmountCollected' AND Object_ID = Object_ID(N'CL_Drs_Detail'))
BEGIN
    ALTER TABLE CL_Drs_Detail ADD AmountCollected decimal(18, 2) NULL;
END
GO

IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name = N'CompanyId' AND Object_ID = Object_ID(N'CL_Master_Route'))
BEGIN
    ALTER TABLE CL_Master_Route ADD CompanyId tinyint NULL;
END
GO

-- =============================================
-- 2. CREATE COMMANDS FOR TABLES MISSING IN MKFoods
-- =============================================

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'CL_Drs_Detail_Part') AND type in (N'U'))
BEGIN
CREATE TABLE CL_Drs_Detail_Part (
    Id bigint PRIMARY KEY IDENTITY(1,1),
    DrsId bigint NOT NULL,
    DocketId bigint NOT NULL,
    DocketSuffix varchar(10) NOT NULL,
    InvoiceId bigint NOT NULL,
    PartId int NOT NULL,
    PartName nvarchar(100) NOT NULL,
    TotalQty numeric(12, 3) NOT NULL,
    DeliveredQty numeric(12, 3) NOT NULL,
    EntryDate datetime NOT NULL,
    DriverName varchar(100) NULL,
    DriverPhone varchar(20) NULL,
    VehicleNo varchar(50) NULL
);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'CL_Drs_Collection_History') AND type in (N'U'))
BEGIN
CREATE TABLE CL_Drs_Collection_History (
    Id bigint PRIMARY KEY IDENTITY(1,1),
    DrsId bigint NULL,
    DocketId bigint NULL,
    DocketSuffix varchar(10) NULL,
    InvoiceId bigint NULL,
    PartId int NULL,
    PartName varchar(255) NULL,
    CollectedAmount decimal(18, 2) NULL,
    UpdateBy int NULL,
    CollectionDate datetime NULL,
    DriverName varchar(100) NULL,
    DriverPhone varchar(20) NULL,
    VehicleNo varchar(50) NULL
);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'CL_Auth_RefreshToken') AND type in (N'U'))
BEGIN
CREATE TABLE CL_Auth_RefreshToken (
    Id int PRIMARY KEY IDENTITY(1,1),
    UserId int NOT NULL,
    Token varchar(255) NOT NULL,
    Expiration datetime NOT NULL,
    IsRevoked bit NULL DEFAULT 0,
    CreatedAt datetime NULL DEFAULT GETDATE()
);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'CL_User_OTP') AND type in (N'U'))
BEGIN
CREATE TABLE CL_User_OTP (
    OTPId int PRIMARY KEY IDENTITY(1,1),
    UserId int NOT NULL,
    OTP nvarchar(6) NOT NULL,
    ExpiryTime datetime NOT NULL,
    IsUsed bit NULL DEFAULT 0,
    CreatedOn datetime NULL DEFAULT GETDATE()
);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'CL_Master_FinancialYearRight') AND type in (N'U'))
BEGIN
CREATE TABLE CL_Master_FinancialYearRight (
    UserId smallint NOT NULL,
    FinancialYearName varchar(20) NOT NULL,
    FinancialYearValue varchar(20) NOT NULL,
    IsActive bit NOT NULL DEFAULT 1,
    EntryBy smallint NOT NULL,
    EntryDate datetime NOT NULL DEFAULT GETDATE(),
    UpdateBy smallint NULL,
    UpdateDate datetime NULL
);
END
GO


GO

-- Source: Disk file (Usp_Api_GetDeliveryDockets)
GO



-- ============================================================
-- Author:      TMS Dev
-- Description: Get delivery dockets for a driver by status
--              StatusFilter: 'PENDING' | 'COMPLETED' | 'ALL'
--              Pending   = IsDelivered = 0
--              Completed = IsDelivered = 1
-- EXEC Usp_Api_GetDeliveryDockets 0, 'ALL'
-- ============================================================
CREATE OR ALTER PROCEDURE [dbo].[Usp_Api_GetDeliveryDockets]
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

        -- Status label: dynamically look up from CL_Master_General via StatusId
        ISNULL(mg.CodeDescription, 'At Booking Location') AS DocketStatus,
        ds.StatusId,
        ds.StockTypeId,

        -- Locations
        fromLoc.LocationName  AS Origin,
        toLoc.LocationName    AS Destination,
        curLoc.LocationName   AS CurrentLocation,

        -- Consignor / Consignee
        cons.CustomerName     AS ConsignorName,
        conee.CustomerName    AS ConsigneeName,

        -- Delivery details
        ds.DeliveryDate       AS DeliveryDateTime,
        d.Edd                 AS EDD,

        CASE WHEN ISNULL(d.CustomerReferenceNo, '') = '' THEN 'NA'
             ELSE d.CustomerReferenceNo END AS ReferenceNo,

        -- POD image URL
        CASE WHEN pod.DocumentName IS NULL THEN ''
             ELSE ISNULL(podUrl.Value, '') + ISNULL(pod.DocumentName, '')
        END AS PodUrl,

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
        ISNULL(ds.IsDelivered, 0) AS IsDelivered

    FROM dbo.CL_Docket d
    INNER JOIN dbo.CL_Docket_Detail   dd  ON dd.DocketId  = d.DocketId
    INNER JOIN dbo.CL_Docket_Summary  ds  ON ds.DocketId  = d.DocketId
    INNER JOIN dbo.CL_Master_Location fromLoc ON fromLoc.LocationId = d.FromLocationId
    INNER JOIN dbo.CL_Master_Location toLoc   ON toLoc.LocationId   = d.ToLocationId
    INNER JOIN dbo.CL_Master_Location curLoc  ON curLoc.LocationId  = ds.CurrentLocationId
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
        SELECT Value FROM dbo.CL_Master_Application_Setting WHERE Id = 8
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
        )
        -- Explicit Filters
        AND (
            @ConsigneeFilter = ''
            OR conee.CustomerName LIKE '%' + @ConsigneeFilter + '%'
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


GO

-- Source: Disk file (Usp_Api_GetDocketStatus)
GO



SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
  Usp_Api_GetDocketStatus
  Returns full tracking details for a single docket.
  Result Set 1: Docket Summary (no PodUrl â€” pods returned separately)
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
    INNER JOIN dbo.CL_Docket_Summary  ds      ON ds.DocketId      = d.DocketId
    INNER JOIN dbo.CL_Master_Location fromLoc ON fromLoc.LocationId = d.FromLocationId
    INNER JOIN dbo.CL_Master_Location toLoc   ON toLoc.LocationId   = d.ToLocationId
    INNER JOIN dbo.CL_Master_Location curLoc  ON curLoc.LocationId  = ds.CurrentLocationId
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

    -- Result Set 3: Status history (newest first)
    SELECT
        ISNULL(
            NULLIF(st.Status, ''),
            ISNULL(mg2.CodeDescription, 'Unknown')
        ) AS Status,
        st.StatueDate   AS StatusDate,
        loc.LocationName AS Location,
        ISNULL(st.Remark, '') AS Remark
    FROM dbo.CL_Docket_Status st
    INNER JOIN dbo.CL_Docket d ON d.DocketId = st.DocketId
    LEFT  JOIN dbo.CL_Master_Location loc ON loc.LocationId = st.LocationId
    LEFT  JOIN dbo.CL_Master_General mg2  ON mg2.CodeTypeId = 77 AND mg2.CodeId = st.StatusId
    WHERE d.DocketNo = @DocketNo
    ORDER BY st.StatueDate DESC;

    -- Result Set 4: ALL POD images (supports multiple for partial delivery)
    -- Note: PodUrl is just the filename; frontend constructs the full URL using the local API base
    SELECT
        pod.PodId,
        pod.DocumentName                   AS PodUrl,
        pod.DocumentName,
        pod.EntryDate                      AS UploadedOn
    FROM dbo.CL_Pod pod
    INNER JOIN dbo.CL_Docket d ON d.DocketId = pod.DocumentId
    WHERE pod.DocumentTypeId = 1
      AND d.DocketNo = @DocketNo
    ORDER BY pod.EntryDate DESC;

    SET NOCOUNT OFF;
END;
GO


GO

-- Source: Disk file (Usp_Api_GetDocketDetailsByNo)
GO

-- =============================================
-- Author:      TMS App
-- Create date: 2026-02-25
-- Description: Gets Docket Details for POD Scan Screen
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[Usp_Api_GetDocketDetailsByNo] 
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


GO

-- Source: Disk file (Usp_Api_UpdateDocketStatus)
GO



SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[Usp_Api_UpdateDocketStatus] 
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
 

GO

-- Source: DB (Usp_Docket_ScanPOD_Insert)
GO


/*
-- v1.2		03 July 2022	Added changes for IsMilkrunHrsPerDayEnabled
-- v1.2		19 Sep 2022		Added changes for IsLaneEnabled
*/
CREATE OR ALTER PROCEDURE [dbo].[Usp_Docket_ScanPOD_Insert] 
(
	@DocumentId bigint,
	@DocumentName varchar(500),
	@EntryBy bigint,
	@CompanyId int,
	@LocationId bigint
)
AS


BEGIN
    BEGIN TRY

		Delete from [dbo].[CL_Pod] where DocumentTypeId = 1 And DocumentId = @DocumentId and isnull(IsForward,0) = 0

		Insert Into [dbo].[CL_Pod]
		(
			PodId,	DocumentTypeId,	DocumentId,	ManualNo,	DocumentName,	LocationId,	IsForward,	EntryBy,	EntryDate,	CompanyId,	Signature
		)
		select 	(select isnull(max(PodId),0) + 1 from [dbo].[CL_Pod]) PodId,	
		1 DocumentTypeId,  @DocumentId DocumentId, null	ManualNo, @DocumentName	DocumentName, @LocationId	LocationId,	
		null IsForward, @EntryBy EntryBy, getdate() EntryDate,	@CompanyId CompanyId, null	Signature
	

        SELECT  1 AS IsSuccessfull, 'Record save successfully' ErrorMessage ;
                   
    END TRY
    BEGIN CATCH
        DECLARE @ErrorMessage NVARCHAR(MAX) = ERROR_MESSAGE(); 
        RAISERROR(@ErrorMessage, 16, 1);
    END CATCH; 
END;




GO

-- Source: Disk file (Usp_Api_GetDocketStatuses)
GO



SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
  Usp_Api_GetDocketStatuses
  Returns all active docket statuses from CL_Master_General for CodeTypeId = 77.
  Used by the React Native mobile app to populate the status dropdown dynamically.
*/
CREATE OR ALTER PROCEDURE [dbo].[Usp_Api_GetDocketStatuses]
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


GO

-- Source: DB (Usp_Api_SearchLocations)
GO


CREATE OR ALTER PROCEDURE Usp_Api_SearchLocations @SearchText VARCHAR(100) AS BEGIN SET NOCOUNT ON; SELECT TOP 20 LocationId, LocationCode, LocationName, CityId FROM CL_Master_Location WHERE (LocationCode LIKE '%' + @SearchText + '%' OR LocationName LIKE '%' + @SearchText + '%') END



GO

-- Source: DB (Usp_Api_SearchCustomers)
GO


CREATE OR ALTER PROCEDURE Usp_Api_SearchCustomers @SearchText VARCHAR(100) AS BEGIN SET NOCOUNT ON; SELECT TOP 20 CustomerId, CustomerCode, CustomerName FROM CL_Master_Customer WHERE (CustomerCode LIKE '%' + @SearchText + '%' OR CustomerName LIKE '%' + @SearchText + '%') AND ISNULL(IsActive, 1) = 1 END



GO

-- Source: Disk file (Usp_Api_SearchPincodes)
GO

-- =============================================
-- Author:      TMS API
-- Create date: 2026-02-27
-- Description: Search Pincodes and return CityName
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[Usp_Api_SearchPincodes]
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


GO

-- Source: Disk file (Usp_Api_SearchCities)
GO

-- =============================================
-- Author:      TMS API
-- Create date: 2026-02-27
-- Description: Search Cities by Name
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[Usp_Api_SearchCities]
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


GO

-- Source: Disk file (Usp_Api_GetCityByPincode)
GO

-- =============================================
-- Author:      TMS API
-- Create date: 2026-02-27
-- Description: Get City details by Pincode
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[Usp_Api_GetCityByPincode]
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


GO

-- Source: Disk file (Usp_Docket_InsertforQuickDocket_FIXED)
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[Usp_Docket_InsertforQuickDocket] @XmlTripsheet XML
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
                        dbo.Ufn_OperationDocumentNomenclature_GetNextDocumentCode(@ActualFromLocationId, @CurrentDate, 1)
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

-- Source: DB (Usp_Api_GetDashboardStats)
GO


/*
  Usp_Api_GetDashboardStats
  Returns live dashboard statistics and recent alerts for the mobile app.
  Result Set 1: Counts (Pending, In Transit, Delivered)
  Result Set 2: Recent Alerts (Top 5 latest docket statuses)
*/
CREATE OR ALTER PROCEDURE [dbo].[Usp_Api_GetDashboardStats]
    @UserId INT = 0, @FromDate DATE = NULL, @ToDate DATE = NULL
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

-- Source: Disk file (Usp_Api_UpdateDocket)
GO



CREATE OR ALTER PROCEDURE [dbo].[Usp_Api_UpdateDocket]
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


GO

-- Source: DB (Usp_DrsUpdate_GetDrsList)
GO


CREATE OR ALTER PROCEDURE [dbo].[Usp_DrsUpdate_GetDrsList]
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

-- Source: DB (Usp_DrsUpdate_GetDrsDocketListById)
GO



CREATE OR ALTER PROCEDURE [dbo].[Usp_DrsUpdate_GetDrsDocketListById]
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

-- Source: DB (Usp_Drs_GetDocketParts)
GO


CREATE OR ALTER PROCEDURE dbo.Usp_Drs_GetDocketParts @DocketId BIGINT AS BEGIN SET NOCOUNT ON; SELECT p.InvoiceId, p.PartId, p.PartName, p.Quantity AS TotalQty, ISNULL(del.DeliveredSoFar, 0) AS DeliveredSoFar, p.Quantity - ISNULL(del.DeliveredSoFar, 0) AS RemainingQty, CASE WHEN p.Quantity - ISNULL(del.DeliveredSoFar, 0) <= 0 THEN 1 ELSE 0 END AS IsFullyDelivered, ISNULL(p.PartAmount, 0) AS PartAmount, ISNULL(p.IsCod, 0) AS IsCod FROM dbo.CL_Docket_Invoice_Part p OUTER APPLY (SELECT SUM(dp.DeliveredQty) AS DeliveredSoFar FROM dbo.CL_Drs_Detail_Part dp WHERE dp.DocketId = p.DocketId AND dp.InvoiceId = p.InvoiceId AND dp.PartId = p.PartId) del WHERE p.DocketId = @DocketId ORDER BY p.InvoiceId, p.PartId; END;



GO

-- Source: DB (Usp_Api_GetDrsReasons)
GO


CREATE OR ALTER PROCEDURE [dbo].[Usp_Api_GetDrsReasons]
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

-- Source: DB (Usp_General_IsValueAvailable)
GO


CREATE OR ALTER PROCEDURE [dbo].[Usp_General_IsValueAvailable]
    @UserId VARCHAR(100),    
    @FieldName VARCHAR(255),
    @FieldValue VARCHAR(255),
    @GeneralId VARCHAR(15) = NULL,
    @ReferenceId VARCHAR(15) = NULL,
    @CompanyId TINYINT = NULL, 
    @IsSuccessfull BIT OUTPUT,
    @IsAvailable BIT OUTPUT,
    @Message VARCHAR(255) OUTPUT
AS
BEGIN
    DECLARE @TableName VARCHAR(255), 
            @ColumnName VARCHAR(255), 
            @PrimaryKeyColumn VARCHAR(255),
            @ReferenceColumnName VARCHAR(255), 
            @ReferenceIdColumnName VARCHAR(255), 
            @SQL NVARCHAR(MAX),
            @ErrorMessage NVARCHAR(500),
            @SuccessMessage NVARCHAR(500);

    -- Fetch Mapping Details
    SELECT @TableName = TableName,
           @ColumnName = ColumnName,          
           @PrimaryKeyColumn = PrimaryKeyColumnName,
           @ReferenceColumnName = ReferenceColumnName,
           @ReferenceIdColumnName = ReferenceIdColumnName
    FROM CL_General_FieldTableMapping
    WHERE FieldName = @FieldName;

    IF @TableName IS NULL OR @ColumnName IS NULL OR @PrimaryKeyColumn IS NULL
    BEGIN
        SET @IsSuccessfull = 0;
        SET @IsAvailable = 0;
        SET @Message = 'Invalid Field Name. Please ensure to provide correct fieldName.';
        RETURN;
    END

    -- Check UserId
    IF NOT EXISTS (SELECT 1 FROM dbo.CL_Master_User WHERE UserId = @UserId)
    BEGIN
        SET @IsSuccessfull = 0;
        SET @IsAvailable = 0;
        SET @Message = 'User Id is not valid.';
        RETURN;
    END

    -- Build error and success messages
    IF @FieldName = 'CompanyCode'
    BEGIN
        SET @ErrorMessage = @FieldName + ' already exists in the system. Please enter a unique ' + @FieldName;
    END
    ELSE
    BEGIN
        SET @ErrorMessage = @FieldName + ' already exists ' + 
            CASE 
                WHEN ISNULL(@ReferenceColumnName, '') = '' THEN ''
                ELSE 'within the same ' + @ReferenceColumnName + ' '
            END +
            'in your company. Please enter another ' + @FieldName;
    END

    SET @SuccessMessage = @FieldName + ' is available to use';

    -- Build Dynamic Query
    SET @SQL = 'IF EXISTS (SELECT 1 FROM ' + QUOTENAME(@TableName) + ' WHERE ' + QUOTENAME(@ColumnName) + ' = @FieldValue';

    -- Add CompanyId filter (if table has CompanyId column)
    -- Skip CompanyId filter for CompanyCode
    IF @FieldName <> 'CompanyCode' AND @CompanyId IS NOT NULL AND EXISTS (
        SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = @TableName AND COLUMN_NAME = 'CompanyId'
    )
    BEGIN
        SET @SQL = @SQL + ' AND ' + QUOTENAME('CompanyId') + ' = @CompanyId';
    END

    -- Add ReferenceId filter
    IF @ReferenceId IS NOT NULL AND @ReferenceIdColumnName IS NOT NULL
    BEGIN
        SET @SQL = @SQL + ' AND ' + QUOTENAME(@ReferenceIdColumnName) + ' = @ReferenceId';
    END

    -- Exclude current record (for updates)
    IF @GeneralId IS NOT NULL
    BEGIN
        SET @SQL = @SQL + ' AND ' + QUOTENAME(@PrimaryKeyColumn) + ' != @GeneralId';
    END

    -- Complete the IF EXISTS block
    SET @SQL = @SQL + ') 
    BEGIN
        SET @IsSuccessfull = 0;
        SET @IsAvailable = 0;
        SET @Message = @ErrorMessage;
    END 
    ELSE 
    BEGIN
        SET @IsSuccessfull = 1;
        SET @IsAvailable = 1;
        SET @Message = @SuccessMessage;
    END';

    -- Debug: Print the SQL
    PRINT @SQL;

    -- Execute Dynamic SQL
    EXEC sp_executesql @SQL,
         N'@FieldValue VARCHAR(255), @ReferenceId VARCHAR(15), @CompanyId TINYINT, @GeneralId VARCHAR(15), @ErrorMessage NVARCHAR(500), @SuccessMessage NVARCHAR(500), @IsSuccessfull BIT OUTPUT, @IsAvailable BIT OUTPUT, @Message VARCHAR(255) OUTPUT',
         @FieldValue, @ReferenceId, @CompanyId, @GeneralId, @ErrorMessage, @SuccessMessage, @IsSuccessfull OUTPUT, @IsAvailable OUTPUT, @Message OUTPUT;
END





























--USE [TMS_2026]
--GO
--/****** Object:  StoredProcedure [dbo].[Usp_General_IsValueAvailable]    Script Date: 04-02-2026 11:38:41 ******/
--SET ANSI_NULLS ON
--GO
--SET QUOTED_IDENTIFIER ON
--GO
--CREATE OR ALTER PROCEDURE [dbo].[Usp_General_IsValueAvailable]
--    @UserId VARCHAR(100),    
--    @FieldName VARCHAR(255),
--    @FieldValue VARCHAR(255),
--    @GeneralId VARCHAR(15) = NULL,
--    @ReferenceId VARCHAR(15) = NULL,
--    @IsSuccessfull BIT OUTPUT,
--    @IsAvailable BIT OUTPUT,
--    @Message VARCHAR(255) OUTPUT
--AS
--BEGIN
--    DECLARE @TableName VARCHAR(255), @ColumnName VARCHAR(255), 
--            @PrimaryKeyColumn VARCHAR(255),
--            @ReferenceColumnName VARCHAR(255), 
--            @ReferenceIdColumnName VARCHAR(255), 
--            @SQL NVARCHAR(MAX);

--    -- Fetch Mapping Details
--    SELECT @TableName = TableName,
--           @ColumnName = ColumnName,          
--           @PrimaryKeyColumn = PrimaryKeyColumnName,
--           @ReferenceColumnName = ReferenceColumnName,
--           @ReferenceIdColumnName = ReferenceIdColumnName
--    FROM CL_General_FieldTableMapping
--    WHERE FieldName = @FieldName;

--    IF @TableName IS NULL OR @ColumnName IS NULL OR @PrimaryKeyColumn IS NULL
--    BEGIN
--        SET @IsSuccessfull = 0;
--        SET @IsAvailable = 0;
--        SET @Message = 'Invalid Field Name. Please ensure to provide correct fieldName.';
--        RETURN;
--    END

--    -- Check UserId
--    IF NOT EXISTS (SELECT 1 FROM dbo.CL_Master_User WHERE UserId = @UserId)
--    BEGIN
--        SET @IsSuccessfull = 0;
--        SET @IsAvailable = 0;
--        SET @Message = 'User Id is not valid.';
--        RETURN;
--    END

--    -- Build Dynamic Query
--    SET @SQL = 'IF EXISTS (SELECT 1 FROM ' + @TableName + ' WHERE ' + @ColumnName + ' = @FieldValue';

--    IF @ReferenceId IS NOT NULL
--        SET @SQL = @SQL + ' AND ' + @ReferenceIdColumnName + ' = @ReferenceId';

--    IF @GeneralId IS NOT NULL
--        SET @SQL = @SQL + ' AND ' + @PrimaryKeyColumn + ' != @GeneralId';

--    SET @SQL = @SQL + ') BEGIN
--            SET @IsSuccessfull = 0;
--            SET @IsAvailable = 0;


--            SET @Message = ''' + @FieldName + ' already exists '+ 
--			case when isnull(@ReferenceColumnName,'') = '' THEN '' ELSE 'within the same '  END+
--			isnull(@ReferenceColumnName,'') + '. Please enter another ' + @FieldName + '''';
--    SET @SQL = @SQL + ' END ELSE BEGIN
--            SET @IsSuccessfull = 1;
--            SET @IsAvailable = 1;
--            SET @Message = ''' + @FieldName + ' is available to use''';
--    SET @SQL = @SQL + ' END';

--    PRINT @SQL;

--    EXEC sp_executesql @SQL,
--         N'@FieldValue VARCHAR(255), @ReferenceId VARCHAR(15), @IsSuccessfull BIT OUTPUT, @IsAvailable BIT OUTPUT, @Message VARCHAR(255) OUTPUT, @GeneralId VARCHAR(15)',
--         @FieldValue, @ReferenceId, @IsSuccessfull OUTPUT, @IsAvailable OUTPUT, @Message OUTPUT, @GeneralId;
--END



GO

-- Source: DB (Usp_MasterUser_GetByUserName)
GO


--USE [TMS_2026]
--GO
--/****** Object:  StoredProcedure [dbo].[Usp_MasterUser_GetByUserName]    Script Date: 29-01-2026 18:29:09 ******/
--SET ANSI_NULLS ON
--GO
--SET QUOTED_IDENTIFIER ON
--GO

--CREATE OR ALTER PROCEDURE [dbo].[Usp_MasterUser_GetByUserName]
--    @UserName NVARCHAR(100),
--    @Password NVARCHAR(255) = NULL, -- Optional parameter for password validation
--    @CompanyCode NVARCHAR(50) =null
--AS
--BEGIN
--    SET NOCOUNT ON;

--    BEGIN TRY

     
--     DECLARE 
--            @CompanyId INT = NULL,
--            @IsSuperCompany BIT = 0,
--            @UserId INT = NULL,
--            @UserActive BIT = 0;

--             /* ==============================================
--       1️⃣ Validate Company (if provided)
--    ============================================== */

--        IF @CompanyCode IS NOT NULL
--        BEGIN
--            SELECT TOP 1
--                @CompanyId = CompanyId,
--                @IsSuperCompany = 0
--            FROM CL_Master_Company
--            WHERE CompanyCode = @CompanyCode;

--            IF @CompanyId IS NULL
--            BEGIN
--                SELECT 0 AS IsUserValidForCompany,
--                       0 AS IsPasswordValid,
--                       'Company does not exist.' AS ErrorMessage;
--                RETURN;
--            END

--            IF NOT EXISTS (
--                SELECT 1 FROM CL_Master_Company 
--                WHERE CompanyId = @CompanyId AND IsActive = 1
--            )
--            BEGIN
--                SELECT 0 AS IsUserValidForCompany,
--                       0 AS IsPasswordValid,
--                       'Company is inactive.' AS ErrorMessage;
--                RETURN;
--            END
--        END

--    /* ==============================================
--       2️⃣ Validate User
--    ============================================== */

--        SELECT TOP 1
--            @UserId = UserId,
--            @UserActive = ISNULL(IsActive,0)
--        FROM CL_Master_User
--        WHERE UserName = @UserName;

--        IF @UserId IS NULL
--        BEGIN
--            SELECT 0 AS IsUserValidForCompany,
--                   0 AS IsPasswordValid,
--                   'User does not exist.' AS ErrorMessage;
--            RETURN;
--        END

--        IF @UserActive = 0
--        BEGIN
--            SELECT 0 AS IsUserValidForCompany,
--                   0 AS IsPasswordValid,
--                   'User is inactive.' AS ErrorMessage;
--            RETURN;
--        END

  

--    /* ==============================================
--       4️⃣ Validate User-Company Mapping
--       (Skip mapping if Super Company)
--    ============================================== */

--        DECLARE @IsUserValidForCompany BIT = 1;

--        IF @CompanyCode IS NOT NULL AND @IsSuperCompany = 0
--        BEGIN
--            IF NOT EXISTS (
--                SELECT 1 
--                FROM CL_Master_User_Company
--                WHERE UserId = @UserId
--                  AND CompanyId = @CompanyId
--            )
--            BEGIN
--                SET @IsUserValidForCompany = 0;
--            END
--        END

  

--        SELECT  
--            CMU.UserId,
--            CMU.UserName,
--            CMU.Password,
--            CMU.LocationId,
--            CML.LocationCode,
--            CML.LocationHierarchyId,

--            CMU.DefaultCompanyId,
--            CMC.CompanyCode AS DefaultCompanyCode,
--            CMC.CompanyName AS DefaultCompanyName,

--            CMU.DefaultWarehouseId,
--            CMW.WarehouseName AS DefaultWarehouseName,
--            CMU.IsActive,

--            -- ✅ Role fetched from CL_Master_General instead of CL_Master_Role
--            UPPER(MG_Role.CodeDescription) AS RoleName,
--            MG_Role.CodeId AS RoleId,

--            -- ✅ Password validation logic
--            CASE 
--                WHEN @Password IS NULL THEN 1 -- Skip password check if not provided
--                WHEN CMU.Password = @Password THEN 1 -- Password matches
--                ELSE 0 -- Password doesn't match
--            END AS IsPasswordValid,
--             1 AS IsUserValidForCompany


--        FROM dbo.CL_Master_User CMU
--            LEFT JOIN dbo.CL_Master_Location CML ON CMU.LocationId = CML.LocationId
--            LEFT JOIN dbo.CL_Master_Company CMC ON CMU.DefaultCompanyId = CMC.CompanyId
--            LEFT JOIN dbo.CL_Master_Warehouse CMW ON CMU.DefaultWarehouseId = CMW.WarehouseId
            
--            -- 🔁 Using CL_Master_General for Role lookup (CodeTypeId = 311)
--            LEFT JOIN dbo.CL_Master_General MG_Role 
--                ON CMU.RoleId = MG_Role.CodeId 
--               AND MG_Role.CodeTypeId = 311

--        WHERE 
--            CMU.UserName = @UserName
--            AND (@Password IS NULL OR CMU.Password = @Password)

--           AND CMC.CompanyCode = @CompanyCode; -- Add company 


--    END TRY
--    BEGIN CATCH
--        DECLARE @ErrorMessage NVARCHAR(4000);
--        SET @ErrorMessage = ERROR_MESSAGE();
--        RAISERROR(@ErrorMessage, 16, 1);
--    END CATCH;

--    SET NOCOUNT OFF;
--END

CREATE OR ALTER PROCEDURE [dbo].[Usp_MasterUser_GetByUserName]
    @UserName NVARCHAR(100),
    @Password NVARCHAR(255) = NULL,
    @CompanyCode NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        DECLARE 
            @CompanyId INT = NULL,
            @IsSuperCompany BIT = 0,
            @UserId INT = NULL,
            @UserActive BIT = 0,
            @IsUserValidForCompany BIT = 1,
            @IsPasswordValid BIT = 0;

    /* ==============================================
        Validate Company
    ============================================== */

        IF @CompanyCode IS NOT NULL
        BEGIN
            SELECT TOP 1
                @CompanyId = CompanyId,
                @IsSuperCompany = 0
            FROM CL_Master_Company
            WHERE CompanyCode = @CompanyCode;

            IF @CompanyId IS NULL
            BEGIN
                SELECT 0 AS IsUserValidForCompany,
                       0 AS IsPasswordValid,
                       'Company does not exist.' AS ErrorMessage;
                RETURN;
            END

            IF NOT EXISTS (
                SELECT 1 
                FROM CL_Master_Company 
                WHERE CompanyId = @CompanyId AND IsActive = 1
            )
            BEGIN
                SELECT 0 AS IsUserValidForCompany,
                       0 AS IsPasswordValid,
                       'Company is inactive.' AS ErrorMessage;
                RETURN;
            END
        END

    /* ==============================================
        Validate User
    ============================================== */

        SELECT TOP 1
            @UserId = UserId,
            @UserActive = ISNULL(IsActive,0)
        FROM CL_Master_User
        WHERE UserName = @UserName;

        IF @UserId IS NULL
        BEGIN
            SELECT 0 AS IsUserValidForCompany,
                   0 AS IsPasswordValid,
                   'User does not exist.' AS ErrorMessage;
            RETURN;
        END

        IF @UserActive = 0
        BEGIN
            SELECT 0 AS IsUserValidForCompany,
                   0 AS IsPasswordValid,
                   'User is inactive.' AS ErrorMessage;
            RETURN;
        END

    /* ==============================================
       3️⃣ Validate Password
    ============================================== */

        IF @Password IS NULL
            SET @IsPasswordValid = 1;
        ELSE IF EXISTS (
            SELECT 1 FROM CL_Master_User
            WHERE UserId = @UserId AND Password = @Password
        )
            SET @IsPasswordValid = 1;
        ELSE
            SET @IsPasswordValid = 0;

        IF @IsPasswordValid = 0
        BEGIN
            SELECT 0 AS IsUserValidForCompany,
                   0 AS IsPasswordValid,
                   'Invalid password.' AS ErrorMessage;
            RETURN;
        END

    /* ==============================================
       4️⃣ Validate User-Company Mapping
    ============================================== */

        IF @CompanyCode IS NOT NULL AND @IsSuperCompany = 0
        BEGIN
            IF NOT EXISTS (
                SELECT 1 
                FROM CL_Master_User_Company
                WHERE UserId = @UserId
                  AND CompanyId = @CompanyId
            )
            BEGIN
                SET @IsUserValidForCompany = 0;

                SELECT 0 AS IsUserValidForCompany,
                       1 AS IsPasswordValid,
                       'User not mapped to this company.' AS ErrorMessage;
                RETURN;
            END
        END

    /* ==============================================
       5️⃣ Final User Data Return
    ============================================== */

        SELECT  
            CMU.UserId,
            CMU.UserName,
            CMU.LocationId,
            CML.LocationCode,
            CML.LocationHierarchyId,

            CMU.DefaultCompanyId,
            CMC.CompanyCode AS DefaultCompanyCode,
            CMC.CompanyName AS DefaultCompanyName,

            CMU.DefaultWarehouseId,
            CMW.WarehouseName AS DefaultWarehouseName,
            CMU.IsActive,

            UPPER(MG_Role.CodeDescription) AS RoleName,
            MG_Role.CodeId AS RoleId,

            @IsPasswordValid AS IsPasswordValid,
            @IsUserValidForCompany AS IsUserValidForCompany

        FROM dbo.CL_Master_User CMU
            LEFT JOIN dbo.CL_Master_Location CML 
                ON CMU.LocationId = CML.LocationId
            LEFT JOIN dbo.CL_Master_Company CMC 
                ON CMU.DefaultCompanyId = CMC.CompanyId
            LEFT JOIN dbo.CL_Master_Warehouse CMW 
                ON CMU.DefaultWarehouseId = CMW.WarehouseId
            LEFT JOIN dbo.CL_Master_General MG_Role 
                ON CMU.RoleId = MG_Role.CodeId 
               AND MG_Role.CodeTypeId = 311

        WHERE CMU.UserId = @UserId;

    END TRY
    BEGIN CATCH
        DECLARE @ErrorMessage NVARCHAR(4000);
        SET @ErrorMessage = ERROR_MESSAGE();
        RAISERROR(@ErrorMessage, 16, 1);
    END CATCH

    SET NOCOUNT OFF;
END




GO

-- Source: DB (Usp_GenerateOTP)
GO

CREATE OR ALTER PROCEDURE [dbo].[Usp_GenerateOTP]
    @UserId INT,
    @OTP NVARCHAR(6),
    @ExpiryMinutes INT = 5
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO CL_User_OTP (UserId, OTP, ExpiryTime)
    VALUES (@UserId, @OTP, DATEADD(MINUTE, @ExpiryMinutes, GETDATE()));

    SELECT 'OTP generated successfully.' AS Message;
END


GO

-- Source: DB (Usp_VerifyOTP)
GO

CREATE OR ALTER PROCEDURE [dbo].[Usp_VerifyOTP]
    @UserId INT,
    @OTP NVARCHAR(6)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1 
        FROM CL_User_OTP 
        WHERE UserId = @UserId 
          AND OTP = @OTP 
          AND IsUsed = 0 
          AND ExpiryTime > GETDATE()
    )
    BEGIN
        UPDATE CL_User_OTP SET IsUsed = 1 WHERE UserId = @UserId AND OTP = @OTP;
        SELECT 1 AS IsValid, 'OTP verified successfully.' AS Message;
    END
    ELSE
    BEGIN
        SELECT 0 AS IsValid, 'Invalid or expired OTP.' AS Message;
    END
END


GO

-- Source: DB (Usp_MasterUser_GetByUserId)
GO


-- EXEC Usp_MasterUser_GetByUserId 1
CREATE OR ALTER PROCEDURE [dbo].[Usp_MasterUser_GetByUserId]
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        SELECT  
            CMU.UserId,
            CMU.UserName,
            CMU.Password,
            CMU.LocationId,
            CML.LocationCode,
            CML.LocationHierarchyId,

                CMU.DefaultCompanyId as CompanyId,

            CMU.DefaultCompanyId,
            CMC.CompanyCode AS DefaultCompanyCode,
            CMC.CompanyName AS DefaultCompanyName,
            CMU.DefaultWarehouseId,
            CMW.WarehouseName AS DefaultWarehouseName,
            CMU.IsActive,
            CMU.Photo,
                -- 🎯 AUTO Financial Year based on current date /add by  anchal for use in account openin
            FY.FinancialYearValue,
            FY.FinancialYearName,

         


            -- ✅ Role fetched from CL_Master_General (CodeTypeId = 311)
            UPPER(MG_Role.CodeDescription) AS RoleName,
            MG_Role.CodeId AS RoleId

        FROM dbo.CL_Master_User CMU
            LEFT JOIN dbo.CL_Master_Location CML 
                ON CMU.LocationId = CML.LocationId
            LEFT JOIN dbo.CL_Master_Company CMC 
                ON CMU.DefaultCompanyId = CMC.CompanyId
            LEFT JOIN dbo.CL_Master_Warehouse CMW 
                ON CMU.DefaultWarehouseId = CMW.WarehouseId

            -- 🔁 Using CL_Master_General for Role lookup
            LEFT JOIN dbo.CL_Master_General MG_Role 
                ON CMU.RoleId = MG_Role.CodeId 
               AND MG_Role.CodeTypeId = 311
               -- logic for FETCHING CURRENT FINANCIAL YEAR
  LEFT JOIN (
      SELECT TOP 1
          UserId,
          FinancialYearName,
          FinancialYearValue
      FROM dbo.CL_Master_FinancialYearRight
      WHERE UserId = @UserId
        AND EntryDate <= GETDATE()
      ORDER BY EntryDate DESC
  ) FY
  ON FY.UserId = CMU.UserId


        WHERE CMU.UserId = @UserId;

    END TRY
    BEGIN CATCH
        DECLARE @ErrorMessage NVARCHAR(4000);
        SET @ErrorMessage = ERROR_MESSAGE();
        RAISERROR(@ErrorMessage, 16, 1);
    END CATCH;

    SET NOCOUNT OFF;
END




GO

-- Source: DB (Usp_Auth_RefreshToken_Get)
GO

CREATE OR ALTER PROCEDURE Usp_Auth_RefreshToken_Get
    @UserId INT,
    @Token VARCHAR(255)
AS
BEGIN
    SELECT TOP 1 * FROM CL_Auth_RefreshToken
    WHERE UserId = @UserId AND Token = @Token
END


GO

-- Source: DB (Usp_Auth_RefreshToken_Insert)
GO

CREATE OR ALTER PROCEDURE Usp_Auth_RefreshToken_Insert
    @UserId INT,
    @Token VARCHAR(255),
    @Expiration DATETIME
AS
BEGIN
    INSERT INTO CL_Auth_RefreshToken(UserId, Token, Expiration)
    VALUES (@UserId, @Token, @Expiration)
END


GO

-- Source: DB (Usp_Auth_RefreshToken_Revoke)
GO

CREATE OR ALTER PROCEDURE Usp_Auth_RefreshToken_Revoke
    @Token VARCHAR(255)
AS
BEGIN
    UPDATE CL_Auth_RefreshToken SET IsRevoked = 1 WHERE Token = @Token
END


GO

-- Source: DB (Usp_ValidateCompanyCode)
GO

--USE [TMS_2026]
--GO
--/****** Object:  StoredProcedure [dbo].[Usp_ValidateCompanyCode]    Script Date: 29-01-2026 17:39:42 ******/
--SET ANSI_NULLS ON
--GO
--SET QUOTED_IDENTIFIER ON
--GO

---- =============================================
---- Stored Procedure: Usp_ValidateCompanyCode
---- Description: Validates if a company code exists and is active
---- =============================================
--CREATE OR ALTER PROCEDURE [dbo].[Usp_ValidateCompanyCode]
--    @CompanyCode NVARCHAR(50),
--    @IsValid BIT OUTPUT,
--    @Message NVARCHAR(500) OUTPUT,
--    @CompanyId INT OUTPUT
--AS
--BEGIN
--    SET NOCOUNT ON;
    
--    DECLARE @CompanyExists BIT = 0;
--    DECLARE @CompanyActive BIT = 0;
--    DECLARE @CompanyName NVARCHAR(200) = NULL;

--    -- Check if company exists
--    SELECT 
--        @CompanyId = CompanyId,
--        @CompanyName = CompanyName,
--        @CompanyExists = 1,
--        @CompanyActive = ISNULL(IsActive, 0)
--    FROM dbo.CL_Master_Company
--    WHERE CompanyCode = @CompanyCode;

--    -- Company doesn't exist
--    IF @CompanyExists = 0 OR @CompanyId IS NULL
--    BEGIN
--        SET @IsValid = 0;
--        SET @Message = 'Company code does not exist.';
--        SET @CompanyId = NULL;
--        RETURN;
--    END

--    -- Company exists but is inactive
--    IF @CompanyActive = 0
--    BEGIN
--        SET @IsValid = 0;
--        SET @Message = 'Company "' + @CompanyName + '" is inactive.';
--        RETURN;
--    END

--    -- Company is valid
--    SET @IsValid = 1;
--    SET @Message = 'Company "' + @CompanyName + '" is valid and active.';
--END
CREATE OR ALTER PROCEDURE [dbo].[Usp_ValidateCompanyCode]
    @CompanyCode NVARCHAR(50),
    @IsValid BIT OUTPUT,
    @Message NVARCHAR(500) OUTPUT,
    @CompanyId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    -- Reset outputs
    SET @IsValid = 0;
    SET @CompanyId = NULL;
    SET @Message = NULL;

    SELECT TOP 1
        @CompanyId = CompanyId,
        @IsValid = CASE WHEN ISNULL(IsActive,0) = 1 THEN 1 ELSE 0 END,
        @Message =
            CASE 
                WHEN IsActive = 1 
                    THEN 'Company "' + CompanyName + '" is valid and active.'
                ELSE 'Company "' + CompanyName + '" is inactive.'
            END
    FROM CL_Master_Company
    WHERE CompanyCode = @CompanyCode;

    -- If no company found
    IF @CompanyId IS NULL
    BEGIN
        SET @IsValid = 0;
        SET @Message = 'Company code does not exist.';
    END
END


GO

-- Source: DB (Usp_MasterUser_GetById)
GO



CREATE OR ALTER PROCEDURE [dbo].[Usp_MasterUser_GetById]
    @UserId SMALLINT,
    @IsSuccessfull BIT OUTPUT,
    @Message NVARCHAR(255) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    -- Check if user exists
    IF NOT EXISTS (SELECT 1 FROM dbo.CL_Master_User WHERE UserId = @UserId)
    BEGIN
        SET @IsSuccessfull = 0;
        SET @Message = 'User not found.';
        RETURN;
    END;

    BEGIN TRY
        
        SELECT DISTINCT
            CME.UserId,
            CME.Password,
            CME.Name,
            CME.UserName,
            CME.MobileNo,
            CME.IsActive,
            CME.LocationId,

            ISNULL(CLM.LocationCode, '') + ':' + ISNULL(CLM.LocationName, '') AS LocationCode,

            CME.ManagerId,
            CMUM.UserName AS ManagerName,

            CME.RoleId,
            CME.EmailId,
            CME.Address,
            CME.Gender,
            CME.DoB,
            CME.DoJ,
            CMGRole.CodeDescription AS RoleName,
            CMGUserType.CodeDescription AS UserType,

            CME.UserStatusId AS UserStatus,
            CMUE.UserName AS EntryByName,
            CME.EntryDate,
            CMUU.UserName AS UpdateByName,
            CME.UpdateDate,

            -- Existing IDs
            CME.DefaultCompanyId,
            CME.DefaultWarehouseId,

            -- ⭐ Newly Added
            CMDC.CompanyName AS DefaultCompanyName,
            CMDW.WarehouseName AS DefaultWarehouseName,

            CASE WHEN CME.Gender = 1 THEN 'Male' ELSE 'Female' END AS GenderString,
            CASE WHEN CME.UserStatusId = 1 THEN 'Permanent' ELSE 'Contractual' END AS UserStatusString,

            CME.UserStatusId,
            CME.UserTypeId,
            CME.UserTypeMapId,

            CASE WHEN CME.UserTypeId = 3 THEN CMV.VendorCode
                 WHEN CME.UserTypeId = 4 THEN CMC.CustomerCode
                 ELSE '' END AS UserTypeMapCode,

            CASE WHEN CME.UserTypeId = 3 THEN CMV.VendorName
                 WHEN CME.UserTypeId = 4 THEN CMC.CustomerName
                 ELSE '' END AS UserTypeMapName,

            CME.Photo,

            -- Companies (Saved Ids)
            STUFF((SELECT ',' + CAST(CompanyId AS VARCHAR)
                   FROM dbo.CL_Master_User_Company
                   WHERE UserId = CME.UserId
                   FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 1, '') AS SavedUserCompany,

            -- Companies (Codes)
            STUFF((SELECT ',' + MC.CompanyCode
                   FROM dbo.CL_Master_User_Company UC
                        INNER JOIN dbo.CL_Master_Company MC ON MC.CompanyId = UC.CompanyId
                   WHERE UC.UserId = CME.UserId
                   FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 1, '') AS UserCompany

        FROM dbo.CL_Master_User CME

        CROSS APPLY (
            SELECT LocationCode, LocationName
            FROM dbo.CL_Master_Location
            WHERE LocationId = CME.LocationId
        ) CLM

        CROSS APPLY (
            SELECT CodeDescription
            FROM dbo.CL_Master_General
            WHERE CodeTypeId = 1 AND CodeId = CME.UserTypeId
        ) CMGUserType

        CROSS APPLY (
            SELECT CodeDescription
            FROM dbo.CL_Master_General
            WHERE CodeTypeId = 12 AND CodeId = CME.RoleId
        ) CMGRole

        CROSS APPLY (
            SELECT UserName
            FROM dbo.CL_Master_User
            WHERE UserId = CME.EntryBy
        ) CMUE

        OUTER APPLY (
            SELECT UserName
            FROM dbo.CL_Master_User
            WHERE UserId = CME.UpdateBy
        ) CMUU

        OUTER APPLY (
            SELECT UserName
            FROM dbo.CL_Master_User
            WHERE UserId = CME.ManagerId
        ) CMUM

        OUTER APPLY (
            SELECT VendorCode, VendorName
            FROM dbo.CL_Master_Vendor
            WHERE VendorId = CME.UserTypeMapId
        ) CMV

        OUTER APPLY (
            SELECT CustomerCode, CustomerName
            FROM dbo.CL_Master_Customer
            WHERE CustomerId = CME.UserTypeMapId
        ) CMC

        -- ⭐ Default Company Name
        OUTER APPLY (
            SELECT CompanyName
            FROM dbo.CL_Master_Company
            WHERE CompanyId = CME.DefaultCompanyId
        ) CMDC

        -- ⭐ Default Warehouse Name
        OUTER APPLY (
            SELECT WarehouseName
            FROM dbo.CL_Master_Warehouse
            WHERE WarehouseId = CME.DefaultWarehouseId
        ) CMDW

        WHERE CME.UserId = @UserId;

        SET @IsSuccessfull = 1;
        SET @Message = 'User details retrieved successfully.';

    END TRY
    BEGIN CATCH
        SET @IsSuccessfull = 0;
        SET @Message = ERROR_MESSAGE();
    END CATCH
END;


GO

