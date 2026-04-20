USE [MKFoods]
GO

SET NOCOUNT ON;

PRINT 'Disabling constraints...';
ALTER TABLE dbo.CL_Drs_Detail NOCHECK CONSTRAINT ALL;

PRINT 'Truncating existing MKFoods data for CL_Drs_Detail to avoid duplicates if any...';
DELETE FROM dbo.CL_Drs_Detail;

PRINT 'Copying Data...';
DECLARE @Columns NVARCHAR(MAX) = '';
SELECT @Columns = COALESCE(@Columns + ', ', '') + QUOTENAME(COLUMN_NAME)
FROM MKFoods.INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'CL_Drs_Detail'
  -- Exclude computed column DeliveryDateTime
  AND COLUMN_NAME NOT IN ('DeliveryDateTime')
  AND COLUMN_NAME IN (SELECT COLUMN_NAME FROM TMS_2026.INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CL_Drs_Detail');

DECLARE @Sql NVARCHAR(MAX) = 'INSERT INTO MKFoods.dbo.CL_Drs_Detail (' + SUBSTRING(@Columns, 3, LEN(@Columns)) + ') SELECT ' + SUBSTRING(@Columns, 3, LEN(@Columns)) + ' FROM TMS_2026.dbo.CL_Drs_Detail';
EXEC sp_executesql @Sql;

PRINT 'Enabling constraints...';
ALTER TABLE dbo.CL_Drs_Detail WITH CHECK CHECK CONSTRAINT ALL;

PRINT 'Total items in CL_Drs_Detail:';
SELECT COUNT(*) FROM dbo.CL_Drs_Detail;
GO
