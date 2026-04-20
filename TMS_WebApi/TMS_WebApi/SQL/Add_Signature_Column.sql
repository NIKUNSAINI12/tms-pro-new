-- Add new column for E-Signature if it doesn't exist
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[CL_Pod]') AND name = N'ESignature')
BEGIN
    ALTER TABLE [dbo].[CL_Pod] ADD [ESignature] NVARCHAR(500) NULL;
END
GO

-- Drop Procedure if it exists to avoid "Incorrect syntax near OR" on older versions
IF OBJECT_ID('[dbo].[Usp_Docket_ScanPOD_Insert]') IS NOT NULL
BEGIN
    DROP PROCEDURE [dbo].[Usp_Docket_ScanPOD_Insert];
END
GO

-- Create Stored Procedure
CREATE OR ALTER PROCEDURE [dbo].[Usp_Docket_ScanPOD_Insert] 
(
	@DocumentId bigint,
	@DocumentName varchar(500) = NULL,
	@EntryBy bigint,
	@CompanyId int,
	@LocationId bigint,
	@SignatureName varchar(500) = NULL
)
AS
BEGIN
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM [dbo].[CL_Pod] WHERE DocumentTypeId = 1 AND DocumentId = @DocumentId AND ISNULL(IsForward,0) = 0)
        BEGIN
            UPDATE [dbo].[CL_Pod]
            SET DocumentName = ISNULL(@DocumentName, DocumentName),
                ESignature = ISNULL(@SignatureName, ESignature),
                UpdateBy = @EntryBy,
                UpdateDate = GETDATE()
            WHERE DocumentTypeId = 1 AND DocumentId = @DocumentId AND ISNULL(IsForward,0) = 0;
        END
        ELSE
        BEGIN
            INSERT INTO [dbo].[CL_Pod]
            (
                PodId, DocumentTypeId, DocumentId, ManualNo, DocumentName, LocationId, IsForward, EntryBy, EntryDate, CompanyId, Signature, ESignature
            )
            VALUES
            (
                (SELECT ISNULL(MAX(PodId),0) + 1 FROM [dbo].[CL_Pod]),
                1, @DocumentId, NULL, @DocumentName, @LocationId, NULL, @EntryBy, GETDATE(), @CompanyId, NULL, @SignatureName
            );
        END
		
        SELECT 1 AS IsSuccessfull, 'Record saved successfully' ErrorMessage;
    END TRY
    BEGIN CATCH
        DECLARE @ErrorMessage NVARCHAR(MAX) = ERROR_MESSAGE(); 
        RAISERROR(@ErrorMessage, 16, 1);
    END CATCH; 
END;
GO
