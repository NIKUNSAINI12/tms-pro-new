-- Apply this to CL_Drs_Collection_History ONLY
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('CL_Drs_Collection_History') AND name = 'FreightAllocated')
    ALTER TABLE CL_Drs_Collection_History ADD FreightAllocated DECIMAL(18,2) DEFAULT 0;
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('CL_Drs_Collection_History') AND name = 'BrokerageAllocated')
    ALTER TABLE CL_Drs_Collection_History ADD BrokerageAllocated DECIMAL(18,2) DEFAULT 0;
GO
