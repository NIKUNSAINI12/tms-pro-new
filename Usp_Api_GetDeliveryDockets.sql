Text                                                                                                                                                                                                                                                           
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
-- Fix ORDER BY in Usp_Api_GetDeliveryDockets so newest dockets are always first
                                                                                                                                                                             
CREATE PROCEDURE [dbo].[Usp_Api_GetDeliveryDockets]
                                                                                                                                                                                                          
    @UserId       INT           = 0,
                                                                                                                                                                                                                         
    @StatusFilter VARCHAR(20)   = 'ALL',
                                                                                                                                                                                                                     
    @SearchText   VARCHAR(100)  = '',
                                                                                                                                                                                                                        
    @ConsigneeFilter VARCHAR(100) = '',
                                                                                                                                                                                                                      
    @RouteFilter  VARCHAR(100)  = '',
                                                                                                                                                                                                                        
    @PageNumber   INT           = 1,
                                                                                                                                                                                                                         
    @PageSize     INT           = 20
                                                                                                                                                                                                                         
AS
                                                                                                                                                                                                                                                           
BEGIN
                                                                                                                                                                                                                                                        
    SET NOCOUNT ON;
                                                                                                                                                                                                                                          

                                                                                                                                                                                                                                                             
    SELECT
                                                                                                                                                                                                                                                   
        d.DocketId,
                                                                                                                                                                                                                                          
        d.DocketNo,
                                                                                                                                                                                                                                          
        ds.DocketSuffix,
                                                                                                                                                                                                                                     
        dd.DocketDateTime,
                                                                                                                                                                                                                                   
        ISNULL(mg.CodeDescription, 'At Booking Location') AS DocketStatus,
                                                                                                                                                                                   
        ds.StatusId,
                                                                                                                                                                                                                                         
        ds.StockTypeId,
                                                                                                                                                                                                                                      
        fromLoc.LocationName  AS Origin,
                                                                                                                                                                                                                     
        toLoc.LocationName    AS Destination,
                                                                                                                                                                                                                
        curLoc.LocationName   AS CurrentLocation,
                                                                                                                                                                                                            
        cons.CustomerName     AS ConsignorName,
                                                                                                                                                                                                              
        conee.CustomerName    AS ConsigneeName,
                                                                                                                                                                                                              
        ds.DeliveryDate       AS DeliveryDateTime,
                                                                                                                                                                                                           
        d.Edd                 AS EDD,
                                                                                                                                                                                                                        
        CASE WHEN ISNULL(d.CustomerReferenceNo, '') = '' THEN 'NA'
                                                                                                                                                                                           
             ELSE d.CustomerReferenceNo END AS ReferenceNo,
                                                                                                                                                                                                  
        CASE WHEN pod.DocumentName IS NULL THEN ''
                                                                                                                                                                                                           
             ELSE ISNULL(podUrl.Value, '') + ISNULL(pod.DocumentName, '')
                                                                                                                                                                                    
        END AS PodUrl,
                                                                                                                                                                                                                                       
        ISNULL((
                                                                                                                                                                                                                                             
            SELECT TOP 1 drsD.DeliveryPersonName
                                                                                                                                                                                                             
            FROM   dbo.CL_Drs_Detail drsD
                                                                                                                                                                                                                    
            INNER JOIN dbo.CL_Drs_Header drsH ON drsH.DrsId = drsD.DrsId
                                                                                                                                                                                     
            WHERE  drsD.DocketId    = d.DocketId
                                                                                                                                                                                                             
            AND    ISNULL(drsH.IsCancel, 0) = 0
                                                                                                                                                                                                              
            AND    ISNULL(ds.IsDelivered, 0) = 1
                                                                                                                                                                                                             
        ), '') AS ReceiverName,
                                                                                                                                                                                                                              
        prs.PrsDate AS PickupDate,
                                                                                                                                                                                                                           
        ISNULL(inv.TotalPackages, 0)        AS TotalPackages,
                                                                                                                                                                                                
        ISNULL(inv.TotalActualWeight, 0)    AS TotalActualWeight,
                                                                                                                                                                                            
        ISNULL(inv.TotalChargedWeight, 0)   AS TotalChargedWeight,
                                                                                                                                                                                           
        ISNULL(ds.IsDelivered, 0) AS IsDelivered
                                                                                                                                                                                                             

                                                                                                                                                                                                                                                             
    FROM dbo.CL_Docket d
                                                                                                                                                                                                                                     
    INNER JOIN dbo.CL_Docket_Detail   dd  ON dd.DocketId  = d.DocketId
                                                                                                                                                                                       
    INNER JOIN dbo.CL_Docket_Summary  ds  ON ds.DocketId  = d.DocketId
                                                                                                                                                                                       
    INNER JOIN dbo.CL_Master_Location fromLoc ON fromLoc.LocationId = d.FromLocationId
                                                                                                                                                                       
    INNER JOIN dbo.CL_Master_Location toLoc   ON toLoc.LocationId   = d.ToLocationId
                                                                                                                                                                         
    INNER JOIN dbo.CL_Master_Location curLoc  ON curLoc.LocationId  = ds.CurrentLocationId
                                                                                                                                                                   
    LEFT  JOIN dbo.CL_Master_Customer cons    ON cons.CustomerId   = dd.ConsignorId
                                                                                                                                                                          
    LEFT  JOIN dbo.CL_Master_Customer conee   ON conee.CustomerId  = dd.ConsigneeId
                                                                                                                                                                          
    LEFT  JOIN dbo.CL_Master_General mg ON mg.CodeTypeId = 77 AND mg.CodeId = ds.StatusId
                                                                                                                                                                    

                                                                                                                                                                                                                                                             
    OUTER APPLY (
                                                                                                                                                                                                                                            
        SELECT TOP 1 DocumentName FROM dbo.CL_Pod
                                                                                                                                                                                                            
        WHERE DocumentTypeId = 1 AND DocumentId = d.DocketId
                                                                                                                                                                                                 
    ) pod
                                                                                                                                                                                                                                                    

                                                                                                                                                                                                                                                             
    OUTER APPLY (
                                                                                                                                                                                                                                            
        SELECT Value FROM dbo.CL_Master_Application_Setting WHERE Id = 8
                                                                                                                                                                                     
    ) podUrl
                                                                                                                                                                                                                                                 

                                                                                                                                                                                                                                                             
    OUTER APPLY (
                                                                                                                                                                                                                                            
        SELECT TOP 1 ph.PrsDate
                                                                                                                                                                                                                              
        FROM   dbo.CL_Prs_Header ph
                                                                                                                                                                                                                          
        INNER JOIN dbo.CL_Prs_Detail pd ON pd.PrsId = ph.PrsId
                                                                                                                                                                                               
        WHERE  pd.DocketId = d.DocketId
                                                                                                                                                                                                                      
    ) prs
                                                                                                                                                                                                                                                    

                                                                                                                                                                                                                                                             
    OUTER APPLY (
                                                                                                                                                                                                                                            
        SELECT
                                                                                                                                                                                                                                               
            SUM(i.Packages)       AS TotalPackages,
                                                                                                                                                                                                          
            SUM(i.ActualWeight)   AS TotalActualWeight,
                                                                                                                                                                                                      
            SUM(i.ChargedWeight)  AS TotalChargedWeight
                                                                                                                                                                                                      
        FROM dbo.CL_Docket_Invoice i
                                                                                                                                                                                                                         
        WHERE i.DocketId = d.DocketId
                                                                                                                                                                                                                        
    ) inv
                                                                                                                                                                                                                                                    

                                                                                                                                                                                                                                                             
    WHERE
                                                                                                                                                                                                                                                    
        (
                                                                                                                                                                                                                                                    
            @StatusFilter = 'ALL'
                                                                                                                                                                                                                            
            OR (@StatusFilter = 'PENDING'   AND ISNULL(ds.IsDelivered, 0) = 0)
                                                                                                                                                                               
            OR (@StatusFilter = 'COMPLETED' AND ISNULL(ds.IsDelivered, 0) = 1)
                                                                                                                                                                               
        )
                                                                                                                                                                                                                                                    
        AND (
                                                                                                                                                                                                                                                
            @SearchText = ''
                                                                                                                                                                                                                                 
            OR d.DocketNo LIKE '%' + @SearchText + '%'
                                                                                                                                                                                                       
            OR fromLoc.LocationName LIKE '%' + @SearchText + '%'
                                                                                                                                                                                             
            OR toLoc.LocationName LIKE '%' + @SearchText + '%'
                                                                                                                                                                                               
            OR cons.CustomerName LIKE '%' + @SearchText + '%'
                                                                                                                                                                                                
            OR conee.CustomerName LIKE '%' + @SearchText + '%'
                                                                                                                                                                                               
        )
                                                                                                                                                                                                                                                    
        AND (@ConsigneeFilter = '' OR conee.CustomerName LIKE '%' + @ConsigneeFilter + '%')
                                                                                                                                                                  
        AND (@RouteFilter = '' OR fromLoc.LocationName LIKE '%' + @RouteFilter + '%' OR toLoc.LocationName LIKE '%' + @RouteFilter + '%')
                                                                                                                    

                                                                                                                                                                                                                                                             
    ORDER BY
                                                                                                                                                                                                                                                 
        -- Newest docket (highest DocketId) first — works regardless of same-date records
                                                                                                                                                                  
        d.DocketId DESC
                                                                                                                                                                                                                                      

                                                                                                                                                                                                                                                             
    OFFSET (@PageNumber - 1) * @PageSize ROWS
                                                                                                                                                                                                                
    FETCH NEXT @PageSize ROWS ONLY;
                                                                                                                                                                                                                          

                                                                                                                                                                                                                                                             
    SET NOCOUNT OFF;
                                                                                                                                                                                                                                         
END;
                                                                                                                                                                                                                                                         
