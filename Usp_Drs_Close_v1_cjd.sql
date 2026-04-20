create PROCEDURE [dbo].[Usp_Drs_Close_v1] @XmlDrsClose XML  
AS  
    BEGIN  
        BEGIN TRY  
            DECLARE @tblDrsHeader TABLE  
                (  
                  [DrsId] [BIGINT] ,  
                  [DrsNo] [VARCHAR](25) ,  
				  [VehicalId] [INT],
                  [EndKm] [INT] ,  
                  [IsUpdated] [BIT] ,  
                  [UpdateBy] [SMALLINT] ,  
                  [UpdateDate] [DATETIME] ,
				  [TotalOtherCharges] [DECIMAL](18,2) ,     -- ADD THIS LINE
                  [NetChargeAmount] [DECIMAL](18,2)         -- ADD THIS LINE
                );  
     
            DECLARE @tblDrsDetail TABLE  
                (  
                  [DrsId] [BIGINT] ,  
                  [DocketId] [BIGINT] ,  
                  [DocketSuffix] [VARCHAR](1) ,  
                  [IsDelivered] [BIT] ,  
                  [DeliveryDate] [DATE] ,  
                  [DeliveryTime] [TIME] ,  
                  [PendingPackages] [INT] ,  
                  [DeliveredPackages] [INT] ,  
                  [DeliveryPersonName] [NVARCHAR](50) ,  
                  [PartDeliveryReasonId] [TINYINT] ,  
                  [LateDeliveryReasonId] [TINYINT] ,  
                  [UndeliveredReasonId] [TINYINT] ,  
                  [Remark] [NVARCHAR](200) , 
				  
                  [DocketStatus] [NVARCHAR](500) ,
				   [IsRTO] [BIT]
                );  
     
            INSERT  INTO @tblDrsHeader  
                    ( DrsId ,  
                      DrsNo ,  
                      EndKm ,  
                      IsUpdated ,  
                      UpdateBy ,  
                      UpdateDate,
					  TotalOtherCharges ,       -- ADD THIS LINE
                      NetChargeAmount           -- ADD THIS LINE
                    )  
                    SELECT  D.DrsId ,  
                            D.DrsNo ,  
                            D.EndKm ,  
                            1 ,  
                            D.UpdateBy , 
					         
                            GETDATE() ,
							 D.TotalOtherCharges , 
                             D.NetChargeAmount
                    FROM    ( SELECT    t.value('DrsId[1]', 'bigint') AS DrsId ,  
                                        t.value('DrsNo[1]', 'VARCHAR(25)') AS DrsNo ,  
                                        t.value('EndKm[1]', 'int') AS EndKm ,  
                                        t.value('UpdateBy[1]', 'smallint') AS UpdateBy,
									    t.value('TotalOtherCharges[1]', 'decimal(18,2)') AS TotalOtherCharges ,   -- ADD THIS LINE

                                        t.value('NetChargeAmount[1]', 'decimal(18,2)') AS NetChargeAmount         -- ADD THIS LINE
                              FROM      @XmlDrsClose.nodes('DrsClose') AS x ( t )  
                            ) D;  
              
            INSERT  INTO @tblDrsDetail  
                    ( DrsId ,  
                      DocketId ,  
                      DocketSuffix ,  
                      IsDelivered ,  
                      DeliveryDate ,  
                      DeliveryTime ,  
                      PendingPackages ,  
                      DeliveredPackages ,  
                      DeliveryPersonName ,  
                      PartDeliveryReasonId ,  
                      LateDeliveryReasonId ,  
                      UndeliveredReasonId ,  
                      Remark , 
					  
                      DocketStatus,
					  IsRTO
					
                    )  
                    SELECT  ( SELECT    DrsId  
                              FROM      @tblDrsHeader  
                              WHERE     DrsId IS NOT NULL  
                            ) ,  
                            DD.DocketId ,  
                            DD.DocketSuffix ,  
                            CASE WHEN DD.PendingPackages = 0 THEN 1  
                                 ELSE 0  
                            END ,  
                            CONVERT(DATE, DeliveryDateTime) ,  
                            CONVERT(TIME, DeliveryDateTime) ,  
                            DD.PendingPackages ,  
                            DD.DeliveredPackages ,  
                            DD.PersonName ,  
                            DD.PartDeliveryReasonId ,  
                            DD.LateDeliveryReasonId ,  
                            DD.UndeliveredReasonId ,  
                            DD.Remark ,  
							
                            ' Via ' + ( SELECT  DrsNo  
                                        FROM    @tblDrsHeader  
                                        WHERE   DrsId IS NOT NULL  
                                      ) + ' on '  
                            + CASE WHEN DD.DeliveryDateTime IS NOT NULL  
                                   THEN CONVERT(VARCHAR, DD.DeliveryDateTime, 113)  
                                   ELSE CONVERT(VARCHAR, GETDATE(), 113)  
                              END + ' By ' + ISNULL(DD.PersonName,  
                                                    'Delivery Boy') ,
							   DD.IsRTO
                    FROM    ( SELECT    t.value('DocketId[1]', 'bigint') AS DocketId ,  
                                        t.value('DocketSuffix[1]',  
                                                'varchar(1)') AS DocketSuffix ,  
                                        t.value('IsDelivered[1]', 'bit') AS IsDelivered ,  
                                        t.value('DeliveryDateTime[1]',  
                                                'datetime') AS DeliveryDateTime ,  
                                        t.value('DeliveryTime[1]', 'time') AS DeliveryTime ,  
                                        t.value('PendingPackages[1]', 'int') AS PendingPackages ,  
                                        t.value('DeliveredPackages[1]', 'int') AS DeliveredPackages ,  
                                        t.value('PersonName[1]',  
                                                'nvarchar(50)') AS PersonName ,  
                                        t.value('PartDeliveryReasonId[1]',  
                                                'tinyint') AS PartDeliveryReasonId ,  
                                        t.value('LateDeliveryReasonId[1]',  
                                                'tinyint') AS LateDeliveryReasonId ,  
                                        t.value('UndeliveredReasonId[1]',  
                                                'tinyint') AS UndeliveredReasonId ,  
                                        t.value('Remark[1]', 'nvarchar(200)') AS Remark ,
										 t.value('IsRTO[1]', 'bit') AS IsRTO
                              FROM      @XmlDrsClose.nodes('DrsClose/DocketDetails/DrsDocket')  
                                        AS x ( t )  
                            ) DD;  

                      DECLARE @TotalDocketCount BIGINT;
            DECLARE @ClosedDocketCount BIGINT;
            DECLARE @DrsId BIGINT;
  


            UPDATE  CDD  
            SET     CDD.IsDelivered = CASE WHEN TDD.PendingPackages = 0 THEN 1  
                                           ELSE 0  
                                      END ,  
                    CDD.DeliveryDate = TDD.DeliveryDate ,  
                    CDD.DeliveryTime = TDD.DeliveryTime ,  
                    CDD.DeliveredPackages = TDD.DeliveredPackages ,  
                    CDD.DeliveryPersonName = TDD.DeliveryPersonName ,  
                    CDD.PartDeliveryReasonId = TDD.PartDeliveryReasonId ,  
                    CDD.LateDeliveryReasonId = TDD.LateDeliveryReasonId ,  
                    CDD.UndeliveredReasonId = TDD.UndeliveredReasonId ,  
                    CDD.Remark = TDD.Remark,
                    CDD.IsClosed = 1,  --added code
					CDD.IsRTO = TDD.IsRTO   --added code
            FROM    dbo.CL_Drs_Detail CDD  
                    INNER JOIN @tblDrsDetail TDD ON TDD.DrsId = CDD.DrsId  
                                                    AND TDD.DocketId = CDD.DocketId  
                                                    AND TDD.DocketSuffix = CDD.DocketSuffix;  
     
          
            SELECT TOP 1 @DrsId = DrsId
		    FROM @tblDrsHeader
            WHERE DrsId IS NOT NULL;


---added by shiv---
DECLARE @SQL NVARCHAR(MAX);
DECLARE @ChargeCodesFilter NVARCHAR(MAX) = NULL;

SELECT @ChargeCodesFilter = COALESCE(@ChargeCodesFilter + ',', '') + CAST(ChargeCode AS NVARCHAR(10))
FROM CL_Master_Charge
WHERE IsDrsRto = 1 AND IsCustomer = 1 and ChargeType=1
ORDER BY ChargeCode;

IF @ChargeCodesFilter IS NOT NULL AND @ChargeCodesFilter <> ''
BEGIN
    SET @SQL = '
    MERGE INTO dbo.CL_Drs_Charge_Detail AS Target
    USING (
        SELECT
            @DrsId AS DrsId,
            CDCD.ChargeCode,
            SUM(CDCD.ChargeAmount) AS ChargeAmount
        FROM 
            dbo.CL_Docket_Charge_Detail AS CDCD
        JOIN 
            dbo.CL_Drs_Detail AS CDD ON CDCD.DocketId = CDD.DocketId
        JOIN
            dbo.CL_Master_Charge AS MC ON CDCD.ChargeCode = MC.ChargeCode
        WHERE 
            CDD.DrsId = @DrsId
            AND MC.IsDrsRto = 1 
            AND MC.IsCustomer = 1
			and MC.ChargeType=1
            AND CDCD.ChargeCode IN (' + @ChargeCodesFilter + ')
        GROUP BY 
            CDCD.ChargeCode
        HAVING 
            SUM(CDCD.ChargeAmount) > 0
    ) AS Source ON Target.DrsId = Source.DrsId AND Target.ChargeCode = Source.ChargeCode
    WHEN MATCHED THEN
        UPDATE SET Target.ChargeAmount = Source.ChargeAmount
    WHEN NOT MATCHED THEN
        INSERT (DrsId, ChargeCode, ChargeAmount)
        VALUES (Source.DrsId, Source.ChargeCode, Source.ChargeAmount);'
    
    -- Execute the dynamic SQL
    EXEC sp_executesql @SQL, N'@DrsId BIGINT', @DrsId;
END
            
            SELECT @TotalDocketCount = COUNT(*) FROM CL_Drs_Detail WHERE DrsId = @DrsId;
            SELECT @ClosedDocketCount = COUNT(*) FROM CL_Drs_Detail WHERE DrsId = @DrsId AND IsClosed = 1;




            UPDATE  CDH  
            SET     CDH.EndKm = TDH.EndKm ,  
                    CDH.UpdateBy = TDH.UpdateBy ,   
                    CDH.UpdateDate = GETDATE() , 
                   -- CDH.IsUpdated = 1,
                    CDH.IsUpdated = CASE 
                                    WHEN @TotalDocketCount =@ClosedDocketCount Then 1
                                    ELSE 0
                                    END,
		   CDH.TotalOtherCharges = ISNULL(CDH.TotalOtherCharges, 0) + TDH.TotalOtherCharges,
		    CDH.NetChargeAmount = CDH.ContractAmount + (ISNULL(CDH.TotalOtherCharges, 0) + TDH.TotalOtherCharges)
        --CDH.NetChargeAmount = ISNULL(CDH.NetChargeAmount, 0) + TDH.NetChargeAmount  
				----added by shiv
            FROM    dbo.CL_Drs_Header CDH  
            INNER JOIN @tblDrsHeader TDH ON TDH.DrsId = CDH.DrsId  
            WHERE   TDH.DrsId IS NOT NULL;  
     
            
	INSERT INTO dbo.CL_Drs_Km_History (DrsId,StartKm, EndKm, EntryDate, EntryById)
	SELECT DrsId,'', EndKm, GETDATE(), UpdateBy 
	FROM @tblDrsHeader 
	WHERE DrsId = @DrsId;

            UPDATE  CDS  
            SET     CDS.IsDelivered = CASE WHEN TDD.PendingPackages = 0 THEN 1  
                                           ELSE 0  
                                      END ,  
                    CDS.DeliveredPackages = CDS.DeliveredPackages  
                    + TDD.DeliveredPackages ,  
                    CDS.UnderDrs = 0 ,  
                    CDS.StockType = CASE WHEN CDS.DeliveredPackages+TDD.DeliveredPackages=0 THEN 'UnDelivered' else case when ISNULL(TDD.PartDeliveryReasonId,  
                                                     0) > 0  
                                              AND ISNULL(TDD.UndeliveredReasonId,  
                                                         0) > 0  
                                         THEN 'Delivery Stock'  
                                         ELSE 'Delivered'  
           end  
                                    END ,  
                    CDS.DeliveryDate = CASE WHEN TDD.PendingPackages = 0  
                                            THEN TDD.DeliveryDate  
                                            ELSE NULL  
                                       END ,  
                    CDS.DocketStatus = CASE WHEN ISNULL(TDD.PartDeliveryReasonId,  
                                                        0) > 0  
                                            THEN 'Part Delivered '  
                                                 + TDD.DocketStatus  
                                                 + ' Reason : '  
                                                 + ( SELECT CodeDescription  
                                                     FROM   dbo.CL_Master_General  
                                                     WHERE  CodeTypeId = 41  
                                                            AND CodeId = TDD.PartDeliveryReasonId  
                                                   )  
                                            ELSE CASE WHEN ISNULL(TDD.UndeliveredReasonId,  
                                                              0) > 0  
                                                      THEN 'Undelivered '  
                                                           + TDD.DocketStatus  
                                                           + ' Reason : '  
                                                           + ( SELECT  
                                                              CodeDescription  
                                                              FROM  
                                                              dbo.CL_Master_General  
                                                              WHERE  
                                                              CodeTypeId = 42  
                                                              AND CodeId = TDD.UndeliveredReasonId  
                                                             )  
                                                      ELSE 'Delivered '  
                                                           + TDD.DocketStatus  
                                                 END  
                                       END ,  
                    CDS.DeliveryPersonName = TDD.DeliveryPersonName ,  
                    CDS.LateDeliveryReasonId = TDD.LateDeliveryReasonId ,  
                      
                    CDS.StockTypeId=CASE WHEN CDS.DeliveredPackages+TDD.DeliveredPackages=0 THEN 7 else CASE WHEN TDD.PartDeliveryReasonId <> NULL  
                                                AND TDD.UndeliveredReasonId <> NULL  
                                           THEN 4  
                                           ELSE 6  
                                      END  
                                    END,  
                    CDS.FlowTypeId = CASE WHEN CDS.DeliveredPackages+TDD.DeliveredPackages=0 THEN 9 else CASE WHEN TDD.PartDeliveryReasonId <> NULL  
                                          THEN 7  
                                          ELSE CASE WHEN TDD.UndeliveredReasonId <> NULL  
                                                    THEN 8  
                                                    ELSE 6  
                                               END  
              end  
                                     END ,  
                      
                CDS.StatusId=case when ISNULL(TDD.PartDeliveryReasonId,  
                                                     0) > 0  
                                              AND ISNULL(TDD.UndeliveredReasonId,  
                                                         0) > 0  
                                         THEN 10  
                 ELSE 9  
           end ,
				CDS.UpdateBy = (select top 1 UpdateBy from @tblDrsHeader),
				CDS.UpdateDate = getdate()
                                      
            FROM    dbo.CL_Docket_Summary CDS  
                    INNER JOIN @tblDrsDetail TDD ON TDD.DocketId = CDS.DocketId  
                                                    AND TDD.DocketSuffix = CDS.DocketSuffix  
                    INNER JOIN @tblDrsHeader TDH ON TDH.DrsId = TDD.DrsId  
            WHERE   TDH.DrsId IS NOT NULL;  
     
            INSERT  INTO dbo.CL_Docket_Status  
                    ( DocketId ,  
                      DocketSuffix ,  
                      StatueDate ,  
                      Status ,  
                      EntryDate ,  
                      LocationId ,  
                      StatusId  
                    )  
                    SELECT  TDD.DocketId ,  
                            TDD.DocketSuffix ,  
                            CASE WHEN TDD.DeliveryDate IS NOT NULL  
                                 THEN CAST(TDD.DeliveryDate AS DATETIME)  
                                      + CAST(TDD.DeliveryTime AS DATETIME)  
                                 ELSE GETDATE()  
                            END ,  
                            CASE WHEN ISNULL(TDD.PartDeliveryReasonId, 0) > 0  
                                 THEN 'Part Delivered ' + TDD.DocketStatus  
                                      + ' Reason : '  
                                      + ( SELECT    CodeDescription  
                                          FROM      dbo.CL_Master_General  
                                          WHERE     CodeTypeId = 41  
                                                    AND CodeId = TDD.PartDeliveryReasonId  
                                        )  
                                 ELSE CASE WHEN ISNULL(TDD.UndeliveredReasonId,  
                                                       0) > 0  
                                           THEN 'Undelivered '  
                                                + TDD.DocketStatus  
                                                + ' Reason : '  
                                                + ( SELECT  CodeDescription  
                                                    FROM    dbo.CL_Master_General  
                                                    WHERE   CodeTypeId = 42  
                                                            AND CodeId = TDD.UndeliveredReasonId  
                                                  )  
                                           ELSE 'Delivered '  
                                                + TDD.DocketStatus  
                                      END  
                            END ,  
                            GETDATE() ,  
                            DH.LocationId ,  
                            CASE WHEN ISNULL(TDD.PartDeliveryReasonId, 0) > 0  
                                 THEN 11  
                                 ELSE CASE WHEN ISNULL(TDD.UndeliveredReasonId,  
                                                       0) > 0 THEN 10  
                                           ELSE 9  
                                      END  
                            END  
                    FROM    @tblDrsDetail TDD  
                            INNER JOIN @tblDrsHeader TDH ON TDH.DrsId = TDD.DrsId  
                            INNER JOIN dbo.CL_Drs_Header DH ON DH.DrsId = TDH.DrsId  
                    WHERE   TDH.DrsId IS NOT NULL;  
     
     
	 
  UPDATE masterVeicle SET masterVeicle.IsAttach = 0 
  FROM dbo.CL_Master_Vehicle masterVeicle 
  INNER JOIN dbo.CL_Drs_Header drsHeader ON drsHeader.VehicleId = masterVeicle.VehicleId
  INNER JOIN @tblDrsHeader tempDrsHeader ON tempDrsHeader.DrsId = drsHeader.DrsId


            SELECT  DrsId AS DocumentId ,  
                    DrsNo AS DocumentNo ,  
                    1 AS IsSuccessfull  
            FROM    @tblDrsHeader  
            WHERE   DrsId IS NOT NULL;  
        END TRY  
        BEGIN CATCH  
            DECLARE @ErrorMessage NVARCHAR(MAX) = ERROR_MESSAGE();   
            RAISERROR(@ErrorMessage, 16, 1);  
        END CATCH;  
    END;
