-- Add missing columns to CL_Drs_Detail
ALTER TABLE CL_Drs_Detail
ADD PartDeliveryReasonId INT NULL,
    UndeliveredReasonId INT NULL;

-- Add missing columns to CL_Docket_Summary
ALTER TABLE CL_Docket_Summary
ADD PartDeliveryReasonId INT NULL,
    UndeliveredReasonId INT NULL;
