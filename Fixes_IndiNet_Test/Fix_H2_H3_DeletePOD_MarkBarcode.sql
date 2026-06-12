-- ================================================================================
-- FIX H2: Create Usp_Api_DeleteDocketPOD in [IndiNet_Test]
-- Called by: TmsReactAppRepository.DeletePodAsync()
-- Screen: DocketTrackingScreen.tsx (delete POD button)
-- Run on: IndiNet_Test database
-- ================================================================================

USE [IndiNet_Test];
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
-- FIX H3: Create Usp_Api_MarkBarcodeAsPrinted in [IndiNet_Test]
-- Called by: TmsReactAppRepository.MarkBarcodeAsPrintedAsync()
-- Screen: LabelPrinterScreen.tsx
-- Run on: IndiNet_Test database
-- ================================================================================

IF OBJECT_ID('dbo.Usp_Api_MarkBarcodeAsPrinted', 'P') IS NOT NULL
    DROP PROCEDURE dbo.Usp_Api_MarkBarcodeAsPrinted;
GO

CREATE PROCEDURE [dbo].[Usp_Api_MarkBarcodeAsPrinted]
    @BarCode VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    -- IndiNet_Test uses CL_BarCode_Trn table with BarCode + isUsed columns
    -- (discovered from Usp_Api_GetBarcodesByDocketNo which reads this table)
    UPDATE dbo.CL_BarCode_Trn
    SET isUsed = 1
    WHERE BarCode = @BarCode;
    SET NOCOUNT OFF;
END;
GO

PRINT 'Fix H3 Applied: Usp_Api_MarkBarcodeAsPrinted created successfully (uses CL_BarCode_Trn).';
GO
