-- ================================================================================
-- FIX H1: Create Usp_Api_UpdateDocket in [IndiNet_Test]
-- Called by: TmsReactAppRepository.UpdateDocketAsync()
-- Screen: UpdateDocketScreen.tsx in mobile app
-- Run on: IndiNet_Test database
-- ================================================================================

USE [IndiNet_Test];
GO

IF OBJECT_ID('dbo.Usp_Api_UpdateDocket', 'P') IS NOT NULL
    DROP PROCEDURE dbo.Usp_Api_UpdateDocket;
GO

CREATE PROCEDURE [dbo].[Usp_Api_UpdateDocket]
    @DocketNo           VARCHAR(30),
    @ConsignorId        BIGINT        = NULL,
    @ConsignorName      NVARCHAR(150) = NULL,
    @ConsigneeId        BIGINT        = NULL,
    @ConsigneeName      NVARCHAR(150) = NULL,
    @FromLocationId     BIGINT        = NULL,
    @FromCityId         BIGINT        = NULL,
    @ToLocationId       BIGINT        = NULL,
    @ToCityId           BIGINT        = NULL,
    @NoofPkt            INT           = NULL,
    @ActualWeight       DECIMAL(18,3) = NULL,
    @PaybasId           BIGINT        = NULL,
    @TransportModeId    BIGINT        = NULL,
    @UpdatedBy          BIGINT        = NULL,
    @ConsignorAddress1  NVARCHAR(250) = NULL,
    @ConsignorPincode   VARCHAR(10)   = NULL,
    @ConsignorCityId    BIGINT        = NULL,
    @ConsigneeAddress1  NVARCHAR(250) = NULL,
    @ConsigneePincode   VARCHAR(10)   = NULL,
    @ConsigneeCityId    BIGINT        = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        DECLARE @DocketId BIGINT;
        
        SELECT @DocketId = DocketId
        FROM dbo.CL_Docket
        WHERE DocketNo = @DocketNo AND ISNULL(IsCancel, 0) = 0;

        IF @DocketId IS NULL
        BEGIN
            SELECT 0 AS IsSuccessfull, 'Docket not found or has been cancelled.' AS ErrorMessage;
            RETURN;
        END

        -- Update CL_Docket header fields
        UPDATE dbo.CL_Docket SET
            FromLocationId  = ISNULL(@FromLocationId, FromLocationId),
            ToLocationId    = ISNULL(@ToLocationId,   ToLocationId),
            FromCityId      = ISNULL(@FromCityId,     FromCityId),
            ToCityId        = ISNULL(@ToCityId,       ToCityId)
        WHERE DocketId = @DocketId;

        -- Update CL_Docket_Detail fields
        UPDATE dbo.CL_Docket_Detail SET
            ConsignorId       = ISNULL(@ConsignorId,       ConsignorId),
            ConsignorName     = ISNULL(@ConsignorName,     ConsignorName),
            ConsigneeId       = ISNULL(@ConsigneeId,       ConsigneeId),
            ConsigneeName     = ISNULL(@ConsigneeName,     ConsigneeName),
            ConsignorAddress1 = ISNULL(@ConsignorAddress1, ConsignorAddress1),
            ConsignorPincode  = ISNULL(@ConsignorPincode,  ConsignorPincode),
            ConsignorCityId   = ISNULL(@ConsignorCityId,   ConsignorCityId),
            ConsigneeAddress1 = ISNULL(@ConsigneeAddress1, ConsigneeAddress1),
            ConsigneePincode  = ISNULL(@ConsigneePincode,  ConsigneePincode),
            ConsigneeCityId   = ISNULL(@ConsigneeCityId,   ConsigneeCityId)
        WHERE DocketId = @DocketId;

        SELECT 1 AS IsSuccessfull, 'Docket updated successfully.' AS ErrorMessage;
    END TRY
    BEGIN CATCH
        SELECT 0 AS IsSuccessfull, ERROR_MESSAGE() AS ErrorMessage;
    END CATCH
    SET NOCOUNT OFF;
END;
GO

PRINT 'Fix H1 Applied: Usp_Api_UpdateDocket created successfully.';
GO
