USE [MKFoods];
GO

-- 1. Create Scanning Tracking Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CL_BarCode_Scanning]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[CL_BarCode_Scanning](
        [scanId] [bigint] IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [DocumentId] [bigint] NOT NULL,
        [DocumentType] [varchar](20) NOT NULL,
        [DocketId] [bigint] NOT NULL,
        [BarCode] [varchar](50) NOT NULL,
        [Dated] [datetime] NOT NULL DEFAULT(GETDATE()),
        [EntryBy] [bigint] NULL
    );
END
GO

-- 2. Fixed Barcode Generation SP (Fixing 'NoofPkt' bug)
CREATE OR ALTER PROCEDURE [dbo].[CL_BarCode_Ins]
    @DocumentId BIGINT,
    @documentType VARCHAR(15)
AS
BEGIN
    DECLARE @Packages INT, @DocketNo VARCHAR(30), @MaxCount INT = 1;
    
    -- Using 'Packages' from CL_Docket (MKFoods schema uses 'Packages' not 'NoofPkt')
    SELECT @Packages = ISNULL(Packages, 0), @DocketNo = DocketNo 
    FROM CL_Docket WHERE DocketId = @DocumentId;

    DELETE FROM CL_BarCode_Trn WHERE documentType = @documentType AND documentId = @DocumentId;

    WHILE @MaxCount <= @Packages
    BEGIN
        -- Generate Barcode: DocketNo + '-' + 4-digit serial
        INSERT INTO CL_BarCode_Trn (documentId, documentType, BarCode, isUsed, sno)
        VALUES (@DocumentId, @documentType, @DocketNo + '-' + RIGHT('0000' + CAST(@MaxCount AS VARCHAR), 4), 0, @MaxCount);
        
        SET @MaxCount = @MaxCount + 1;
    END

    SELECT @DocumentId AS DocumentId, CAST(1 AS BIT) AS IsSuccessfull;
END
GO

-- 3. Port Barcode Fetching SP
CREATE OR ALTER PROCEDURE [dbo].[Usp_GetDocketCartonListByPRSId]
	@DocumentId BIGINT,
	@DocumentType VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT  
        d.DocketNo AS CNoteNo,
        d.Packages AS TotalBox,
        b.BarCode AS BarCodeNo,
        CAST(CASE WHEN s.scanId IS NOT NULL THEN 1 ELSE 0 END AS BIT) AS IsScanned
    FROM CL_BarCode_Trn b
    INNER JOIN CL_Docket d ON d.DocketId = b.documentId
    LEFT JOIN CL_BarCode_Scanning s ON s.BarCode = b.BarCode AND s.DocumentId = @DocumentId AND s.DocumentType = @DocumentType
    WHERE b.documentId IN (
        -- For PRS, scan all dockets in PRS
        SELECT DocketId FROM CL_Prs_Detail WHERE PrsId = @DocumentId AND @DocumentType = 'PRS'
        UNION ALL
        -- For DRS, scan all dockets in DRS
        SELECT DocketId FROM CL_Drs_Detail WHERE DrsId = @DocumentId AND @DocumentType = 'DRS'
    )
    AND b.documentType = 'Docket'
    ORDER BY d.DocketNo, b.sno;
END
GO

-- 4. Port Barcode Scan Insert SP
CREATE OR ALTER PROCEDURE [dbo].[Usp_BarCode_Scanning_Insert]
	@DocumentId BIGINT,
	@DocumentType VARCHAR(20),
	@DocketId BIGINT,
	@BarCode VARCHAR(50),
	@EntryBy BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM CL_BarCode_Scanning WHERE BarCode = @BarCode AND DocumentId = @DocumentId AND DocumentType = @DocumentType)
    BEGIN
        INSERT INTO CL_BarCode_Scanning (DocumentId, DocumentType, DocketId, BarCode, EntryBy, Dated)
        VALUES (@DocumentId, @DocumentType, @DocketId, @BarCode, @EntryBy, GETDATE());
    END

    -- Update Header to mark as scanned if all items are done (Optional automation)
    -- IF @DocumentType = 'PRS' UPDATE CL_Prs_Header SET IsScaned = 1 WHERE PrsId = @DocumentId;
    -- IF @DocumentType = 'DRS' UPDATE CL_Drs_Header SET IsScaned = 1 WHERE DrsId = @DocumentId;

    SELECT CAST(1 AS BIT) AS Success;
END
GO
