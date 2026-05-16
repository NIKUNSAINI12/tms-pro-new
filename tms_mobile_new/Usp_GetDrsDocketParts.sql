-- Production SP: Auto-finds Active DRS and handles History persistence
-- Optimized for No-Rebuild scenarios

CREATE OR ALTER PROCEDURE [dbo].[Usp_GetDrsDocketParts]
    @DocketId BIGINT,
    @DrsId BIGINT = 0
AS
BEGIN
    -- If @DrsId is 0, find the most recent DRS for this docket automatically
    IF ISNULL(@DrsId, 0) = 0
    BEGIN
        SELECT TOP 1 @DrsId = DD.DrsId 
        FROM CL_Drs_Detail DD
        INNER JOIN CL_Drs_Header DH ON DD.DrsId = DH.DrsId
        WHERE DD.DocketId = @DocketId 
        ORDER BY DH.DrsDate DESC, DD.DrsId DESC;
    END

    SELECT 
        p.InvoiceId,
        p.PartId,
        p.PartName,
        p.Quantity                                                               AS TotalQty,
        ISNULL(p.DeliveredQty, 0)                                                AS DeliveredSoFar,
        -- HIJACK: Using TotalDktPkgs for history persistence to avoid C# rebuild issues
        ISNULL((SELECT SUM(DeliveredQty) FROM CL_Drs_Collection_History 
                WHERE DocketId = p.DocketId AND DrsId = @DrsId), 0)              AS TotalDktPkgs,
        (p.Quantity - ISNULL(p.DeliveredQty, 0))                                 AS RemainingQty,
        ISNULL(p.PartAmount, 0)                                                  AS PartAmount,
        p.IsCod,
        CASE WHEN (p.Quantity - ISNULL(p.DeliveredQty, 0)) = 0 THEN 1 ELSE 0 END AS IsFullyDelivered,
        ISNULL(c.Freight, 0)                                                     AS DktFreight,
        ISNULL((SELECT SUM(ChargeAmount) FROM CL_Docket_Charge_Detail 
                WHERE DocketId = p.DocketId AND ChargeCode = 64), 0)             AS DktBrokerage,
        0                                                                        AS DeliveringQty,
        0                                                                        AS CollectedAmount
    FROM CL_Docket_Invoice_Part p
    LEFT JOIN CL_Docket_Charge c ON c.DocketId = p.DocketId
    WHERE p.DocketId = @DocketId;
END;
