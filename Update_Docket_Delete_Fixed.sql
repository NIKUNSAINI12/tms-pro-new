USE MKFoods;
GO

/****** Object:  StoredProcedure [dbo].[Usp_Api_UpdateDocketStatus]    Script Date: Today ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
ALTER   PROCEDURE [dbo].[Usp_Api_UpdateDocketStatus] 
    @DocketNo varchar(30),
    @StatusId INT, 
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

        SELECT @DocketId = D.DocketId, @CurrentLocationId = DS.ToLocationId 
        FROM CL_Docket D
        INNER JOIN CL_Docket_Summary DS ON D.DocketId = DS.DocketId
        WHERE D.DocketNo = @DocketNo;

        IF @DocketId IS NULL
        BEGIN
            SELECT 0 AS DocumentId, @DocketNo AS DocumentNo, 0 AS IsSuccessfull, 'Docket Not Found' AS ErrorMessage;
            RETURN;
        END

        SELECT @StatusDesc = CodeDescription FROM CL_Master_General WHERE CodeTypeId = 77 AND CodeId = @StatusId;

        IF @StatusDesc IS NULL
        BEGIN
            SELECT 0 AS DocumentId, @DocketNo AS DocumentNo, 0 AS IsSuccessfull, 'Invalid Status Code ID' AS ErrorMessage;
            RETURN;
        END

        -- Determine if this status counts as "Delivered"
        IF LOWER(@StatusDesc) LIKE '%delivered%' SET @IsDelivered = 1;

        -- UPDATE Summary (This keeps the docket VISIBLE but shows status as 'Deleted')
        UPDATE dbo.CL_Docket_Summary
        SET DocketStatus = @StatusDesc, 
            StatusId = @StatusId,
            IsDelivered = CASE WHEN @IsDelivered = 1 THEN 1 ELSE IsDelivered END,
            ArrivalDate = CASE WHEN @IsDelivered = 1 THEN @CurrentDate ELSE ArrivalDate END,
            DeliveredPackages = CASE WHEN @ArrivalPackages IS NOT NULL THEN @ArrivalPackages ELSE DeliveredPackages END,
            Remarks = CASE WHEN @Remarks IS NOT NULL AND LEN(@Remarks) > 0 THEN @Remarks ELSE Remarks END
        WHERE DocketId = @DocketId;

        -- INSERT into Status History for Tracking
        INSERT INTO dbo.CL_Docket_Status (DocketId, DocketSuffix, StatueDate, Status, EntryDate, LocationId, StatusId, Remark, Latitude, Longitude)
        VALUES (@DocketId, '.', @CurrentDate, @StatusDesc, @CurrentDate, @CurrentLocationId, @StatusId, @Remarks, @Latitude, @Longitude);

        SELECT @DocketId AS DocumentId, @DocketNo AS DocumentNo, 1 AS IsSuccessfull, 'Status Updated Successfully' AS ErrorMessage;
    END TRY
    BEGIN CATCH
        SELECT 0 AS DocumentId, @DocketNo AS DocumentNo, 0 AS IsSuccessfull, ERROR_MESSAGE() AS ErrorMessage;
    END CATCH; 
END;
GO
