--Altered BY : ruchi Patel - on 12 jan 2019 - Added condition : paid bill is compulsory for LS    
--Altered By : Ruchi Patel Added IsDaccUpdated flag    
--EXEC Usp_Drs_GetDocketList '01 Jan 2018','30 Jan 2019',0,0,0,0,'007210110,007210111',43,0,1,0 

CREATE PROCEDURE [dbo].[Usp_Drs_GetDocketList]  
    @FromDate DATE,  
    @ToDate DATE,  
    @PaybasId TINYINT,  
    @TransportModeId TINYINT,  
    @BusinessTypeId TINYINT,  
    @IsOda BIT,  
    @DocketNos VARCHAR(MAX),  
    @LocationId SMALLINT,  
    @VendorId SMALLINT,  
    @CompanyId TINYINT,  
    @IsDeliveryThroughSameVehicle BIT  
AS  
  
--DECLARE @FromDate DATE ,    
--   @ToDate DATE ,    
--   @PaybasId TINYINT ,    
--   @TransportModeId TINYINT ,    
--   @BusinessTypeId TINYINT ,    
--   @IsOda BIT ,    
--   @DocketNos VARCHAR(MAX) ,    
--   @LocationId SMALLINT ,    
--   @VendorId SMALLINT ,    
--   @CompanyId TINYINT ,    
--   @IsDeliveryThroughSameVehicle BIT     
  
--   set  @FromDate ='01 apr 2020'    
--   Set @ToDate ='23 may 2020'    
--   set @PaybasId =0    
--   set @TransportModeId =0    
--   set @BusinessTypeId =0    
--   set  @IsOda =0    
--   set @DocketNos=''    
--   set @LocationId =5    
--   set @VendorId =0    
--   set @CompanyId =1    
--   set @IsDeliveryThroughSameVehicle =0    
  
BEGIN  
  
    SET NOCOUNT ON;  
  
    DECLARE @IsPaidBillCompulsory BIT = 0;  
  
    SELECT @IsPaidBillCompulsory = CASE  
                                       WHEN RuleValue = 'Y' THEN  
                                           1  
                                       ELSE  
                                           0  
                                   END  
    FROM dbo.CL_Master_Rules  
    WHERE ModuleId = 1  
          AND RuleId = 69;  
  
    SELECT DISTINCT  
           CD.DocketId,  
           CD.CustomerReferenceNo AS DocketNo, -------------------RAj 
           CDD.ConsignorName,  
           CDD.ConsigneeName,  
           CDS.DocketSuffix,  
           CD.DocketDate,  
           CMLF.LocationCode AS FromLocationCode,  
           CMLT.LocationCode AS ToLocationCode,  
           --toCity.CityName AS ToCity,  
           CDD.ConsigneeCity AS ToCity,---Use the Consignee city value directly from the Order API (dynamic data), not from master
           CMGP.CodeDescription AS Paybas,  
           CD.Edd AS DeliveryDate,  
           CD.Packages AS BookedPackages,  
           CDS.ArrivalDate,  
           CDS.ArrivalPackages AS ArrivedPackages,  
           CDS.ArrivalPackages - CDS.DeliveredPackages AS Packages,  
           CD.ActualWeight AS BookedActualWeight,  
           CDS.ArrivalWeight AS ActualWeight,  
           CDD.IsMultiDelivery,  
           CDD.Remarks,  
           dbo.Ufn_VendorContract_GetDocketBasedContractRate(  
                                                                @VendorId,  
                                                                CD.PaybasId,  
                                                                CD.ToLocationId,  
                                                                CD.ToCityId,  
                                                                CD.TransportModeId,  
                                                                0,  
                                                                CD.ChargedWeight,  
                                                                CD.Packages,  
                                                                CDC.SubTotal,  
                                                                CDC.GrandTotal,  
                                                                CDC.Freight,  
                                                                ''  
                                                            ) AS KartAmount,  
           dbo.Ufn_VendorContract_GetDocketLabourBasedContractRate(  
                                                                      @VendorId,  
                                                                      CD.PaybasId,  
                                                                      CD.ToLocationId,  
                                                                      CD.ToCityId,  
                        CD.TransportModeId,  
                                                                      0,  
                                                                      CD.ServiceTypeId,  
                                                                      CD.ChargedWeight,  
                                                                      CD.ActualWeight  
                                                                  ) AS LabourAmount,  
           CDS.UnderDrs  
    FROM dbo.CL_Docket_Summary CDS  
        LEFT JOIN dbo.CL_Thc_Docket_Detail CTDD  
            ON CTDD.DocketId = CDS.DocketId  
               AND CTDD.DocketSuffix = CDS.DocketSuffix  
               AND CTDD.DeliveryProcessId = 1  
        LEFT JOIN dbo.CL_Thc_Header CTH  
            ON CTH.ThcId = CTDD.ThcId  
        CROSS APPLY  
    (  
        SELECT CD.DocketId,  
               CD.DocketNo, 
               CD.CustomerReferenceNo, -------------- 1May26 Raj
               CD.DocketDate,  
               CD.FromLocationId,  
               CD.ToLocationId,  
               CD.FromCityId,  
               CD.ToCityId,  
               CD.PaybasId,  
               CD.TransportModeId,  
               CD.BusinessTypeId,  
               CD.Edd,  
               CD.Packages,  
               CD.ActualWeight,  
               CD.ChargedWeight,  
               CD.IsCancel,  
               CD.CompanyId,  
               CD.ServiceTypeId  
        FROM dbo.CL_Docket CD  
        WHERE CD.DocketId = CDS.DocketId  
    ) CD  
        INNER JOIN dbo.CL_Docket_Detail CDD  
            ON CDD.DocketId = CDS.DocketId  
        INNER JOIN dbo.CL_Docket_Charge CDC  
            ON CDC.DocketId = CDS.DocketId  
        INNER JOIN dbo.CL_Master_City fromCity  
            ON CD.FromCityId = fromCity.CityId  
        INNER JOIN dbo.CL_Master_City toCity  
            ON CD.ToCityId = toCity.CityId  
        CROSS APPLY  
    (  
        SELECT CMLF.LocationCode  
        FROM dbo.CL_Master_Location CMLF  
        WHERE CMLF.LocationId = CD.FromLocationId  
    ) CMLF  
        CROSS APPLY  
    (  
        SELECT CMLT.LocationCode  
        FROM dbo.CL_Master_Location CMLT  
        WHERE CMLT.LocationId = CD.ToLocationId  
    ) CMLT  
        CROSS APPLY  
    (  
        SELECT CMGP.CodeDescription  
        FROM dbo.CL_Master_General CMGP  
        WHERE CMGP.CodeTypeId = 14  
              AND CMGP.CodeId = CD.PaybasId  
    ) CMGP  
        OUTER APPLY  
    (  
        SELECT COUNT(BillDetail.DocketId) BillMadeCount  
        FROM dbo.CL_CustomerBill_Detail BillDetail  
        WHERE CD.DocketId = BillDetail.DocketId  
              AND CD.PaybasId = 1  
    ) PaidBill  
    WHERE CD.ToLocationId = @LocationId  
          AND CDS.CurrentLocationId = @LocationId  
          AND  
          (  
              (  
                  (  
                      CD.DocketNo IN  
                      (  
                          SELECT Items FROM dbo.Split(@DocketNos, ',')  
                      )  
                      OR
                      CD.CustomerReferenceNo IN -------------- 1May26 Raj
                      (
                      SELECT Items FROM dbo.Split(@DocketNos, ',')
                      )
                      AND ISNULL(@DocketNos, '') != ''  
                  )  
                  AND ISNULL(@DocketNos, '') != ''  
              )  
              OR  
              (  
                  CD.DocketDate  
          BETWEEN @FromDate AND @ToDate  
                  AND ISNULL(@DocketNos, '') = ''  
              )  
          )  
          AND CDS.ArrivalPackages > 0  
          AND exists(
			  select 1 from CL_Docket D 
			  cross Apply
			  (
				  select P.DocketId, sum(P.Quantity) Quantity from CL_Docket_Invoice_Part P
				  Where P.DocketId = D.DocketId
				  Group by P.DocketId
			  )X
			outer apply
			(
				select DP.DocketId, sum(DP.DeliveredQty) DeliveredQty from CL_Drs_Detail_Part DP 
				Where DP.DocketId = CD.DocketId
				Group by DP.DocketId
			)Y
			Where D.DocketId = CD.DocketId and  isnull(Y.DeliveredQty,0) < isnull(X.Quantity,0) 
		  )
          AND CD.IsCancel = 0  
          AND CDS.UnderDrs = 0  
          AND CDS.IsDelivered = 0  
          --AND ( ( CDS.IsDaccUpdated = 1    
          --        AND CDD.IsDacc = 1    
          --      )    
          --      OR ( CDS.IsDaccUpdated = 0    
          --           AND CDD.IsDacc = 0    
          --         )    
          --    )    
          AND  
          (  
              ISNULL(CDS.IsAvailableForDRS, 0) = 1  
              OR  
              (  
                  (  
                      CTH.IsCancel = 0  
                      AND CTH.ThcId IS NOT NULL  
                  )  
                  OR  
                  (  
                      CTH.ThcId IS NULL  
                      AND CDD.IsLocal = 1  
                  )  
              )  
          )  
          AND  
          (  
              (  
                  CD.TransportModeId = @TransportModeId  
                  AND ISNULL(@TransportModeId, 0) != 0  
              )  
              OR ISNULL(@TransportModeId, 0) = 0  
          )  
          AND  
          (  
              (  
                  CD.PaybasId = @PaybasId  
                  AND @PaybasId != 0  
              )  
              OR @PaybasId = 0  
          )  
          AND  
          (  
              (  
                  CD.BusinessTypeId = @BusinessTypeId  
                  AND @BusinessTypeId != 0  
              )  
              OR @BusinessTypeId = 0  
          )  
          AND CDS.IsHold = 0  
          --AND CDD.IsOda = @IsOda    
          --AND ISNULL(CDD.IsDeliveryThroughSameVehicle,0) = @IsDeliveryThroughSameVehicle    
          AND CD.CompanyId = @CompanyId  
    --AND ( ( PaidBill.BillMadeCount > 0    
    --        AND @IsPaidBillCompulsory = 1    
    --        AND CD.PaybasId = 1    
    --      )    
    --      OR ( @IsPaidBillCompulsory = 1    
    --           AND CD.PaybasId != 1    
    --         )    
    --      OR ( @IsPaidBillCompulsory = 1    
    --           AND CDS.IsTransfered = 1    
    --         )    
    --      OR @IsPaidBillCompulsory = 0    
    --    )    
    --AND (    
    --     (@VendorId != 0 AND [dbo].GetVendorOnLoadingSheet(CD.DocketNo) = @VendorId)    
    --  OR @VendorId = 0    
    --)    
  
    ORDER BY CD.CustomerReferenceNo ;  -------------- 1May26 Raj
    SET NOCOUNT OFF;  
  
END;  
  




--USE [MKFoods]
--GO
--/****** Object:  StoredProcedure [dbo].[Usp_Drs_GetDocketList]    Script Date: 05/01/2026 06:00:35 PM ******/
--SET ANSI_NULLS ON
--GO
--SET QUOTED_IDENTIFIER ON
--GO
----Altered BY : ruchi Patel - on 12 jan 2019 - Added condition : paid bill is compulsory for LS    
----Altered By : Ruchi Patel Added IsDaccUpdated flag    
----EXEC Usp_Drs_GetDocketList '01 Jan 2018','30 Jan 2019',0,0,0,0,'007210110,007210111',43,0,1,0    
--ALTER PROCEDURE [dbo].[Usp_Drs_GetDocketList]  
--    @FromDate DATE,  
--    @ToDate DATE,  
--    @PaybasId TINYINT,  
--    @TransportModeId TINYINT,  
--    @BusinessTypeId TINYINT,  
--    @IsOda BIT,  
--    @DocketNos VARCHAR(MAX),  
--    @LocationId SMALLINT,  
--    @VendorId SMALLINT,  
--    @CompanyId TINYINT,  
--    @IsDeliveryThroughSameVehicle BIT  
--AS  
  
----DECLARE @FromDate DATE ,    
----   @ToDate DATE ,    
----   @PaybasId TINYINT ,    
----   @TransportModeId TINYINT ,    
----   @BusinessTypeId TINYINT ,    
----   @IsOda BIT ,    
----   @DocketNos VARCHAR(MAX) ,    
----   @LocationId SMALLINT ,    
----   @VendorId SMALLINT ,    
----   @CompanyId TINYINT ,    
----   @IsDeliveryThroughSameVehicle BIT     
  
----   set  @FromDate ='01 apr 2020'    
----   Set @ToDate ='23 may 2020'    
----   set @PaybasId =0    
----   set @TransportModeId =0    
----   set @BusinessTypeId =0    
----   set  @IsOda =0    
----   set @DocketNos=''    
----   set @LocationId =5    
----   set @VendorId =0    
----   set @CompanyId =1    
----   set @IsDeliveryThroughSameVehicle =0    
  
--BEGIN  
  
--    SET NOCOUNT ON;  
  
--    DECLARE @IsPaidBillCompulsory BIT = 0;  
  
--    SELECT @IsPaidBillCompulsory = CASE  
--                                       WHEN RuleValue = 'Y' THEN  
--                                           1  
--                                       ELSE  
--                                           0  
--                                   END  
--    FROM dbo.CL_Master_Rules  
--    WHERE ModuleId = 1  
--          AND RuleId = 69;  
  
--    SELECT DISTINCT  
--           CD.DocketId,  
--           CD.DocketNo,  
--           CDD.ConsignorName,  
--           CDD.ConsigneeName,  
--           CDS.DocketSuffix,  
--           CD.DocketDate,  
--           CMLF.LocationCode AS FromLocationCode,  
--           CMLT.LocationCode AS ToLocationCode,  
--           toCity.CityName AS ToCity,  
--           CMGP.CodeDescription AS Paybas,  
--           CD.Edd AS DeliveryDate,  
--           CD.Packages AS BookedPackages,  
--           CDS.ArrivalDate,  
--           CDS.ArrivalPackages AS ArrivedPackages,  
--           CDS.ArrivalPackages - CDS.DeliveredPackages AS Packages,  
--           CD.ActualWeight AS BookedActualWeight,  
--           CDS.ArrivalWeight AS ActualWeight,  
--           CDD.IsMultiDelivery,  
--           CDD.Remarks,  
--           dbo.Ufn_VendorContract_GetDocketBasedContractRate(  
--                                                                @VendorId,  
--                                                                CD.PaybasId,  
--                                                                CD.ToLocationId,  
--                                                                CD.ToCityId,  
--                                                                CD.TransportModeId,  
--                                                                0,  
--                                                                CD.ChargedWeight,  
--                                                                CD.Packages,  
--                                                                CDC.SubTotal,  
--                                                                CDC.GrandTotal,  
--                                                                CDC.Freight,  
--                                                                ''  
--                                                            ) AS KartAmount,  
--           dbo.Ufn_VendorContract_GetDocketLabourBasedContractRate(  
--                                                                      @VendorId,  
--                                                                      CD.PaybasId,  
--                                                                      CD.ToLocationId,  
--                                                                      CD.ToCityId,  
--                        CD.TransportModeId,  
--                                                                      0,  
--                                                                      CD.ServiceTypeId,  
--                                                                      CD.ChargedWeight,  
--                                                                      CD.ActualWeight  
--                                                                  ) AS LabourAmount,  
--           CDS.UnderDrs  
--    FROM dbo.CL_Docket_Summary CDS  
--        LEFT JOIN dbo.CL_Thc_Docket_Detail CTDD  
--            ON CTDD.DocketId = CDS.DocketId  
--               AND CTDD.DocketSuffix = CDS.DocketSuffix  
--               AND CTDD.DeliveryProcessId = 1  
--        LEFT JOIN dbo.CL_Thc_Header CTH  
--            ON CTH.ThcId = CTDD.ThcId  
--        CROSS APPLY  
--    (  
--        SELECT CD.DocketId,  
--               CD.DocketNo,  
--               CD.DocketDate,  
--               CD.FromLocationId,  
--               CD.ToLocationId,  
--               CD.FromCityId,  
--               CD.ToCityId,  
--               CD.PaybasId,  
--               CD.TransportModeId,  
--               CD.BusinessTypeId,  
--               CD.Edd,  
--               CD.Packages,  
--               CD.ActualWeight,  
--               CD.ChargedWeight,  
--               CD.IsCancel,  
--               CD.CompanyId,  
--               CD.ServiceTypeId  
--        FROM dbo.CL_Docket CD  
--        WHERE CD.DocketId = CDS.DocketId  
--    ) CD  
--        INNER JOIN dbo.CL_Docket_Detail CDD  
--            ON CDD.DocketId = CDS.DocketId  
--        INNER JOIN dbo.CL_Docket_Charge CDC  
--            ON CDC.DocketId = CDS.DocketId  
--        INNER JOIN dbo.CL_Master_City fromCity  
--            ON CD.FromCityId = fromCity.CityId  
--        INNER JOIN dbo.CL_Master_City toCity  
--            ON CD.ToCityId = toCity.CityId  
--        CROSS APPLY  
--    (  
--        SELECT CMLF.LocationCode  
--        FROM dbo.CL_Master_Location CMLF  
--        WHERE CMLF.LocationId = CD.FromLocationId  
--    ) CMLF  
--        CROSS APPLY  
--    (  
--        SELECT CMLT.LocationCode  
--        FROM dbo.CL_Master_Location CMLT  
--        WHERE CMLT.LocationId = CD.ToLocationId  
--    ) CMLT  
--        CROSS APPLY  
--    (  
--        SELECT CMGP.CodeDescription  
--        FROM dbo.CL_Master_General CMGP  
--        WHERE CMGP.CodeTypeId = 14  
--              AND CMGP.CodeId = CD.PaybasId  
--    ) CMGP  
--        OUTER APPLY  
--    (  
--        SELECT COUNT(BillDetail.DocketId) BillMadeCount  
--        FROM dbo.CL_CustomerBill_Detail BillDetail  
--        WHERE CD.DocketId = BillDetail.DocketId  
--              AND CD.PaybasId = 1  
--    ) PaidBill  
--    WHERE CD.ToLocationId = @LocationId  
--          AND CDS.CurrentLocationId = @LocationId  
--          AND  
--          (  
--              (  
--                  (  
--                      CD.DocketNo IN  
--                      (  
--                          SELECT Items FROM dbo.Split(@DocketNos, ',')  
--                      )  
--                      AND ISNULL(@DocketNos, '') != ''  
--                  )  
--                  AND ISNULL(@DocketNos, '') != ''  
--              )  
--              OR  
--              (  
--                  CD.DocketDate  
--          BETWEEN @FromDate AND @ToDate  
--                  AND ISNULL(@DocketNos, '') = ''  
--              )  
--          )  
--          AND CDS.ArrivalPackages > 0  
--          AND exists(
--			  select 1 from CL_Docket D 
--			  cross Apply
--			  (
--				  select P.DocketId, sum(P.Quantity) Quantity from CL_Docket_Invoice_Part P
--				  Where P.DocketId = D.DocketId
--				  Group by P.DocketId
--			  )X
--			outer apply
--			(
--				select DP.DocketId, sum(DP.DeliveredQty) DeliveredQty from CL_Drs_Detail_Part DP 
--				Where DP.DocketId = CD.DocketId
--				Group by DP.DocketId
--			)Y
--			Where D.DocketId = CD.DocketId and  isnull(Y.DeliveredQty,0) < isnull(X.Quantity,0) 
--		  )
--          AND CD.IsCancel = 0  
--          AND CDS.UnderDrs = 0  
--          AND CDS.IsDelivered = 0  
--          --AND ( ( CDS.IsDaccUpdated = 1    
--          --        AND CDD.IsDacc = 1    
--          --      )    
--          --      OR ( CDS.IsDaccUpdated = 0    
--          --           AND CDD.IsDacc = 0    
--          --         )    
--          --    )    
--          AND  
--          (  
--              ISNULL(CDS.IsAvailableForDRS, 0) = 1  
--              OR  
--              (  
--                  (  
--                      CTH.IsCancel = 0  
--                      AND CTH.ThcId IS NOT NULL  
--                  )  
--                  OR  
--                  (  
--                      CTH.ThcId IS NULL  
--                      AND CDD.IsLocal = 1  
--                  )  
--              )  
--          )  
--          AND  
--          (  
--              (  
--                  CD.TransportModeId = @TransportModeId  
--                  AND ISNULL(@TransportModeId, 0) != 0  
--              )  
--              OR ISNULL(@TransportModeId, 0) = 0  
--          )  
--          AND  
--          (  
--              (  
--                  CD.PaybasId = @PaybasId  
--                  AND @PaybasId != 0  
--              )  
--              OR @PaybasId = 0  
--          )  
--          AND  
--          (  
--              (  
--                  CD.BusinessTypeId = @BusinessTypeId  
--                  AND @BusinessTypeId != 0  
--              )  
--              OR @BusinessTypeId = 0  
--          )  
--          AND CDS.IsHold = 0  
--          --AND CDD.IsOda = @IsOda    
--          --AND ISNULL(CDD.IsDeliveryThroughSameVehicle,0) = @IsDeliveryThroughSameVehicle    
--          AND CD.CompanyId = @CompanyId  
--    --AND ( ( PaidBill.BillMadeCount > 0    
--    --        AND @IsPaidBillCompulsory = 1    
--    --        AND CD.PaybasId = 1    
--    --      )    
--    --      OR ( @IsPaidBillCompulsory = 1    
--    --           AND CD.PaybasId != 1    
--    --         )    
--    --      OR ( @IsPaidBillCompulsory = 1    
--    --           AND CDS.IsTransfered = 1    
--    --         )    
--    --      OR @IsPaidBillCompulsory = 0    
--    --    )    
--    --AND (    
--    --     (@VendorId != 0 AND [dbo].GetVendorOnLoadingSheet(CD.DocketNo) = @VendorId)    
--    --  OR @VendorId = 0    
--    --)    
  
--    ORDER BY CD.DocketNo ;  
--    SET NOCOUNT OFF;  
  
--END;  
  
--ALTER PROCEDURE [dbo].[Usp_Drs_GetDocketList]  
--    @FromDate DATE,  
--    @ToDate DATE,  
--    @PaybasId TINYINT,  
--    @TransportModeId TINYINT,  
--    @BusinessTypeId TINYINT,  
--    @IsOda BIT,  
--    @DocketNos VARCHAR(MAX),  
--    @LocationId SMALLINT,  
--    @VendorId SMALLINT,  
--    @CompanyId TINYINT,  
--    @IsDeliveryThroughSameVehicle BIT  
--AS  
  
----DECLARE @FromDate DATE ,    
----   @ToDate DATE ,    
----   @PaybasId TINYINT ,    
----   @TransportModeId TINYINT ,    
----   @BusinessTypeId TINYINT ,    
----   @IsOda BIT ,    
----   @DocketNos VARCHAR(MAX) ,    
----   @LocationId SMALLINT ,    
----   @VendorId SMALLINT ,    
----   @CompanyId TINYINT ,    
----   @IsDeliveryThroughSameVehicle BIT     
  
----   set  @FromDate ='01 apr 2020'    
----   Set @ToDate ='23 may 2020'    
----   set @PaybasId =0    
----   set @TransportModeId =0    
----   set @BusinessTypeId =0    
----   set  @IsOda =0    
----   set @DocketNos=''    
----   set @LocationId =5    
----   set @VendorId =0    
----   set @CompanyId =1    
----   set @IsDeliveryThroughSameVehicle =0    
  
--BEGIN  
  
--    SET NOCOUNT ON;  
  
--    DECLARE @IsPaidBillCompulsory BIT = 0;  
  
--    SELECT @IsPaidBillCompulsory = CASE  
--                                       WHEN RuleValue = 'Y' THEN  
--                                           1  
--                                       ELSE  
--                                           0  
--                                   END  
--    FROM dbo.CL_Master_Rules  
--    WHERE ModuleId = 1  
--          AND RuleId = 69;  
  
--    SELECT DISTINCT  
--           CD.DocketId,  
--           CD.DocketNo,  
--           CDD.ConsignorName,  
--           CDD.ConsigneeName,  
--           CDS.DocketSuffix,  
--           CD.DocketDate,  
--           CMLF.LocationCode AS FromLocationCode,  
--           CMLT.LocationCode AS ToLocationCode,  
--           toCity.CityName AS ToCity,  
--           CMGP.CodeDescription AS Paybas,  
--           CD.Edd AS DeliveryDate,  
--           CD.Packages AS BookedPackages,  
--           CDS.ArrivalDate,  
--           CDS.ArrivalPackages AS ArrivedPackages,  
--           CDS.ArrivalPackages - CDS.DeliveredPackages AS Packages,  
--           CD.ActualWeight AS BookedActualWeight,  
--           CDS.ArrivalWeight AS ActualWeight,  
--           CDD.IsMultiDelivery,  
--           CDD.Remarks,  
--           dbo.Ufn_VendorContract_GetDocketBasedContractRate(  
--                                                                @VendorId,  
--                                                                CD.PaybasId,  
--                                                                CD.ToLocationId,  
--                                                                CD.ToCityId,  
--                                                                CD.TransportModeId,  
--                                                                0,  
--                                                                CD.ChargedWeight,  
--                                                                CD.Packages,  
--                                                                CDC.SubTotal,  
--                                                                CDC.GrandTotal,  
--                                                                CDC.Freight,  
--                                                                ''  
--                                                            ) AS KartAmount,  
--           dbo.Ufn_VendorContract_GetDocketLabourBasedContractRate(  
--                                                                      @VendorId,  
--                                                                      CD.PaybasId,  
--                                                                      CD.ToLocationId,  
--                                                                      CD.ToCityId,  
--                        CD.TransportModeId,  
--                                                                      0,  
--                                                                      CD.ServiceTypeId,  
--                                                                      CD.ChargedWeight,  
--                                                                      CD.ActualWeight  
--                                                                  ) AS LabourAmount,  
--           CDS.UnderDrs  
--    FROM dbo.CL_Docket_Summary CDS  
--        LEFT JOIN dbo.CL_Thc_Docket_Detail CTDD  
--            ON CTDD.DocketId = CDS.DocketId  
--               AND CTDD.DocketSuffix = CDS.DocketSuffix  
--               AND CTDD.DeliveryProcessId = 1  
--        LEFT JOIN dbo.CL_Thc_Header CTH  
--            ON CTH.ThcId = CTDD.ThcId  
--        CROSS APPLY  
--    (  
--        SELECT CD.DocketId,  
--               CD.DocketNo,  
--               CD.DocketDate,  
--               CD.FromLocationId,  
--               CD.ToLocationId,  
--               CD.FromCityId,  
--               CD.ToCityId,  
--               CD.PaybasId,  
--               CD.TransportModeId,  
--               CD.BusinessTypeId,  
--               CD.Edd,  
--               CD.Packages,  
--               CD.ActualWeight,  
--               CD.ChargedWeight,  
--               CD.IsCancel,  
--               CD.CompanyId,  
--               CD.ServiceTypeId  
--        FROM dbo.CL_Docket CD  
--        WHERE CD.DocketId = CDS.DocketId  
--    ) CD  
--        INNER JOIN dbo.CL_Docket_Detail CDD  
--            ON CDD.DocketId = CDS.DocketId  
--        INNER JOIN dbo.CL_Docket_Charge CDC  
--            ON CDC.DocketId = CDS.DocketId  
--        INNER JOIN dbo.CL_Master_City fromCity  
--            ON CD.FromCityId = fromCity.CityId  
--        INNER JOIN dbo.CL_Master_City toCity  
--            ON CD.ToCityId = toCity.CityId  
--        CROSS APPLY  
--    (  
--        SELECT CMLF.LocationCode  
--        FROM dbo.CL_Master_Location CMLF  
--        WHERE CMLF.LocationId = CD.FromLocationId  
--    ) CMLF  
--        CROSS APPLY  
--    (  
--        SELECT CMLT.LocationCode  
--        FROM dbo.CL_Master_Location CMLT  
--        WHERE CMLT.LocationId = CD.ToLocationId  
--    ) CMLT  
--        CROSS APPLY  
--    (  
--        SELECT CMGP.CodeDescription  
--        FROM dbo.CL_Master_General CMGP  
--        WHERE CMGP.CodeTypeId = 14  
--              AND CMGP.CodeId = CD.PaybasId  
--    ) CMGP  
--        OUTER APPLY  
--    (  
--        SELECT COUNT(BillDetail.DocketId) BillMadeCount  
--        FROM dbo.CL_CustomerBill_Detail BillDetail  
--        WHERE CD.DocketId = BillDetail.DocketId  
--              AND CD.PaybasId = 1  
--    ) PaidBill  
--    WHERE CD.ToLocationId = @LocationId  
--          AND CDS.CurrentLocationId = @LocationId  
--          AND  
--          (  
--              (  
--                  (  
--                      CD.DocketNo IN  
--                      (  
--                          SELECT Items FROM dbo.Split(@DocketNos, ',')  
--                      )  
--                      AND ISNULL(@DocketNos, '') != ''  
--                  )  
--                  AND ISNULL(@DocketNos, '') != ''  
--              )  
--              OR  
--              (  
--                  CD.DocketDate  
--          BETWEEN @FromDate AND @ToDate  
--                  AND ISNULL(@DocketNos, '') = ''  
--              )  
--          )  
--          AND CDS.ArrivalPackages > 0  
--          AND exists(
--			  select 1 from CL_Docket D 
--			  cross Apply
--			  (
--				  select P.DocketId, sum(P.Quantity) Quantity from CL_Docket_Invoice_Part P
--				  Where P.DocketId = D.DocketId
--				  Group by P.DocketId
--			  )X
--			outer apply
--			(
--				select DP.DocketId, sum(DP.DeliveredQty) DeliveredQty from CL_Drs_Detail_Part DP 
--				Where DP.DocketId = CD.DocketId
--				Group by DP.DocketId
--			)Y
--			Where D.DocketId = CD.DocketId and  isnull(Y.DeliveredQty,0) < isnull(X.Quantity,0) 
--		  )
--          AND CD.IsCancel = 0  
--          AND CDS.UnderDrs = 0  
--          AND CDS.IsDelivered = 0  
--          --AND ( ( CDS.IsDaccUpdated = 1    
--          --        AND CDD.IsDacc = 1    
--          --      )    
--          --      OR ( CDS.IsDaccUpdated = 0    
--          --           AND CDD.IsDacc = 0    
--          --         )    
--          --    )    
--          AND  
--          (  
--              ISNULL(CDS.IsAvailableForDRS, 0) = 1  
--              OR  
--              (  
--                  (  
--                      CTH.IsCancel = 0  
--                      AND CTH.ThcId IS NOT NULL  
--                  )  
--                  OR  
--                  (  
--                      CTH.ThcId IS NULL  
--                      AND CDD.IsLocal = 1  
--                  )  
--              )  
--          )  
--          AND  
--          (  
--              (  
--                  CD.TransportModeId = @TransportModeId  
--                  AND ISNULL(@TransportModeId, 0) != 0  
--              )  
--              OR ISNULL(@TransportModeId, 0) = 0  
--          )  
--          AND  
--          (  
--              (  
--                  CD.PaybasId = @PaybasId  
--                  AND @PaybasId != 0  
--              )  
--              OR @PaybasId = 0  
--          )  
--          AND  
--          (  
--              (  
--                  CD.BusinessTypeId = @BusinessTypeId  
--                  AND @BusinessTypeId != 0  
--              )  
--              OR @BusinessTypeId = 0  
--          )  
--          AND CDS.IsHold = 0  
--          --AND CDD.IsOda = @IsOda    
--          --AND ISNULL(CDD.IsDeliveryThroughSameVehicle,0) = @IsDeliveryThroughSameVehicle    
--          AND CD.CompanyId = @CompanyId  
--    --AND ( ( PaidBill.BillMadeCount > 0    
--    --        AND @IsPaidBillCompulsory = 1    
--    --        AND CD.PaybasId = 1    
--    --      )    
--    --      OR ( @IsPaidBillCompulsory = 1    
--    --           AND CD.PaybasId != 1    
--    --         )    
--    --      OR ( @IsPaidBillCompulsory = 1    
--    --           AND CDS.IsTransfered = 1    
--    --         )    
--    --      OR @IsPaidBillCompulsory = 0    
--    --    )    
--    --AND (    
--    --     (@VendorId != 0 AND [dbo].GetVendorOnLoadingSheet(CD.DocketNo) = @VendorId)    
--    --  OR @VendorId = 0    
--    --)    
  
--    ORDER BY CD.DocketNo ;  
--    SET NOCOUNT OFF;  
  
--END;  
  