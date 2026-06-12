-- ================================================================================
-- CONSOLIDATED FIXES FOR [IndiNet_Test] DATABASE
-- This script combines all fixes (C1, C2, C3, H1, H2, H3) required to run the
-- TMS Mobile App with the [IndiNet_Test] database.
--
-- Running this script:
-- 1. Open SQL Server Management Studio (SSMS).
-- 2. Connect to the Dev Server.
-- 3. Open this script and execute it.
-- ================================================================================

USE [IndiNet_Test];
GO

-- ================================================================================
-- FIX C1: Create Usp_ValidateCompanyCode
-- Required by C# UserRepository.ValidateCompanyCodeAsync() during login.
-- ================================================================================
PRINT '--- Applying Fix C1: Usp_ValidateCompanyCode ---';
GO

IF OBJECT_ID('dbo.Usp_ValidateCompanyCode', 'P') IS NOT NULL
    DROP PROCEDURE dbo.Usp_ValidateCompanyCode;
GO

CREATE PROCEDURE [dbo].[Usp_ValidateCompanyCode]
    @CompanyCode  NVARCHAR(50),
    @IsValid      BIT           OUTPUT,
    @Message      NVARCHAR(500) OUTPUT,
    @CompanyId    INT           OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        @CompanyId = CompanyId,
        @IsValid   = CASE WHEN IsActive = 1 THEN 1 ELSE 0 END,
        @Message   = CASE WHEN IsActive = 1 
                          THEN 'Company is valid.'
                          ELSE 'Company is inactive.' END
    FROM dbo.CL_Master_Company
    WHERE CompanyCode = @CompanyCode;

    IF @CompanyId IS NULL
    BEGIN
        SET @IsValid   = 0;
        SET @Message   = 'Company does not exist.';
        SET @CompanyId = NULL;
    END

    SET NOCOUNT OFF;
END;
GO

PRINT 'Fix C1 Applied: Usp_ValidateCompanyCode created successfully.';
GO


-- ================================================================================
-- FIX C2 + C3: Create missing tables CL_Drs_Detail_Part and CL_Drs_Collection_History
-- Required by Usp_Api_CloseDrs (MERGE statements crash without these tables).
-- ================================================================================
PRINT '--- Applying Fix C2+C3: Missing DRS Tables ---';
GO

-- TABLE 1: CL_Drs_Detail_Part
IF OBJECT_ID('dbo.CL_Drs_Detail_Part', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[CL_Drs_Detail_Part] (
        [Id]             BIGINT         IDENTITY(1,1) NOT NULL CONSTRAINT PK_CL_Drs_Detail_Part PRIMARY KEY,
        [DrsId]          BIGINT         NOT NULL,
        [DocketId]       BIGINT         NOT NULL,
        [DocketSuffix]   VARCHAR(5)     NULL,
        [InvoiceId]      BIGINT         NOT NULL,
        [PartId]         INT            NOT NULL,
        [PartName]       VARCHAR(200)   NULL,
        [TotalQty]       DECIMAL(18,2)  NULL CONSTRAINT DF_CL_Drs_Detail_Part_TotalQty DEFAULT(0),
        [DeliveredQty]   DECIMAL(18,2)  NULL CONSTRAINT DF_CL_Drs_Detail_Part_DeliveredQty DEFAULT(0),
        [DriverName]     NVARCHAR(100)  NULL,
        [DriverPhone]    VARCHAR(20)    NULL,
        [VehicleNo]      VARCHAR(20)    NULL,
        [Latitude]       VARCHAR(50)    NULL,
        [Longitude]      VARCHAR(50)    NULL,
        [EntryDate]      DATETIME       NULL CONSTRAINT DF_CL_Drs_Detail_Part_EntryDate DEFAULT(GETDATE())
    );
    PRINT 'Created table: CL_Drs_Detail_Part';
END
ELSE
    PRINT 'Table already exists: CL_Drs_Detail_Part (skipped)';
GO

-- TABLE 2: CL_Drs_Collection_History
IF OBJECT_ID('dbo.CL_Drs_Collection_History', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[CL_Drs_Collection_History] (
        [Id]              BIGINT         IDENTITY(1,1) NOT NULL CONSTRAINT PK_CL_Drs_Collection_History PRIMARY KEY,
        [DrsId]           BIGINT         NOT NULL,
        [DocketId]        BIGINT         NOT NULL,
        [DocketSuffix]    VARCHAR(5)     NULL,
        [InvoiceId]       BIGINT         NULL,
        [PartId]          INT            NULL,
        [PartName]        VARCHAR(200)   NULL,
        [CollectedAmount] DECIMAL(18,2)  NULL CONSTRAINT DF_CL_Drs_Collection_Amount DEFAULT(0),
        [UpdateBy]        BIGINT         NULL,
        [CollectionDate]  DATETIME       NULL CONSTRAINT DF_CL_Drs_Collection_Date DEFAULT(GETDATE()),
        [DriverName]      NVARCHAR(100)  NULL,
        [DriverPhone]     VARCHAR(20)    NULL,
        [VehicleNo]       VARCHAR(20)    NULL,
        [Latitude]        VARCHAR(50)    NULL,
        [Longitude]       VARCHAR(50)    NULL
    );
    PRINT 'Created table: CL_Drs_Collection_History';
END
ELSE
    PRINT 'Table already exists: CL_Drs_Collection_History (skipped)';
GO

PRINT 'Fix C2+C3 Applied: Both DRS tables verified/created successfully.';
GO


-- ================================================================================
-- FIX H1: Create Usp_Api_UpdateDocket
-- Required by TmsReactAppRepository.UpdateDocketAsync() for the UpdateDocket Screen.
-- ================================================================================
PRINT '--- Applying Fix H1: Usp_Api_UpdateDocket ---';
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


-- ================================================================================
-- FIX H2: Create Usp_Api_DeleteDocketPOD
-- Required by TmsReactAppRepository.DeletePodAsync() for DocketTrackingScreen.tsx.
-- ================================================================================
PRINT '--- Applying Fix H2: Usp_Api_DeleteDocketPOD ---';
GO

IF OBJECT_ID('dbo.Usp_Api_DeleteDocketPOD', 'P') IS NOT NULL
    DROP PROCEDURE dbo.Usp_Api_DeleteDocketPOD;
GO

CREATE PROCEDURE [dbo].[Usp_Api_DeleteDocketPOD]
    @PodId  BIGINT,
    @UserId BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        -- Check exists
        IF NOT EXISTS (SELECT 1 FROM dbo.CL_Pod WHERE PodId = @PodId)
        BEGIN
            SELECT 0 AS IsSuccessfull, 'POD record not found.' AS ErrorMessage;
            RETURN;
        END

        -- Hard delete the POD record
        DELETE FROM dbo.CL_Pod WHERE PodId = @PodId;

        SELECT 1 AS IsSuccessfull, 'POD deleted successfully.' AS ErrorMessage;
    END TRY
    BEGIN CATCH
        SELECT 0 AS IsSuccessfull, ERROR_MESSAGE() AS ErrorMessage;
    END CATCH
    SET NOCOUNT OFF;
END;
GO

PRINT 'Fix H2 Applied: Usp_Api_DeleteDocketPOD created successfully.';
GO


-- ================================================================================
-- FIX H3: Create Usp_Api_MarkBarcodeAsPrinted
-- Required by TmsReactAppRepository.MarkBarcodeAsPrintedAsync() for LabelPrinterScreen.tsx.
-- ================================================================================
PRINT '--- Applying Fix H3: Usp_Api_MarkBarcodeAsPrinted ---';
GO

IF OBJECT_ID('dbo.Usp_Api_MarkBarcodeAsPrinted', 'P') IS NOT NULL
    DROP PROCEDURE dbo.Usp_Api_MarkBarcodeAsPrinted;
GO

CREATE PROCEDURE [dbo].[Usp_Api_MarkBarcodeAsPrinted]
    @BarCode VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    -- Update isUsed flag in CL_BarCode_Trn table
    UPDATE dbo.CL_BarCode_Trn
    SET isUsed = 1
    WHERE BarCode = @BarCode;
    SET NOCOUNT OFF;
END;
GO

PRINT 'Fix H3 Applied: Usp_Api_MarkBarcodeAsPrinted created successfully.';
GO

PRINT '================================================================================';
PRINT 'ALL INDINET_TEST FIXES APPLIED SUCCESSFULLY!';
PRINT '================================================================================';
GO
