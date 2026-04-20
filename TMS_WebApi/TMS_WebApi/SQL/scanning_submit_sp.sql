-- =============================================
-- 3. Submit Scanning Results
-- =============================================
USE [MKFoods]
GO

CREATE OR ALTER PROCEDURE [dbo].[Usp_Api_ScannedBarcode_Insert]
    @DocumentId BIGINT,
    @DocumentType VARCHAR(20),
    @EntryBy BIGINT,
    @XmlBarcodes XML
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        DECLARE @ScannedBarcodes TABLE (BarCode VARCHAR(50))
        
        INSERT INTO @ScannedBarcodes (BarCode)
        SELECT T.c.value('(BarCode)[1]', 'VARCHAR(50)')
        FROM @XmlBarcodes.nodes('/Barcodes/Item') AS T(c)

        -- Insert into scanning trace table
        INSERT INTO CL_BarCode_Scanning (DocumentId, DocumentType, DocketId, BarCode, Dated, EntryBy)
        SELECT 
            @DocumentId, 
            @DocumentType, 
            B.documentId, -- This is DocketId in CL_BarCode_Trn
            B.BarCode, 
            GETDATE(), 
            @EntryBy
        FROM @ScannedBarcodes S
        INNER JOIN CL_BarCode_Trn B ON B.BarCode = S.BarCode
        WHERE NOT EXISTS (
            SELECT 1 FROM CL_BarCode_Scanning 
            WHERE BarCode = S.BarCode 
              AND DocumentId = @DocumentId 
              AND DocumentType = @DocumentType
        )

        -- Mandatory for C# Repository to detect success
        SELECT 1 AS IsSuccessfull, 'Scanning submitted successfully.' AS ErrorMessage;
    END TRY
    BEGIN CATCH
        -- Mandatory for C# Repository to detect failure
        SELECT 0 AS IsSuccessfull, ERROR_MESSAGE() AS ErrorMessage;
    END CATCH
END

GO
