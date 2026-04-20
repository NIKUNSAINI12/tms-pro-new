-- Add missing columns to CL_Docket_Summary
ALTER TABLE CL_Docket_Summary
ADD PartDeliveryReasonId INT NULL,
    UndeliveredReasonId INT NULL;
