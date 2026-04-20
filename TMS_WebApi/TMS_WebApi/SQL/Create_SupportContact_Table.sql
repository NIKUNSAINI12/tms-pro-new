CREATE TABLE SupportContact (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CompanyId TINYINT NULL, -- Filter by company
    SupportName VARCHAR(100),
    PhoneNumber VARCHAR(20) NOT NULL,
    IsActive BIT DEFAULT 1,
    UpdatedAt DATETIME DEFAULT GETDATE()
);
GO

-- Insert default support numbers
INSERT INTO SupportContact (SupportName, PhoneNumber, CompanyId) VALUES ('Global Support', '+919999999999', NULL);
GO

CREATE PROCEDURE USP_GetSupportContact
    @CompanyId TINYINT = NULL
AS
BEGIN
    /*
      Priority:
      1. Specific Company match
      2. Global fallback (CompanyId IS NULL)
    */
    SELECT TOP 1 PhoneNumber, SupportName 
    FROM SupportContact 
    WHERE IsActive = 1 
      AND (CompanyId = @CompanyId OR CompanyId IS NULL)
    ORDER BY 
        CASE WHEN CompanyId = @CompanyId THEN 0 ELSE 1 END,
        Id DESC;
END;
GO
