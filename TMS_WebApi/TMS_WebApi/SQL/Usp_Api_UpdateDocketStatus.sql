USE [MKFoods]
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
    @PodDocumentBase64 varchar(max) = NULL,
    @Latitude VARCHAR(50) = NULL,
    @Longitude VARCHAR(50) = NULL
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
            Remark,         -- New Column
            Latitude,
            Longitude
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
            @Remarks,       -- Value mapped from App
            @Latitude,
            @Longitude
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
 