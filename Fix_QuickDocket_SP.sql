USE [MKFoods]
GO

/****** Object:  StoredProcedure [dbo].[Usp_Docket_InsertforQuickDocket] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[Usp_Docket_InsertforQuickDocket] @XmlTripsheet XML
AS
BEGIN
    BEGIN TRY
        Declare @CustomerId BIGINT,@ConsigneeId BIGINT,@ConsignorId BIGINT,@FromLocationId BIGINT,@ToLocationId BIGINT,@FromCityId BIGINT,
        @ToCityId BIGINT,@ToPincodeId BIGINT,@PaybasId BIGINT,@TransportModeId BIGINT,@NoofPkt BIGINT,@ActualWeight numeric(18,2),@EntryBy BIGINT,
        @DocketType varchar(15), @CurrentDate datetime, @DocketNo varchar(30), @DocketId BIGINT, @IsConsignorWalking bit, @IsConsigneeWalking bit,
        @ConsignorName varchar(150), @ConsignorAddress1 varchar(500), @ConsignorPincode varchar(20), @ConsignorCityId BIGINT,
        @ConsigneeName varchar(150), @ConsigneeAddress1 varchar(500), @ConsigneePincode varchar(20), @ConsigneeCityId BIGINT,
        @ServiceTypeId BIGINT, @FromPincodeId BIGINT
        
        Set @CurrentDate = getdate()
        SELECT @DocketId = ISNULL(MAX(DocketId), 0) + 1 FROM dbo.CL_Docket

        SELECT @CustomerId = CustomerId,@ConsigneeId = ConsigneeId,@ConsignorId = ConsignorId,
            @FromLocationId = FromLocationId,@ToLocationId = ToLocationId,@FromCityId= FromCityId,
            @ToCityId = ToCityId,@ToPincodeId = ToPincodeId,@PaybasId = PaybasId,@TransportModeId = TransportModeId,
            @NoofPkt = NoofPkt,@ActualWeight = ActualWeight,@EntryBy = EntryBy, @DocketType = DocketType,
            @DocketNo = DocketNo, @IsConsignorWalking = IsConsignorWalking, @IsConsigneeWalking = IsConsigneeWalking,
            @ConsignorName = ConsignorName, @ConsignorAddress1 = ConsignorAddress1, @ConsignorPincode = ConsignorPincode, @ConsignorCityId = ConsignorCityId,
            @ConsigneeName = ConsigneeName, @ConsigneeAddress1 = ConsigneeAddress1, @ConsigneePincode = ConsigneePincode, @ConsigneeCityId = ConsigneeCityId,
            @ServiceTypeId = ServiceTypeId, @FromPincodeId = FromPincodeId
        FROM ( 
            SELECT   
                t.value('CustomerId[1]', 'BIGINT') AS CustomerId,
                t.value('ConsigneeId[1]', 'BIGINT') AS ConsigneeId,
                t.value('ConsignorId[1]', 'BIGINT') AS ConsignorId,
                t.value('FromLocationId[1]', 'BIGINT') AS FromLocationId,
                t.value('ToLocationId[1]', 'BIGINT') AS ToLocationId,
                t.value('FromCityId[1]', 'BIGINT') AS FromCityId,
                t.value('ToCityId[1]', 'BIGINT') AS ToCityId,
                t.value('ToPincodeId[1]', 'BIGINT') AS ToPincodeId,
                t.value('PaybasId[1]', 'BIGINT') AS PaybasId,
                t.value('TransportModeId[1]', 'BIGINT') AS TransportModeId,
                t.value('NoofPkt[1]', 'INT') AS NoofPkt,
                t.value('ActualWeight[1]', 'numeric(18,2)') AS ActualWeight,
                t.value('EntryBy[1]', 'BIGINT') AS EntryBy,
                t.value('DocketType[1]', 'varchar(15)') AS DocketType,
                t.value('DocketNo[1]', 'varchar(30)') AS DocketNo,
                t.value('IsConsignorWalking[1]', 'bit') AS IsConsignorWalking,
                t.value('IsConsigneeWalking[1]', 'bit') AS IsConsigneeWalking,
                t.value('ConsignorName[1]', 'varchar(150)') AS ConsignorName,
                t.value('ConsignorAddress1[1]', 'varchar(500)') AS ConsignorAddress1,
                t.value('ConsignorPincode[1]', 'varchar(20)') AS ConsignorPincode,
                t.value('ConsignorCityId[1]', 'BIGINT') AS ConsignorCityId,
                t.value('ConsigneeName[1]', 'varchar(150)') AS ConsigneeName,
                t.value('ConsigneeAddress1[1]', 'varchar(500)') AS ConsigneeAddress1,
                t.value('ConsigneePincode[1]', 'varchar(20)') AS ConsigneePincode,
                t.value('ConsigneeCityId[1]', 'BIGINT') AS ConsigneeCityId,
                t.value('ServiceTypeId[1]', 'BIGINT') AS ServiceTypeId,
                t.value('FromPincodeId[1]', 'BIGINT') AS FromPincodeId
            FROM @XmlTripsheet.nodes('ModelMainApi') AS x ( t )
        ) C;

        DECLARE @ActualFromLocationId BIGINT = @FromLocationId;
        IF (@ActualFromLocationId = 0)
        BEGIN
            SELECT TOP 1 @ActualFromLocationId = LocationId FROM CL_Master_Location WHERE CityId = @FromCityId AND IsActive=1;
            IF (@ActualFromLocationId IS NULL OR @ActualFromLocationId = 0) SET @ActualFromLocationId = 1;
        END

        DECLARE @ActualToLocationId BIGINT = @ToLocationId;
        IF (@ActualToLocationId = 0)
        BEGIN
            SELECT TOP 1 @ActualToLocationId = LocationId FROM CL_Master_Location WHERE CityId = @ToCityId AND IsActive=1;
            IF (@ActualToLocationId IS NULL OR @ActualToLocationId = 0) SET @ActualToLocationId = 1;
        END

        INSERT INTO CL_Docket
        (
            DocketId, DocketNo, DocketDate, FromLocationId, ToLocationId, FromCityId, ToCityId, 
            TransportModeId, PaybasId, Edd, Packages, ActualWeight, ChargedWeight, BusinessTypeId,
            ServiceTypeId, BillLocationId, EntryBy, EntryDate, IsCancel, CompanyId
        )
        SELECT @DocketId,
            COALESCE(
                CASE
                    WHEN @DocketType = 'CMP' THEN
                        dbo.Ufn_OperationDocumentNomenclature_GetNextDocumentCode(@ActualFromLocationId, @CurrentDate, 1)
                    ELSE
                        @DocketNo
                END,
                'TMP-' + CAST(@DocketId AS varchar(20))
            ),
            Convert(varchar, @CurrentDate, 106),
            @ActualFromLocationId FromLocationId, @ActualToLocationId ToLocationId, @FromCityId FromCityId, @ToCityId ToCityId, 
            @TransportModeId TransportModeId, @PaybasId PaybasId, Convert(varchar, @CurrentDate, 106) Edd, 
            @NoofPkt Packages, @ActualWeight ActualWeight, @ActualWeight ChargedWeight, 1 BusinessTypeId,
            ISNULL(@ServiceTypeId, 1) ServiceTypeId, 1 BillLocationId, @EntryBy, @CurrentDate EntryDate, 0 IsCancel, 1 CompanyId

        INSERT INTO CL_Docket_Charge
        (
            DocketId, ContractCustomerId, ContractId, ProductTypeId, PackagingTypeId, FtlTypeId, RateTypeId,
            Freight, FreightRate, SubTotal, TaxTotal, GrandTotal, GstAmount, IsBillingPartyGstPayer
        )
        SELECT @DocketId DocketId, @CustomerId ContractCustomerId, 1 ContractId, 1 ProductTypeId, 1 PackagingTypeId, 1 FtlTypeId, 1 RateTypeId,
            0 Freight, 0 FreightRate, 0 SubTotal, 0 TaxTotal, 0 GrandTotal, 0 GstAmount, 0 IsBillingPartyGstPayer

        INSERT INTO CL_Docket_Detail
        (
            DocketId, PickupDeliveryTypeId, LoadTypeId, IndustryId, DivisionId, 
            IsLocal, IsOda, IsDeferment, IsVolumetric, IsCod, IsDacc, IsPermit, 
            IsMultiPickup, IsMultiDelivery, ConsignorId, ConsignorName, ConsignorAddress1,
            ConsignorCityId, ConsignorPincode, ConsignorMobileNo, ConsignorEmailId,ConsignorGstTinNo,
            ConsigneeId, ConsigneeName, ConsigneeAddress1, ConsigneeCityId, ConsigneePincode, ConsigneeMobileNo, 
            PincodeId, FromPincodeId
        )
        SELECT 
            @DocketId DocketId, 0 PickupDeliveryTypeId, 0 LoadTypeId, 0 IndustryId, 0 DivisionId, 
            0 IsLocal, 0 IsOda, 0 IsDeferment, 1 IsVolumetric, 0 IsCod, 0 IsDacc, 0 IsPermit, 
            0 IsMultiPickup, 0 IsMultiDelivery, 
            @ConsignorId ConsignorId, 
            @ConsignorName ConsignorName, 
            @ConsignorAddress1 ConsignorAddress1,
            @ConsignorCityId ConsignorCityId,
            @ConsignorPincode ConsignorPincode,
            CASE WHEN @IsConsignorWalking = 1 THEN NULL ELSE ConD.MobileNo END ConsignorMobileNo,
            CASE WHEN @IsConsignorWalking = 1 THEN NULL ELSE ConD.EmailId END ConsignorEmailId,
            CASE WHEN @IsConsignorWalking = 1 THEN NULL ELSE ConD.GstTinNo END ConsignorGstTinNo,
            @ConsigneeId ConsigneeId, 
            @ConsigneeName ConsigneeName, 
            @ConsigneeAddress1 ConsigneeAddress1, 
            @ConsigneeCityId ConsigneeCityId, 
            @ConsigneePincode ConsigneePincode, 
            CASE WHEN @IsConsigneeWalking = 1 THEN NULL ELSE ConeeD.MobileNo END ConsigneeMobileNo,
            @ToPincodeId,
            @FromPincodeId
        FROM (SELECT 1 AS DUMMY) DUMMY_ROW
        LEFT JOIN CL_Master_Customer Con ON Con.CustomerId = @ConsignorId AND @ConsignorId > 0
        LEFT JOIN CL_Master_Customer_Detail ConD ON ConD.CustomerId = Con.CustomerId
        LEFT JOIN CL_Master_Customer Conee ON Conee.CustomerId = @ConsigneeId AND @ConsigneeId > 0
        LEFT JOIN CL_Master_Customer_Detail ConeeD ON ConeeD.CustomerId = Conee.CustomerId

        INSERT INTO dbo.CL_Docket_Summary
        (
            DocketId, DocketSuffix, ToLocationId, Packages, ActualWeight, ChargedWeight, CurrentLocationId,
            DocketStatus, StockType, ArrivalPackages, ArrivalWeight, StockTypeId, FlowTypeId, StatusId,
            ArrivalDate, DeliveryProcessId, IsAvailableForDRS, IsDelivered
        )
        SELECT @DocketId DocketId, '.', @ActualToLocationId ToLocationId, @NoofPkt Packages, @ActualWeight ActualWeight, 
               @ActualWeight ChargedWeight, @ActualFromLocationId FromLocationId, 'Booked', 'Booking Stock',
               @NoofPkt, @ActualWeight, 4, 4, 1, NULL, 0, 0, 0

        INSERT INTO dbo.CL_Docket_Status
            (DocketId, DocketSuffix, StatueDate, Status, EntryDate, LocationId, StatusId)
        SELECT @DocketId, '.', @CurrentDate DocketDateTime, 'Booked', GETDATE(), @ActualFromLocationId, 1

        INSERT INTO [dbo].[CL_Docket_Tax_Detail] (DocketId, TaxCode, TaxAmount, TaxPercentage) SELECT @DocketId, 7, 0, 0
        INSERT INTO [dbo].[CL_Docket_Tax_Detail] (DocketId, TaxCode, TaxAmount, TaxPercentage) SELECT @DocketId, 8, 0, 0
        INSERT INTO [dbo].[CL_Docket_Tax_Detail] (DocketId, TaxCode, TaxAmount, TaxPercentage) SELECT @DocketId, 9, 0, 0

        INSERT INTO [dbo].[CL_Docket_Invoice]
        (
           DocketId, InvoiceId, InvoiceNo, InvoiceDate, PartNo, PartDescription, TypeOfPackage, 
           Length, Breadth, Height, InvoiceAmount, Packages, VolumetricWeight, ActualWeight, ChargedWeight, EwayBillNo
        )
        SELECT @DocketId, 1, 'INV-1', Convert(varchar, @CurrentDate, 106), '1', '-', 1, 0, 0, 0, 0, @NoofPkt, 0, @ActualWeight, @ActualWeight, '-'

        EXEC CL_BarCode_Ins @DocketId, 'Docket'

        SELECT @DocketId AS DocumentId, DocketNo AS DocumentNo, 1 AS IsSuccessfull 
        FROM CL_Docket WHERE DocketId = @DocketId

    END TRY
    BEGIN CATCH
        DECLARE @ErrorMessage NVARCHAR(MAX) = ERROR_MESSAGE();
        SELECT 
            0 AS IsSuccessfull,
            @ErrorMessage AS ErrorMessage,
            NULL AS DocumentId,
            NULL AS DocumentNo;
    END CATCH; 
END;
GO
