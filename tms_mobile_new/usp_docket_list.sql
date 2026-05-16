CREATE OR ALTER PROCEDURE [dbo].[Usp_Drs_GetDocketListForMobileUpdate] 
    @DrsId BIGINT, 
    @LocationId INT, 
    @CompanyId INT 
AS 
BEGIN 
    SET NOCOUNT ON; 

    SELECT TOP 1 D.DrsId, D.DrsNo, D.DrsDate, D.VehicleNo, D.FirstDriverName 
    FROM CL_Drs_Header D 
    WHERE D.DrsId = @DrsId; 

    SELECT 
        DD.DocketId, 
        D.DocketNo, 
        D.DocketDate, 
        DT.ConsigneeName, 
        DT.ConsignorName, 
        ISNULL(DD.ArrivedPackages, 0) AS PendingPackages, 
        ISNULL(DD.UpdateSource, '') AS UpdateSource, 
        ISNULL(DD.IsDelivered, 0) AS IsChecked, 
        ISNULL(DD.Remark, '') AS Remark, 
        ISNULL(DD.DeliveryPersonName, '') AS DeliveryPersonName,
        ISNULL(DD.DeliveryPersonName, '') AS PersonName,
        ISNULL(DD.IsRTO, 0) AS IsRto,
        ISNULL(DD.PartDeliveryReasonId, 0) AS PartDeliveryReasonId,
        ISNULL(DD.UndeliveredReasonId, 0) AS UndeliveredReasonId,
        ISNULL(DD.LateDeliveryReasonId, 0) AS LateDeliveryReasonId,
        CASE 
            WHEN ISNULL(DD.UndeliveredReasonId, 0) > 0 THEN '2'
            WHEN ISNULL(DD.PartDeliveryReasonId, 0) > 0 THEN '1'
            WHEN ISNULL(DD.IsDelivered, 0) = 1 THEN '0'
            ELSE NULL 
        END AS Status,
        ISNULL(D.ActualWeight, 0) AS ActualWeight,
        ISNULL(D.ChargeWeight, 0) AS ChargeWeight,
        ISNULL(D.ActualWeight, 0) AS Weight,
        ISNULL(C.Freight, 0) AS AllocatedFreight,
        (SELECT ISNULL(ChargeAmount, 0) FROM CL_Docket_Charge_Detail 
         WHERE DocketId = D.DocketId AND ChargeCode = 64) AS AllocatedBrokerage,
        ISNULL(DD.AmountCollected, 0) AS KartAmount
    FROM CL_Drs_Detail DD 
    INNER JOIN CL_Docket D ON DD.DocketId = D.DocketId 
    LEFT JOIN CL_Docket_Detail DT ON D.DocketId = DT.DocketId 
    LEFT JOIN CL_Docket_Charge C ON D.DocketId = C.DocketId
    WHERE DD.DrsId = @DrsId and DD.UpdateSource='MOBILE APP'
END
