-- ================================================================================
-- FIX C1: Create Usp_ValidateCompanyCode in [IndiNet_Test]
-- This SP is called by C# UserRepository.ValidateCompanyCodeAsync() during login.
-- IndiNet_Test has Usp_MasterCompany_CheckValidCompanyCode but with different
-- interface (no OUTPUT params). This wrapper bridges the gap.
-- Run on: IndiNet_Test database
-- ================================================================================

USE [IndiNet_Test];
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
