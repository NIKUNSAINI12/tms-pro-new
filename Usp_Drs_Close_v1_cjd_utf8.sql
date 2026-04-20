create PROCEDURE [dbo].[Usp_Drs_Close_v1] @XmlDrsClose XML  
AS  
    BEGIN  
        BEGIN TRY  
            DECLARE @tblDrsHeader TABLE  
                (  
                  [DrsId] [BIGINT] ,  
                  [DrsNo] [VARCHAR](25) ,  
				 

(1 rows affected)
