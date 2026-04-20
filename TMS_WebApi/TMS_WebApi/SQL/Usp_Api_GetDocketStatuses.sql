USE [TMS_2026]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/*
  Usp_Api_GetDocketStatuses
  Returns all active docket statuses from CL_Master_General for CodeTypeId = 77.
  Used by the React Native mobile app to populate the status dropdown dynamically.
*/
CREATE OR ALTER PROCEDURE [dbo].[Usp_Api_GetDocketStatuses]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        CodeId,
        CodeDescription AS CodeDesc
    FROM CL_Master_General
    WHERE CodeTypeId = 77
    ORDER BY CodeId;
END;
GO
