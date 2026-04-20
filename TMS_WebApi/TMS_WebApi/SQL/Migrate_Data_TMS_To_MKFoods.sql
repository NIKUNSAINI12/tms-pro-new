USE [MKFoods]
GO

SET NOCOUNT ON;

PRINT 'Disabling all check constraints in MKFoods...';
EXEC sp_MSforeachtable 'ALTER TABLE ? NOCHECK CONSTRAINT ALL'
PRINT 'Check constraints disabled.';

PRINT 'Cleaning up destination tables in MKFoods...';
DELETE FROM dbo.CL_Drs_Detail_Part;
DELETE FROM dbo.CL_Drs_Detail;
DELETE FROM dbo.CL_Drs_Header;
DELETE FROM dbo.CL_Docket_Invoice_Part;
DELETE FROM dbo.CL_Docket_Invoice;
DELETE FROM dbo.CL_Docket_Tax_Detail;
DELETE FROM dbo.CL_Docket_Status;
DELETE FROM dbo.CL_Docket_Summary;
DELETE FROM dbo.CL_Docket_Detail;
DELETE FROM dbo.CL_Docket_Charge;
DELETE FROM dbo.CL_Docket;
PRINT 'Cleanup complete.';

DECLARE @TablesToCopy TABLE (TableName NVARCHAR(255));
INSERT INTO @TablesToCopy VALUES 
('CL_Docket'),
('CL_Docket_Charge'),
('CL_Docket_Status'),
('CL_Docket_Detail'),
('CL_Docket_Summary'),
('CL_Docket_Invoice'),
('CL_Docket_Invoice_Part'),
('CL_Docket_Tax_Detail'),
('CL_Drs_Header'),
('CL_Drs_Detail');

DECLARE @TableName NVARCHAR(255);
DECLARE table_cursor CURSOR FOR SELECT TableName FROM @TablesToCopy;
OPEN table_cursor;
FETCH NEXT FROM table_cursor INTO @TableName;

WHILE @@FETCH_STATUS = 0
BEGIN
    IF (OBJECT_ID('TMS_2026.dbo.' + @TableName) IS NOT NULL AND OBJECT_ID('MKFoods.dbo.' + @TableName) IS NOT NULL)
    BEGIN
        DECLARE @Columns NVARCHAR(MAX) = '';
        SELECT @Columns = COALESCE(@Columns + ', ', '') + QUOTENAME(COLUMN_NAME)
        FROM MKFoods.INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME = @TableName
          AND COLUMNPROPERTY(OBJECT_ID(@TableName), COLUMN_NAME, 'IsIdentity') = 0
          AND COLUMN_NAME IN (SELECT COLUMN_NAME FROM TMS_2026.INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @TableName);

        IF (@Columns != '')
        BEGIN
            DECLARE @Sql NVARCHAR(MAX) = 'INSERT INTO MKFoods.dbo.' + QUOTENAME(@TableName) + ' (' + SUBSTRING(@Columns, 3, LEN(@Columns)) + ') SELECT ' + SUBSTRING(@Columns, 3, LEN(@Columns)) + ' FROM TMS_2026.dbo.' + QUOTENAME(@TableName);
            PRINT 'Copying ' + @TableName + '...';
            EXEC sp_executesql @Sql;
        END
    END
    ELSE
    BEGIN
        PRINT 'Skipping ' + @TableName + ' (not found in both databases).';
    END

    FETCH NEXT FROM table_cursor INTO @TableName;
END

CLOSE table_cursor;
DEALLOCATE table_cursor;

-- Handle CL_Drs_Detail_Part separately
IF (OBJECT_ID('TMS_2026.dbo.CL_Drs_Detail_Part') IS NOT NULL AND OBJECT_ID('MKFoods.dbo.CL_Drs_Detail_Part') IS NOT NULL)
BEGIN
    PRINT 'Copying CL_Drs_Detail_Part...';
    DECLARE @ColumnsDP NVARCHAR(MAX) = '';
    SELECT @ColumnsDP = COALESCE(@ColumnsDP + ', ', '') + QUOTENAME(COLUMN_NAME)
    FROM MKFoods.INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'CL_Drs_Detail_Part'
      AND COLUMNPROPERTY(OBJECT_ID('CL_Drs_Detail_Part'), COLUMN_NAME, 'IsIdentity') = 0
      AND COLUMN_NAME IN (SELECT COLUMN_NAME FROM TMS_2026.INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CL_Drs_Detail_Part');

    IF (@ColumnsDP != '')
    BEGIN
        DECLARE @SqlDP NVARCHAR(MAX) = 'INSERT INTO MKFoods.dbo.CL_Drs_Detail_Part (' + SUBSTRING(@ColumnsDP, 3, LEN(@ColumnsDP)) + ') SELECT ' + SUBSTRING(@ColumnsDP, 3, LEN(@ColumnsDP)) + ' FROM TMS_2026.dbo.CL_Drs_Detail_Part';
        EXEC sp_executesql @SqlDP;
    END
END

PRINT 'Enabling check constraints in MKFoods...';
EXEC sp_MSforeachtable 'ALTER TABLE ? WITH CHECK CHECK CONSTRAINT ALL'
PRINT 'Check constraints enabled.';

PRINT 'Data Migration successful from TMS_2026 to MKFoods.';
GO
