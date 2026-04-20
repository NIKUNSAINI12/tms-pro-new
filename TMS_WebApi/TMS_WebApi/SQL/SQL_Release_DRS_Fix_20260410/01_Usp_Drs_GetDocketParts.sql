USE [MKFoods]
GO

CREATE OR ALTER PROCEDURE [dbo].[Usp_Drs_GetDocketParts]
    @DocketId BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TotalFreight DECIMAL(18,2) = 0;
    DECLARE @TotalBrokerage DECIMAL(18,2) = 0;

    -- Fetch charges
    SELECT @TotalFreight = ISNULL(Freight, 0) FROM CL_Docket_Charge WHERE DocketId = @DocketId;
    SELECT @TotalBrokerage = ISNULL(ChargeAmount, 0) FROM CL_Docket_Charge_Detail WHERE DocketId = @DocketId AND ChargeCode = 64;

    SELECT 
        p.InvoiceId, 
        p.PartId, 
        p.PartName, 
        p.Quantity AS TotalQty, 
        ISNULL(del.DeliveredSoFar, 0) AS DeliveredSoFar, 
        p.Quantity - ISNULL(del.DeliveredSoFar, 0) AS RemainingQty, 
        CASE WHEN p.Quantity - ISNULL(del.DeliveredSoFar, 0) <= 0 THEN 1 ELSE 0 END AS IsFullyDelivered, 
        ISNULL(p.PartAmount, 0) AS PartAmount, 
        ISNULL(p.IsCod, 0) AS IsCod,
        @TotalFreight AS DktFreight,
        @TotalBrokerage AS DktBrokerage
    FROM dbo.CL_Docket_Invoice_Part p 
    OUTER APPLY (
        SELECT SUM(dp.DeliveredQty) AS DeliveredSoFar 
        FROM dbo.CL_Drs_Detail_Part dp 
        WHERE dp.DocketId = p.DocketId 
        AND dp.InvoiceId = p.InvoiceId 
        AND dp.PartId = p.PartId
    ) del 
    WHERE p.DocketId = @DocketId 
    ORDER BY p.InvoiceId, p.PartId;
END;
GO
