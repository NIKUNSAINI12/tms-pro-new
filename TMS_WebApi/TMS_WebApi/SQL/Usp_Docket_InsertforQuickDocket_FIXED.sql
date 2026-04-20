USE [MKFoods]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[Usp_Docket_InsertforQuickDocket] @XmlTripsheet XML
AS
BEGIN
    BEGIN TRY
        		Declare @CustomerId BIGINT,@ConsigneeId BIGINT,@ConsignorId BIGINT,@FromLocationId BIGINT,@ToLocationId BIGINT,@FromCityId BIGINT,
		@ToCityId BIGINT,@ToPincodeId BIGINT,@FromPincodeId BIGINT,@PaybasId BIGINT,@TransportModeId BIGINT,@NoofPkt BIGINT,@ActualWeight numeric(18,2),@EntryBy BIGINT,
		@DocketType varchar(15), @CurrentDate datetime, @DocketNo varchar(30), @DocketId BIGINT, @IsConsignorWalking bit, @IsConsigneeWalking bit,
		@ConsignorName varchar(150), @ConsignorAddress1 varchar(500), @ConsignorPincode varchar(20), @ConsignorCityId BIGINT,
        @ConsigneeName varchar(150), @ConsigneeAddress1 varchar(500), @ConsigneePincode varchar(20), @ConsigneeCityId BIGINT,
        @ServiceTypeId BIGINT
 
    	Set @CurrentDate = getdate()
		SELECT @DocketId = ISNULL(MAX(DocketId), 0) + 1 FROM dbo.CL_Docket

			SELECT @CustomerId = CustomerId,@ConsigneeId = ConsigneeId,@ConsignorId = ConsignorId,
			@FromLocationId = FromLocationId,@ToLocationId = ToLocationId,@FromCityId= FromCityId,
			@ToCityId = ToCityId,@ToPincodeId = ToPincodeId,@FromPincodeId = FromPincodeId,@PaybasId = PaybasId,@TransportModeId = TransportModeId,
			@NoofPkt = NoofPkt,@ActualWeight = ActualWeight,@EntryBy = EntryBy, @DocketType = DocketType,
			@DocketNo = DocketNo, @IsConsignorWalking = IsConsignorWalking, @IsConsigneeWalking = IsConsigneeWalking,
			@ConsignorName = ConsignorName, @ConsignorAddress1 = ConsignorAddress1, @ConsignorPincode = ConsignorPincode, @ConsignorCityId = ConsignorCityId,
            @ConsigneeName = ConsigneeName, @ConsigneeAddress1 = ConsigneeAddress1, @ConsigneePincode = ConsigneePincode, @ConsigneeCityId = ConsigneeCityId,
            @ServiceTypeId = ServiceTypeId
        	FROM    ( SELECT   
                    t.value('CustomerId[1]', 'BIGINT') AS CustomerId,
                    t.value('ConsigneeId[1]', 'BIGINT') AS ConsigneeId,
                    t.value('ConsignorId[1]', 'BIGINT') AS ConsignorId,
                    t.value('FromLocationId[1]', 'BIGINT') AS FromLocationId,
                    t.value('ToLocationId[1]', 'BIGINT') AS ToLocationId,
                    t.value('FromCityId[1]', 'BIGINT') AS FromCityId,
                    t.value('ToCityId[1]', 'BIGINT') AS ToCityId,
                    t.value('ToPincodeId[1]', 'BIGINT') AS ToPincodeId,
                    t.value('FromPincodeId[1]', 'BIGINT') AS FromPincodeId,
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
                    t.value('ServiceTypeId[1]', 'BIGINT') AS ServiceTypeId

            FROM      @XmlTripsheet.nodes('ModelMainApi')
                    AS x ( t )
        ) C;

        -- FINAL SAFETY CHECK: Return friendly message if duplicate exists (prevents SQL crash)
        IF (@DocketType = 'MANUAL' AND EXISTS (SELECT 1 FROM CL_Docket WHERE DocketNo = @DocketNo AND IsCancel = 0))
        BEGIN
            SELECT 0 AS IsSuccessfull, 0 AS DocumentId, 'DOCKET_DUPLICATE' AS DocumentNo, 
                   'Manual docket number ' + @DocketNo + ' already exists.' AS ErrorMessage;
            RETURN;
        END

        -- Fallback LocationId because Quick Docket UI now uses City and Pincode instead of explicit Location dropdown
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

		Insert into CL_Docket
		(
		DocketId, DocketNo, DocketDate, FromLocationId, ToLocationId, FromCityId, ToCityId, 
		TransportModeId, PaybasId, Edd, Packages, ActualWeight, ChargedWeight, BusinessTypeId,
		ServiceTypeId, BillLocationId, EntryBy, EntryDate, IsCancel, CompanyId, FromPinCode, ToPinCode
		)
		 SELECT @DocketId,

            COALESCE(
                CASE 
                    WHEN @DocketType = 'CMP' OR @DocketNo = 'System Generated' OR @DocketNo IS NULL OR @DocketNo = '' THEN 
                        dbo.Ufn_OperationDocumentNomenclature_GetNextDocumentCode(@ActualFromLocationId, @CurrentDate, 1)
                    ELSE 
                        @DocketNo 
                END,
                'TMP-' + CAST(@DocketId AS varchar(20))
            ),

			Convert(varchar, @CurrentDate, 106),
           @ActualFromLocationId FromLocationId, @ActualToLocationId ToLocationId, @FromCityId FromCityId, @ToCityId ToCityId, 
		   @TransportModeId  TransportModeId, @PaybasId PaybasId, Convert(varchar, @CurrentDate, 106) Edd, 
		   @NoofPkt Packages, @ActualWeight ActualWeight, @ActualWeight ChargedWeight, 1 BusinessTypeId,
		   ISNULL(@ServiceTypeId, 1) ServiceTypeId, 1 BillLocationId, @EntryBy, @CurrentDate EntryDate, 0 IsCancel, 1 CompanyId, @ConsignorPincode, @ConsigneePincode

		   Insert Into CL_Docket_Charge
		   (
		   DocketId, ContractCustomerId, ContractId, ProductTypeId, PackagingTypeId, FtlTypeId, RateTypeId,
		   Freight, FreightRate, SubTotal, TaxTotal, GrandTotal, GstAmount, IsBillingPartyGstPayer
		   )
          SELECT @DocketId DocketId, @CustomerId ContractCustomerId, 1 ContractId, 1 ProductTypeId, 1 PackagingTypeId, 1 FtlTypeId, 1 RateTypeId,
		   0 Freight, 0 FreightRate, 0 SubTotal, 0 TaxTotal, 0 GrandTotal, 0 GstAmount, 0 IsBillingPartyGstPayer

		   Insert Into CL_Docket_Detail
		   (
		   DocketId, PickupDeliveryTypeId, LoadTypeId, IndustryId, DivisionId, 
		   IsLocal, IsOda, IsDeferment, IsVolumetric, IsCod, IsDacc, IsPermit, 
		   IsMultiPickup, IsMultiDelivery, ConsignorId, ConsignorName, ConsignorAddress1,
		   ConsignorCityId, ConsignorPincode, ConsignorMobileNo, ConsignorEmailId,ConsignorGstTinNo,
		   ConsigneeId, ConsigneeName, ConsigneeAddress1, ConsigneeCityId, ConsigneePincode, ConsigneeMobileNo, FromPincodeId, PincodeId
		   )
		   Select 
		   @DocketId DocketId, 0 PickupDeliveryTypeId, 0 LoadTypeId, 0 IndustryId, 0 DivisionId, 
		   0 IsLocal, 0 IsOda, 0 IsDeferment, 1 IsVolumetric, 0 IsCod, 0 IsDacc, 0 IsPermit, 
		   0 IsMultiPickup, 0 IsMultiDelivery, 
           
           @ConsignorId ConsignorId, 
		   @ConsignorName ConsignorName, 
		   @ConsignorAddress1 ConsignorAddress1,
		   @ConsignorCityId ConsignorCityId,
		   @ConsignorPincode ConsignorPincode,
		   Case when @IsConsignorWalking = 1 then null else ConD.MobileNo end  ConsignorMobileNo,
		   Case when @IsConsignorWalking = 1 then null else ConD.EmailId end  ConsignorEmailId,
		   Case when @IsConsignorWalking = 1 then null else ConD.GstTinNo end  ConsignorGstTinNo,

		   @ConsigneeId ConsigneeId, 
		   @ConsigneeName ConsigneeName, 
		   @ConsigneeAddress1 ConsigneeAddress1, 
		   @ConsigneeCityId ConsigneeCityId, 
		   @ConsigneePincode ConsigneePincode, 
		   Case when @IsConsigneeWalking = 1 then null else ConeeD.MobileNo end ConsigneeMobileNo,
		   NULLIF(@FromPincodeId, 0),
		   NULLIF(@ToPincodeId, 0)
		   
		   From (SELECT 1 AS dummy) d
		   LEFT JOIN CL_Master_Customer Con ON Con.CustomerId = @ConsignorId AND @IsConsignorWalking = 0
		   LEFT JOIN CL_Master_Customer_Detail ConD ON ConD.CustomerId = Con.CustomerId
		   LEFT JOIN CL_Master_Customer Conee ON Conee.CustomerId = @ConsigneeId AND @IsConsigneeWalking = 0
		   LEFT JOIN CL_Master_Customer_Detail ConeeD ON ConeeD.CustomerId = Conee.CustomerId
		
        INSERT INTO dbo.CL_Docket_Summary
        (
            DocketId,
            DocketSuffix,
            ToLocationId,
            Packages,
            ActualWeight,
            ChargedWeight,
            CurrentLocationId,
            DocketStatus,
            StockType,
            ArrivalPackages,
            ArrivalWeight,
            StockTypeId,
            FlowTypeId,
            StatusId,
            ArrivalDate,
            DeliveryProcessId,
            IsAvailableForDRS,
            IsDelivered
        )
        SELECT @DocketId DocketId,
               '.',
               @ActualToLocationId ToLocationId,
               @NoofPkt Packages,
               @ActualWeight ActualWeight,
               @ActualWeight ChargedWeight,
               @ActualFromLocationId FromLocationId,
				'Booked',
               'Booking Stock',
               @NoofPkt,
               @ActualWeight,
                    4,
                    4,
                    1,
               NULL,
               0,
               0 IsAvailableForDRS,
               0 

        INSERT INTO dbo.CL_Docket_Status
        (
            DocketId,
            DocketSuffix,
            StatueDate,
            Status,
            EntryDate,
            LocationId,
            StatusId
        )
        SELECT @DocketId,
               '.',
               @CurrentDate DocketDateTime,
               'Booked',
               GETDATE(),
               @ActualFromLocationId,
               1

			INSERT INTO [dbo].[CL_Docket_Tax_Detail]
			(
				DocketId, TaxCode, TaxAmount, TaxPercentage
			)
			Select @DocketId, 7 TaxCode, 0 TaxAmount, 0 TaxPercentage

			INSERT INTO [dbo].[CL_Docket_Tax_Detail]
			(
				DocketId, TaxCode, TaxAmount, TaxPercentage
			)
			Select @DocketId, 8 TaxCode, 0 TaxAmount, 0 TaxPercentage

			INSERT INTO [dbo].[CL_Docket_Tax_Detail]
			(
				DocketId, TaxCode, TaxAmount, TaxPercentage
			)
			Select @DocketId, 9 TaxCode, 0 TaxAmount, 0 TaxPercentage

			Insert Into [dbo].[CL_Docket_Invoice]
			(
			   DocketId, InvoiceId, InvoiceNo, InvoiceDate, PartNo, PartDescription, TypeOfPackage, 
			   Length, Breadth, Height, InvoiceAmount, Packages, VolumetricWeight, ActualWeight, ChargedWeight, EwayBillNo
			)
			Select @DocketId, 1 InvoiceId, 'INV-1' InvoiceNo, Convert(varchar, @CurrentDate, 106) InvoiceDate, 
			'1' PartNo, '-' PartDescription, 1 TypeOfPackage, 
			  0 Length, 0 Breadth, 0 Height, 0 InvoiceAmount, @NoofPkt Packages, 0 VolumetricWeight, @ActualWeight ActualWeight, 
			  @ActualWeight ChargedWeight,  '-' EwayBillNo

			DECLARE @DummyBarCode TABLE (DocumentId BIGINT, IsSuccessfull BIT);
			INSERT INTO @DummyBarCode
		   exec CL_BarCode_Ins  @DocketId, 'Docket'

			Select @DocketId AS DocumentId ,
            DocketNo AS DocumentNo ,
            1 AS IsSuccessfull 
			from CL_Docket Where DocketId = @DocketId
                   
    END TRY
    BEGIN CATCH
        DECLARE @ErrorMessage NVARCHAR(MAX) = ERROR_MESSAGE(); 
        RAISERROR(@ErrorMessage, 16, 1);
    END CATCH; 
END;
