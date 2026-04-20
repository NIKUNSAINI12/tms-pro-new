-- 1. Add Pending Amount to CL_Drs_Detail
IF COL_LENGTH('CL_Drs_Detail', 'PendingAmount') IS NULL
BEGIN
    ALTER TABLE CL_Drs_Detail ADD PendingAmount NUMERIC(18,2) NULL;
END
GO

-- 2. Add Driver & Vehicle Details to CL_Drs_Detail_Part (History Table for deliveries)
IF COL_LENGTH('CL_Drs_Detail_Part', 'DriverName') IS NULL
BEGIN
    ALTER TABLE CL_Drs_Detail_Part ADD DriverName VARCHAR(100) NULL, DriverPhone VARCHAR(20) NULL, VehicleNo VARCHAR(50) NULL;
END
GO
