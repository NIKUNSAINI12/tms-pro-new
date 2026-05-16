USE [MKFoods]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[Usp_Api_CloseDrs]
    @DrsId BIGINT = NULL,
    @EndKm INT = NULL,
    @UpdateBy INT = NULL,
    @XmlDocketDetails XML
AS
BEGIN
    SET NOCOUNT ON;

    -- 1. Debug: Check if XML is empty
    IF @XmlDocketDetails IS NULL
    BEGIN
        SELECT 0 AS IsSuccessfull, 'XML Payload is NULL' AS ErrorMessage;
        RETURN;
    END

    -- Extract Header
    IF @DrsId IS NULL OR @DrsId = 0
        SELECT @DrsId = T.c.value('(*:DrsId)[1]', 'BIGINT') FROM @XmlDocketDetails.nodes('/*') AS T(c);

    DECLARE @TranCount INT = @@TRANCOUNT;
    IF @TranCount = 0 BEGIN TRANSACTION; ELSE SAVE TRANSACTION SavePoint;

    BEGIN TRY
        -- Update Header
        UPDATE CL_Drs_Header SET EndKm = ISNULL(@EndKm, EndKm), UpdateDate = GETDATE(), IsUpdated = 1 WHERE DrsId = @DrsId;

        DECLARE @DrsDriverName VARCHAR(100), @DrsDriverPhone VARCHAR(20), @DrsVehicleNo VARCHAR(20), @DrsLocationId INT;
        SELECT @DrsDriverName = ISNULL(FirstDriverName, ''), @DrsDriverPhone = ISNULL(FirstDriverMobileNo, ''), @DrsVehicleNo = ISNULL(VehicleNo, ''), @DrsLocationId = LocationId
        FROM CL_Drs_Header WHERE DrsId = @DrsId;

        -- Process Dockets
        DECLARE @DocketTable TABLE (
            Idx INT IDENTITY(1,1),
            DocketId BIGINT,
            DocketSuffix VARCHAR(5),
            IsDelivered BIT,
            DeliveredPkgs INT,
            ReceiverName VARCHAR(200),
            PartReasonId INT,
            UndelReasonId INT,
            Remark VARCHAR(MAX),
            XmlPartData XML
        );

        INSERT INTO @DocketTable (DocketId, DocketSuffix, IsDelivered, DeliveredPkgs, ReceiverName, PartReasonId, UndelReasonId, Remark, XmlPartData)
        SELECT 
            T.c.value('(*:DocketId)[1]', 'BIGINT'),
            ISNULL(T.c.value('(*:DocketSuffix)[1]', 'VARCHAR(5)'), '.'),
            ISNULL(T.c.value('(*:IsChecked)[1]', 'BIT'), 0),
            ISNULL(T.c.value('(*:DeliveredPackages)[1]', 'INT'), 0),
            ISNULL(T.c.value('(*:PersonName)[1]', 'VARCHAR(200)'), ''),
            ISNULL(T.c.value('(*:PartDeliveryReasonId)[1]', 'INT'), 0),
            ISNULL(T.c.value('(*:UndeliveredReasonId)[1]', 'INT'), 0),
            ISNULL(T.c.value('(*:Remark)[1]', 'VARCHAR(MAX)'), ''),
            T.c.query('.') 
        FROM @XmlDocketDetails.nodes('//*:DrsDocket') AS T(c);

        DECLARE @i INT = 1, @Count INT = (SELECT COUNT(*) FROM @DocketTable);
        
        -- ALERT: If no dockets found in XML
        IF @Count = 0 RAISERROR('No <DrsDocket> nodes found in XML payload.', 16, 1);

        WHILE @i <= @Count
        BEGIN
            DECLARE @dId BIGINT, @dSuf VARCHAR(5), @isDel BIT, @pkg INT, @pRid INT, @uRid INT, @partsXml XML;
            SELECT @dId=DocketId, @dSuf=DocketSuffix, @isDel=IsDelivered, @pkg=DeliveredPkgs, @pRid=PartReasonId, @uRid=UndelReasonId, @partsXml=XmlPartData FROM @DocketTable WHERE Idx = @i;

            -- Parse Parts with explicit path
            DECLARE @PartTable TABLE (InvId BIGINT, PId INT, PName VARCHAR(200), TQty DECIMAL(12,3), DQty DECIMAL(12,3));
            DELETE FROM @PartTable;
            
            INSERT INTO @PartTable (InvId, PId, PName, TQty, DQty)
            SELECT 
                T.c.value('(*:InvoiceId)[1]', 'BIGINT'),
                T.c.value('(*:PartId)[1]', 'INT'),
                ISNULL(T.c.value('(*:PartName)[1]', 'VARCHAR(200)'), ''),
                ISNULL(T.c.value('(*:TotalQty)[1]', 'DECIMAL(12,3)'), 0),
                ISNULL(T.c.value('(*:DeliveringQty)[1]', 'DECIMAL(12,3)'), ISNULL(T.c.value('(*:DeliveredQty)[1]', 'DECIMAL(12,3)'), 0))
            FROM @partsXml.nodes('//*:PartDeliveries/*') AS T(c);

            DECLARE @hasPartData BIT = CASE WHEN EXISTS(SELECT 1 FROM @PartTable WHERE DQty > 0) THEN 1 ELSE 0 END;
            DECLARE @stockType VARCHAR(20) = CASE WHEN @uRid > 0 THEN 'UnDelivered' WHEN @hasPartData = 1 OR @pRid > 0 THEN 'Part Delivery' ELSE 'Delivered' END;

            -- Update Statuses
            UPDATE CL_Drs_Detail SET IsDelivered = CASE WHEN @stockType='Delivered' THEN 1 ELSE 0 END, DeliveredPackages = @pkg, IsClosed = 1 WHERE DrsId = @DrsId AND DocketId = @dId AND DocketSuffix = @dSuf;
            UPDATE CL_Docket_Summary SET IsDelivered = CASE WHEN @stockType='Delivered' THEN 1 ELSE 0 END, StockType = @stockType, DocketStatus = @stockType WHERE DocketId = @dId AND DocketSuffix = @dSuf;

            -- Update Quantities
            IF @stockType = 'Delivered'
            BEGIN
                UPDATE CL_Docket_Invoice_Part SET DeliveredQty = Quantity WHERE DocketId = @dId;
                -- ALERT: If full delivery failed to update any rows
                IF @@ROWCOUNT = 0 AND EXISTS(SELECT 1 FROM CL_Docket_Invoice_Part WHERE DocketId = @dId)
                    RAISERROR('Full Delivery: Failed to update DeliveredQty for Docket %I64d', 16, 1, @dId);
            END
            ELSE IF @stockType = 'Part Delivery' AND @hasPartData = 1
            BEGIN
                -- Update Master Part Table
                UPDATE M SET M.DeliveredQty = ISNULL(M.DeliveredQty, 0) + P.DQty 
                FROM CL_Docket_Invoice_Part M 
                INNER JOIN @PartTable P ON M.DocketId = @dId AND M.PartId = P.PId AND M.InvoiceId = P.InvId;
                
                -- ALERT: If partial delivery failed to match any item IDs
                IF @@ROWCOUNT = 0
                BEGIN
                    DECLARE @errPId INT = (SELECT TOP 1 PId FROM @PartTable);
                    DECLARE @errInvId BIGINT = (SELECT TOP 1 InvId FROM @PartTable);
                    RAISERROR('Part Delivery: Match failed for Docket %I64d, Invoice %I64d, Part %d', 16, 1, @dId, @errInvId, @errPId);
                END
            END

            SET @i = @i + 1;
        END

        IF @TranCount = 0 COMMIT TRANSACTION;
        SELECT 1 AS IsSuccessfull, 'Update Processed' AS ErrorMessage;
    END TRY
    BEGIN CATCH
        IF @TranCount = 0 ROLLBACK TRANSACTION;
        ELSE IF XACT_STATE() <> -1 ROLLBACK TRANSACTION SavePoint;
        SELECT 0 AS IsSuccessfull, ERROR_MESSAGE() AS ErrorMessage;
    END CATCH
END
