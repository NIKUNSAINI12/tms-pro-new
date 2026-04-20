
create PROCEDURE [dbo].[Usp_Forward_Docket_Insert]
    @XmlDocket XML,
    @IsUpload BIT = NULL
AS

--delete from [dbo].[XmlOrderUpload] 
--Insert Into [dbo].[XmlOrderUpload] (XmlOrder)
--select @XmlDocket 

--return 


BEGIN
    BEGIN TRY

        DECLARE @Id BIGINT,
                @No VARCHAR(25),
                @IsSuccessfull BIT = 0,
                @CurrentLocationId VARCHAR(50);

        DECLARE @tblDocket TABLE
        (
            [DocketId] [BIGINT],
            [DocketNo] [VARCHAR](25),
            [DocketDate] [DATE],
            [FromLocationId] [SMALLINT],
            [ToLocationId] [SMALLINT],
            [FromCityId] [SMALLINT],
            [ToCityId] [SMALLINT],
            [TransportModeId] [TINYINT],
            [PaybasId] [TINYINT],
            [Edd] [DATE],
            [Packages] [INT],
            [ActualWeight] [NUMERIC](12, 3),
            [ChargedWeight] [NUMERIC](12, 3),
            [BusinessTypeId] [TINYINT],
            [ServiceTypeId] [TINYINT],
            [BillLocationId] [SMALLINT],
            [CustomerReferenceNo] [NVARCHAR](50),
            [Remarks] [NVARCHAR](100),
            [PickupDeliveryTypeId] [TINYINT],
            [LoadTypeId] [TINYINT],
            [IndustryId] [TINYINT],
            [DivisionId] [TINYINT],
            [IsLocal] [BIT],
            [IsOld] [BIT],
            [IsOda] [BIT],
            [IsDeferment] [BIT],
            [IsVolumetric] [BIT],
            [IsPartVolumetric] [BIT],
            [IsCod] [BIT],
            [IsDacc] [BIT],
            [IsPermit] [BIT],
            [IsMultiPickup] [BIT],
            [IsMultiDelivery] [BIT],
            [MotherDocketId] [BIGINT],
            [IsCarrierRisk] [BIT],
            [PolicyNo] [NVARCHAR](25),
            [PolicyDate] [DATE],
            [ModvatCovers] [NUMERIC](12, 2),
            [InternalCovers] [NUMERIC](12, 2),
            [CustomerReferenceDate] [DATE],
            [CustomerGatepassNo] [NVARCHAR](25),
            [CustomerDeliveryNo] [NVARCHAR](25),
            [PrivateMark] [NVARCHAR](25),
            [TPNo] [NVARCHAR](25),
            [EntrysheetNo] [NVARCHAR](25),
            [ObdNo] [NVARCHAR](25),
            [EngineNo] [NVARCHAR](25),
            [ModelNo] [NVARCHAR](25),
            [GpsNo] [NVARCHAR](25),
            [ChassisNo] [NVARCHAR](25),
            [PermitReceivedAt] [TINYINT],
            [PermitNo] [NVARCHAR](25),
            [PermitDate] [DATE],
            [PermitValidityDate] [DATE],
            [PermitReceivedDate] [DATE],
            [CftRatio] [NUMERIC](5, 2),
            [ServiceTaxRegisterNo] [NVARCHAR](25),
            [LocalServiceTaxRegisterNo] [NVARCHAR](25),
            [ConsignorId] [SMALLINT],
            [ConsignorName] [NVARCHAR](100),
            [ConsignorAddressId] [SMALLINT],
            [ConsignorAddress1] [NVARCHAR](300),
            [ConsignorAddress2] [NVARCHAR](300),
            [ConsignorCityId] [SMALLINT],
            [ConsignorPincode] [VARCHAR](6),
            [ConsignorMobileNo] [VARCHAR](15),
            [ConsignorEmailId] [VARCHAR](50),
            [ConsignorGstTinNo] [VARCHAR](15),
            [ConsigneeId] [SMALLINT],
            [ConsigneeName] [NVARCHAR](100),
            [ConsigneeAddressId] [SMALLINT],
            [ConsigneeAddress1] [NVARCHAR](300),
            [ConsigneeAddress2] [NVARCHAR](300),
            [ConsigneeCityId] [SMALLINT],
            [ConsigneePincode] [VARCHAR](6),
            [ConsigneeMobileNo] [VARCHAR](15),
            [ConsigneeEmailId] [VARCHAR](50),
            [ConsigneeGstTinNo] [VARCHAR](15),
            [VehicleNo] [NVARCHAR](50),
            [IsPodUploaded] [BIT],
            [ContractCustomerId] [SMALLINT],
            [ContractId] [SMALLINT],
            [FreightContractId] [SMALLINT],
            [ProductTypeId] [SMALLINT],
            [PackagingTypeId] [TINYINT],
            [FtlTypeId] [TINYINT],
            [RateTypeId] [TINYINT],
            [Freight] [NUMERIC](12, 2),
            [FreightRate] [NUMERIC](12, 2),
            [IsServiceTaxExempted] [BIT],
            [ServiceTaxPayerId] [TINYINT],
            [SubTotal] [NUMERIC](12, 2),
            [TaxTotal] [NUMERIC](12, 2),
            [GrandTotal] [NUMERIC](12, 2),
            [TaxPercentageTotal] [NUMERIC](5, 2),
            [DeclarationFileName] [VARCHAR](200),
            [GstSacId] [TINYINT],
            [GstServiceTypeId] [TINYINT],
            [BillingStateId] [SMALLINT],
            [GstStateId] [SMALLINT],
            [GstTinNo] [VARCHAR](15),
            [IsRcm] [BIT],
            [IsInterState] [BIT],
            [GstAmount] [NUMERIC](18, 2),
            [IsBillingPartyGstPayer] [BIT],
            [CompanyGstTinNo] [VARCHAR](15),
            [PartyGstId] [BIGINT],
            [CompanyGstId] [BIGINT],
            [IsBilled] [BIT],
            [DocketDateTime] [DATETIME],
            [IsAvailableForDRS] [BIT],
            [IsDelivered] [BIT],
            [EntryBy] [SMALLINT],
            [EntryDate] [DATETIME],
            [CompanyId] [TINYINT],
            [VendorId] [SMALLINT],
            [VendorGrandTotal] [NUMERIC](12, 2),
            [IsBulky] [BIT],
            [BulkyAmount] [NUMERIC](12, 2),
            [IsPickupThroughSameVehicle] [BIT],
            [IsDeliveryThroughSameVehicle] [BIT],
            [DocketType] [VARCHAR](5),
            [VendorTypeId] SMALLINT,
            [TotalCubic] [NUMERIC](12, 2),
            [GstExemptionDeclarationFileName] NVARCHAR(500),
            [CurrentLocationId] VARCHAR(50),
            [OrderNo] VARCHAR(100),
			PincodeId bigint,
			ConsignmentType varchar(20),
			CustomerType varchar(20),
			transporterGstNo varchar(20),
           [IsRTO] [BIT],
           [ForwordDocketNo] varchar(25),
		   [IsAppointment] [BIT], -- New column added,
		   AppointmentDate date
        );

        DECLARE @tblDocketDocument TABLE
        (
            [DocketId] [BIGINT],
            [StateDocumentId] [BIGINT],
            [DocumentNo] [NVARCHAR](100)
        );

        DECLARE @tblDocketInvoice TABLE
        (
            [DocketId] [BIGINT],
            [InvoiceId] [BIGINT],
            [InvoiceNo] [NVARCHAR](100),
            [InvoiceDate] [DATE],
            [PartNo] [NVARCHAR](50),
            [PartDescription] [NVARCHAR](100),
            [TypeOfPackage] [SMALLINT],
            [Length] [NUMERIC](9, 2),
            [Breadth] [NUMERIC](9, 2),
            [Height] [NUMERIC](9, 2),
            [InvoiceAmount] [NUMERIC](12, 2),
            [Packages] [INT],
            [VolumetricWeight] [NUMERIC](12, 3),
            [ActualWeight] [NUMERIC](12, 3),
            [ChargedWeight] [NUMERIC](12, 3),
            [EwayBillNo] [VARCHAR](12),
            [EwayBillIssueDate] [DATE],
            [EwayBillExpiryDate] [DATE]
        );

        DECLARE @tblDocketInvoicePart TABLE
        (
            [DocketId] [BIGINT],
            [InvoiceId] [BIGINT],
            [PartId] [INT],
            [PartName] [NVARCHAR](100),
            [Quantity] [NUMERIC](12, 3),
            [PartAmount] [NUMERIC](12, 3) NULL,
            [IsCod] [BIT],
            [PackingTypeId] [SMALLINT],
            [ReferenceNo] [VARCHAR](50)
        );

        DECLARE @tblDocketChargeDetail TABLE
        (
            [DocketId] [BIGINT],
            [ChargeCode] [TINYINT],
            [ChargeRateTypeId] [TINYINT],
            [ChargeAmount] [NUMERIC](12, 2)
        );

        DECLARE @tblDocketTaxDetail TABLE
        (
            [DocketId] [BIGINT],
            [TaxCode] [TINYINT],
            [TaxAmount] [NUMERIC](12, 2)
        );

        INSERT INTO @tblDocket
        (
            DocketId,
            DocketNo,
            DocketDate,
            FromLocationId,
            ToLocationId,
            FromCityId,
            ToCityId,
            TransportModeId,
            PaybasId,
            Edd,
            Packages,
            ActualWeight,
            ChargedWeight,
            BusinessTypeId,
            ServiceTypeId,
            BillLocationId,
            CustomerReferenceNo,
            Remarks,
            PickupDeliveryTypeId,
            LoadTypeId,
            IndustryId,
            DivisionId,
            IsOld,
            IsLocal,
            IsOda,
            IsDeferment,
            IsVolumetric,
            IsPartVolumetric,
            IsCod,
            IsDacc,
            IsPermit,
            IsMultiPickup,
            IsMultiDelivery,
            MotherDocketId,
            IsCarrierRisk,
            PolicyNo,
            PolicyDate,
            ModvatCovers,
            InternalCovers,
            CustomerReferenceDate,
            CustomerGatepassNo,
            CustomerDeliveryNo,
            PrivateMark,
            TPNo,
            EntrysheetNo,
            ObdNo,
            EngineNo,
            ModelNo,
            GpsNo,
            ChassisNo,
            PermitReceivedAt,
            PermitNo,
            PermitDate,
            PermitValidityDate,
            PermitReceivedDate,
            CftRatio,
            ServiceTaxRegisterNo,
            LocalServiceTaxRegisterNo,
            ConsignorId,
            ConsignorName,
            ConsignorAddressId,
            ConsignorAddress1,
            ConsignorAddress2,
            ConsignorCityId,
            ConsignorPincode,
            ConsignorMobileNo,
            ConsignorEmailId,
            ConsignorGstTinNo,
            ConsigneeId,
            ConsigneeName,
            ConsigneeAddressId,
            ConsigneeAddress1,
            ConsigneeAddress2,
            ConsigneeCityId,
            ConsigneePincode,
            ConsigneeMobileNo,
            ConsigneeEmailId,
            ConsigneeGstTinNo,
            VehicleNo,
            IsPodUploaded,
            ContractCustomerId,
            ContractId,
            FreightContractId,
            ProductTypeId,
            PackagingTypeId,
            FtlTypeId,
            RateTypeId,
            Freight,
            FreightRate,
            IsServiceTaxExempted,
            ServiceTaxPayerId,
            SubTotal,
            TaxTotal,
            GrandTotal,
            TaxPercentageTotal,
            DeclarationFileName,
            GstSacId,
            GstServiceTypeId,
            BillingStateId,
            GstStateId,
            GstTinNo,
            IsRcm,
            IsInterState,
            GstAmount,
            IsBillingPartyGstPayer,
            CompanyGstTinNo,
            PartyGstId,
            CompanyGstId,
            IsBilled,
            DocketDateTime,
            EntryBy,
            EntryDate,
            CompanyId,
            VendorId,
            VendorGrandTotal,
            IsBulky,
            BulkyAmount,
            IsPickupThroughSameVehicle,
            IsDeliveryThroughSameVehicle,
            DocketType,
            VendorTypeId,
            TotalCubic,
            IsAvailableForDRS,
            IsDelivered,
            GstExemptionDeclarationFileName,
            CurrentLocationId,
            OrderNo,
			PincodeId,
			ConsignmentType,
			CustomerType,
			transporterGstNo,
			  IsRTO,
              ForwordDocketNo,
			         IsAppointment, -- New column added to INSERT
					 AppointmentDate
        )
        SELECT
            (
                SELECT ISNULL(MAX(DocketId), 0) + 1 FROM dbo.CL_Docket
            ),
            CASE
                WHEN D.DocketType = 'CMP' THEN
                    dbo.Ufn_OperationDocumentNomenclature_GetNextDocumentCode(D.FromLocationId, D.DocketDateTime, 1, D.ServiceTypeId)
                ELSE
                    D.DocketNo
            END,
            D.DocketDateTime,
            D.FromLocationId,
            D.ToLocationId,
            D.FromCityId,
            D.ToCityId,
            D.TransportModeId,
            D.PaybasId,
            D.Edd,
            D.Packages,
            D.ActualWeight,
            D.ChargedWeight,
            D.BusinessTypeId,
            D.ServiceTypeId,
            D.BillLocationId,
            D.CustomerReferenceNo,
            D.Remarks,
            D.PickupDeliveryTypeId,
            D.LoadTypeId,
            D.IndustryId,
            D.DivisionId,
            D.IsOld,
            D.IsLocal,
            D.IsOda,
            D.IsDeferment,
            D.IsVolumetric,
            D.IsPartVolumetric,
            D.IsCod,
            D.IsDacc,
            D.IsPermit,
            D.IsMultiPickup,
            D.IsMultiDelivery,
            D.MotherDocketId,
            D.IsCarrierRisk,
            D.PolicyNo,
            CASE
                WHEN CONVERT(DATE, D.PolicyDate) IN ( '00010101', '19000101' ) THEN
                    NULL
                ELSE
                    D.PolicyDate
            END,
            D.ModvatCovers,
            D.InternalCovers,
            D.CustomerReferenceDate,
            D.CustomerGatepassNo,
            D.CustomerDeliveryNo,
            D.PrivateMark,
            D.TPNo,
            D.EntrysheetNo,
            D.ObdNo,
            D.EngineNo,
            D.ModelNo,
            D.GpsNo,
            D.ChassisNo,
            CASE
                WHEN D.PermitReceivedAt IS NULL THEN
                    1
                ELSE
                    D.PermitReceivedAt
            END,
            ISNULL(D.PermitNo, ''),
            CASE
                WHEN CONVERT(DATE, D.PermitDate) IN ( '00010101', '19000101' ) THEN
                    NULL
                ELSE
                    D.PermitDate
            END,
            CASE
                WHEN CONVERT(DATE, D.PermitValidityDate) IN ( '00010101', '19000101' ) THEN
                    NULL
                ELSE
                    D.PermitValidityDate
            END,
            CASE
                WHEN CONVERT(DATE, D.PermitReceivedDate) IN ( '00010101', '19000101' ) THEN
                    NULL
                ELSE
                    D.PermitReceivedDate
            END,
            D.CftRatio,
            D.ServiceTaxRegisterNo,
            D.LocalServiceTaxRegisterNo,
            D.ConsignorId,
            D.ConsignorName,
            D.ConsignorAddressId,
            D.ConsignorAddress1,
            D.ConsignorAddress2,
            D.ConsignorCityId,
            D.ConsignorPincode,
            D.ConsignorMobileNo,
            D.ConsignorEmailId,
            D.ConsignorGstTinNo,
            D.ConsigneeId,
            D.ConsigneeName,
            D.ConsigneeAddressId,
            D.ConsigneeAddress1,
            D.ConsigneeAddress2,
            D.ConsigneeCityId,
            D.ConsigneePincode,
            D.ConsigneeMobileNo,
            D.ConsigneeEmailId,
            D.ConsigneeGstTinNo,
            D.VehicleNo,
            D.IsPodUploaded,
            D.CustomerId,
            D.ContractId,
            D.FreightContractId,
            D.ProductTypeId,
            D.PackagingTypeId,
            D.FtlTypeId,
            D.RateTypeId,
            D.Freight,
            D.FreightRate,
            D.IsServiceTaxExempted,
            D.GstPayerId,
            D.SubTotal,
            D.TaxTotal,
            D.GrandTotal,
            CASE
                WHEN D.IsGst = 1 THEN
                    D.GstRate
                ELSE
                    D.TaxPercentageTotal
            END,
            D.DeclarationFileName,
            D.GstSacId,
            D.GstServiceTypeId,
            D.BillingStateId,
            D.GstStateId,
            D.GstTinNo,
            D.IsRcm,
            D.IsInterState,
            D.GstAmount,
            ISNULL(D.IsBillingPartyGstPayer, 0),
            D.CompanyGstTinNo,
            CASE
                WHEN ISNULL(D.PartyGstId, 0) = 0 THEN
                    NULL
                ELSE
                    D.PartyGstId
            END,
            CASE
                WHEN ISNULL(D.CompanyGstId, 0) = 0 THEN
                    NULL
                ELSE
                    D.CompanyGstId
            END,
            D.IsBilled,
            D.DocketDateTime,
            D.EntryBy,
            D.EntryDate,
            D.CompanyId,
            D.VendorId,
            D.VendorGrandTotal,
            D.IsBulky,
            D.BulkyAmount,
            D.IsPickupThroughSameVehicle,
            D.IsDeliveryThroughSameVehicle,
            D.DocketType,
            D.VendorTypeId,
            D.TotalCubic,
            D.IsAvailableForDRS,
            ISNULL(D.IsDelivered, 0),
            D.GstExemptionDeclarationFileName,
            D.CurrentLocationId,
            D.OrderNo,
			D.PincodeId,
			D.ConsignmentType,
			D.CustomerType,
			D.transporterGstNo,
			D.IsRTO,
			D.ForwordDocketNo,
				ISNULL(D.IsAppointment, 0), -- New column added to SELECT with default value
				D.AppointmentDate
        FROM
        (
            SELECT t.value('DocketNo[1]', 'varchar(25)') AS DocketNo,
                   t.value('DocketType[1]', 'varchar(10)') AS DocketType,
                   t.value('FromLocationId[1]', 'smallint') AS FromLocationId,
                   t.value('ToLocationId[1]', 'smallint') AS ToLocationId,
                   t.value('FromCityId[1]', 'smallint') AS FromCityId,
                   t.value('ToCityId[1]', 'smallint') AS ToCityId,
                   t.value('TransportModeId[1]', 'tinyint') AS TransportModeId,
                   t.value('PaybasId[1]', 'tinyint') AS PaybasId,
                   t.value('Edd[1]', 'date') AS Edd,
                   t.value('Packages[1]', 'int') AS Packages,
                   t.value('ActualWeight[1]', 'numeric(12, 3)') AS ActualWeight,
                   t.value('ChargedWeight[1]', 'numeric(12, 3)') AS ChargedWeight,
                   t.value('BusinessTypeId[1]', 'tinyint') AS BusinessTypeId,
                   t.value('ServiceTypeId[1]', 'tinyint') AS ServiceTypeId,
                   t.value('BillLocationId[1]', 'smallint') AS BillLocationId,
                   t.value('CustomerReferenceNo[1]', 'NVARCHAR(50)') AS CustomerReferenceNo,
                   t.value('Remarks[1]', 'NVARCHAR(100)') AS Remarks,
                   t.value('PickupDeliveryTypeId[1]', 'NVARCHAR(50)') AS PickupDeliveryTypeId,
                   t.value('LoadTypeId[1]', 'tinyint') AS LoadTypeId,
                   t.value('IndustryId[1]', 'tinyint') AS IndustryId,
                   t.value('DivisionId[1]', 'tinyint') AS DivisionId,
                   t.value('IsOld[1]', 'bit') AS IsOld,
                   t.value('IsLocal[1]', 'bit') AS IsLocal,
                   t.value('IsOda[1]', 'bit') AS IsOda,
                   t.value('IsDeferment[1]', 'bit') AS IsDeferment,
                   t.value('IsVolumetric[1]', 'bit') AS IsVolumetric,
                   t.value('IsPartVolumetric[1]', 'bit') AS IsPartVolumetric,
                   t.value('IsCod[1]', 'bit') AS IsCod,
                   t.value('IsDacc[1]', 'bit') AS IsDacc,
                   t.value('IsPermit[1]', 'bit') AS IsPermit,
                   t.value('IsMultiPickup[1]', 'bit') AS IsMultiPickup,
                   t.value('IsMultiDelivery[1]', 'bit') AS IsMultiDelivery,
                   t.value('MotherDocketId[1]', 'bigint') AS MotherDocketId,
                   t.value('IsCarrierRisk[1]', 'bit') AS IsCarrierRisk,
                   t.value('PolicyNo[1]', 'NVARCHAR(25)') AS PolicyNo,
                   t.value('PolicyDate[1]', 'date') AS PolicyDate,
                   t.value('ModvatCovers[1]', 'numeric(12, 2)') AS ModvatCovers,
                   t.value('InternalCovers[1]', 'numeric(12, 2)') AS InternalCovers,
                   t.value('CustomerReferenceDate[1]', 'date') AS CustomerReferenceDate,
                   t.value('CustomerGatepassNo[1]', 'NVARCHAR(25)') AS CustomerGatepassNo,
                   t.value('CustomerDeliveryNo[1]', 'NVARCHAR(25)') AS CustomerDeliveryNo,
                   t.value('PrivateMark[1]', 'NVARCHAR(25)') AS PrivateMark,
                   t.value('TPNo[1]', 'NVARCHAR(25)') AS TPNo,
                   t.value('EntrysheetNo[1]', 'NVARCHAR(25)') AS EntrysheetNo,
                   t.value('ObdNo[1]', 'NVARCHAR(25)') AS ObdNo,
                   t.value('EngineNo[1]', 'NVARCHAR(25)') AS EngineNo,
                   t.value('ModelNo[1]', 'NVARCHAR(25)') AS ModelNo,
                   t.value('GpsNo[1]', 'NVARCHAR(25)') AS GpsNo,
                   t.value('ChassisNo[1]', 'NVARCHAR(25)') AS ChassisNo,
                   t.value('PermitReceivedAt[1]', 'tinyint') AS PermitReceivedAt,
                   t.value('PermitNo[1]', 'NVARCHAR(25)') AS PermitNo,
                   t.value('PermitDate[1]', 'date') AS PermitDate,
                   t.value('PermitValidityDate[1]', 'date') AS PermitValidityDate,
                   t.value('PermitReceivedDate[1]', 'date') AS PermitReceivedDate,
                   t.value('CftRatio[1]', 'numeric(5,2)') AS CftRatio,
                   t.value('ServiceTaxRegisterNo[1]', 'NVARCHAR(25)') AS ServiceTaxRegisterNo,
                   t.value('LocalServiceTaxRegisterNo[1]', 'NVARCHAR(25)') AS LocalServiceTaxRegisterNo,
                   t.value('ConsignorId[1]', 'smallint') AS ConsignorId,
                   t.value('ConsignorName[1]', 'NVARCHAR(100)') AS ConsignorName,
                   t.value('ConsignorAddressId[1]', 'smallint') AS ConsignorAddressId,
                   t.value('ConsignorAddress1[1]', 'NVARCHAR(300)') AS ConsignorAddress1,
                   t.value('ConsignorAddress2[1]', 'NVARCHAR(300)') AS ConsignorAddress2,
                   t.value('ConsignorCityId[1]', 'smallint') AS ConsignorCityId,
                   t.value('ConsignorPincode[1]', 'VARCHAR(6)') AS ConsignorPincode,
                   t.value('ConsignorMobileNo[1]', 'VARCHAR(15)') AS ConsignorMobileNo,
                   t.value('ConsignorEmailId[1]', 'VARCHAR(50)') AS ConsignorEmailId,
                   t.value('ConsignorGstTinNo[1]', 'VARCHAR(15)') AS ConsignorGstTinNo,
                   t.value('ConsigneeId[1]', 'smallint') AS ConsigneeId,
                   t.value('ConsigneeName[1]', 'NVARCHAR(100)') AS ConsigneeName,
                   t.value('ConsigneeAddressId[1]', 'smallint') AS ConsigneeAddressId,
                   t.value('ConsigneeAddress1[1]', 'NVARCHAR(300)') AS ConsigneeAddress1,
                   t.value('ConsigneeAddress2[1]', 'NVARCHAR(300)') AS ConsigneeAddress2,
                   t.value('ConsigneeCityId[1]', 'smallint') AS ConsigneeCityId,
                   t.value('PinCode[1]', 'VARCHAR(6)') AS ConsigneePincode,
                   t.value('ConsigneeMobileNo[1]', 'VARCHAR(15)') AS ConsigneeMobileNo,
                   t.value('ConsigneeEmailId[1]', 'VARCHAR(50)') AS ConsigneeEmailId,
                   t.value('ConsigneeGstTinNo[1]', 'VARCHAR(15)') AS ConsigneeGstTinNo,
                   t.value('VehicleNo[1]', 'NVARCHAR(50)') AS VehicleNo,
                   t.value('IsPodUploaded[1]', 'BIT') AS IsPodUploaded,
                   t.value('CustomerId[1]', 'smallint') AS CustomerId,
                   t.value('ContractId[1]', 'smallint') AS ContractId,
                   t.value('FreightContractId[1]', 'smallint') AS FreightContractId,
                   t.value('ProductTypeId[1]', 'smallint') AS ProductTypeId,
                   t.value('PackagingTypeId[1]', 'tinyint') AS PackagingTypeId,
                   t.value('FtlTypeId[1]', 'tinyint') AS FtlTypeId,
                   t.value('RateTypeId[1]', 'tinyint') AS RateTypeId,
                   t.value('Freight[1]', 'numeric(12, 2)') AS Freight,
                   t.value('FreightRate[1]', 'numeric(12, 2)') AS FreightRate,
                   t.value('IsServiceTaxExempted[1]', 'BIT') AS IsServiceTaxExempted,
                   t.value('GstPayerId[1]', 'tinyint') AS GstPayerId,
                   t.value('SubTotal[1]', 'numeric(12, 2)') AS SubTotal,
                   t.value('TaxTotal[1]', 'numeric(12, 2)') AS TaxTotal,
                   t.value('GrandTotal[1]', 'numeric(12, 2)') AS GrandTotal,
                   t.value('TaxPercentageTotal[1]', 'numeric(5,2)') AS TaxPercentageTotal,
                   t.value('DeclarationFileName[1]', 'varchar(200)') AS DeclarationFileName,
                   t.value('IsGst[1]', 'BIT') AS IsGst,
                   t.value('GstRate[1]', 'numeric(12, 2)') AS GstRate,
                   t.value('GstSacId[1]', 'tinyint') AS GstSacId,
                   t.value('GstServiceTypeId[1]', 'tinyint') AS GstServiceTypeId,
                   t.value('BillingStateId[1]', 'SMALLINT') AS BillingStateId,
                   t.value('GstStateId[1]', 'SMALLINT') AS GstStateId,
                   t.value('GstTinNo[1]', 'varchar(15)') AS GstTinNo,
                   t.value('IsRcm[1]', 'bit') AS IsRcm,
                   t.value('IsInterState[1]', 'bit') AS IsInterState,
                   t.value('GstAmount[1]', 'numeric(18, 2)') AS GstAmount,
                   t.value('IsBillingPartyGstPayer[1]', 'bit') AS IsBillingPartyGstPayer,
                   t.value('CompanyGstTinNo[1]', 'varchar(15)') AS CompanyGstTinNo,
                   t.value('PartyGstId[1]', 'BIGINT') AS PartyGstId,
                   t.value('CompanyGstId[1]', 'BIGINT') AS CompanyGstId,
                   t.value('IsBilled[1]', 'BIT') AS IsBilled,
                   t.value('DocketDateTime[1]', 'datetime') AS DocketDateTime,
                   t.value('EntryBy[1]', 'SMALLINT') AS EntryBy,
                   t.value('EntryDate[1]', 'DATETIME') AS EntryDate,
                   t.value('CompanyId[1]', 'TINYINT') AS CompanyId,
                   t.value('VendorId[1]', 'SMALLINT') AS VendorId,
                   t.value('VendorGrandTotal[1]', 'NUMERIC(12,2)') AS VendorGrandTotal,
                   t.value('IsBulky[1]', 'BIT') AS IsBulky,
                   t.value('BulkyAmount[1]', 'NUMERIC(12,2)') AS BulkyAmount,
                   t.value('IsPickupThroughSameVehicle[1]', 'bit') AS IsPickupThroughSameVehicle,
                   t.value('IsDeliveryThroughSameVehicle[1]', 'bit') AS IsDeliveryThroughSameVehicle,
                   t.value('VendorTypeId[1]', 'SMALLINT') AS VendorTypeId,
                   t.value('TotalCubic[1]', 'NUMERIC(12,2)') AS TotalCubic,
                   t.value('IsAvailableForDRS[1]', 'bit') AS IsAvailableForDRS,
                   t.value('IsDelivered[1]', 'bit') AS IsDelivered,
                   t.value('GstExemptionDeclarationFileName[1]', 'NVARCHAR(500)') AS GstExemptionDeclarationFileName,
                   t.value('CurrentLocationId[1]', 'VARCHAR(50)') AS CurrentLocationId,
                   t.value('OrderNo[1]', 'VARCHAR(25)') AS OrderNo,
                   t.value('PincodeId[1]', 'VARCHAR(25)') AS PincodeId,
                   t.value('ConsignmentType[1]', 'VARCHAR(25)') AS ConsignmentType,
                   t.value('CustomerType[1]', 'VARCHAR(25)') AS CustomerType,
                   t.value('transporterGstNo[1]', 'VARCHAR(25)') AS transporterGstNo,
				   t.value('IsRto[1]', 'bit') AS IsRto,

                   t.value('ForwordDocketNo[1]', 'VARCHAR(25)') AS ForwordDocketNo,
				   t.value('IsAppointment[1]', 'bit') AS IsAppointment,
				   t.value('AppointmentDate[1]', 'date') AS AppointmentDate
		
            FROM @XmlDocket.nodes('Docket') AS x(t)
        ) D;
        -- --select * from @tblDocket        
		-- 
		--

		----Update T Set T.ConsignorPincode = A.Pincode  from @tblDocket T
		----Inner Join CL_Master_Customer_AddressInfo A On A.CustomerId = T.ConsignorId

        INSERT INTO @tblDocketDocument
        (
            DocketId,
            StateDocumentId,
            DocumentNo
        )
        SELECT
            (
                SELECT DocketId FROM @tblDocket
            ),
            DD.StateDocumentId,
            DD.DocumentNo
        FROM
        (
            SELECT t.value('StateDocumentId[1]', 'BIGINT') AS StateDocumentId,
                   t.value('DocumentNo[1]', 'NVARCHAR(100)') AS DocumentNo
            FROM @XmlDocket.nodes('Docket/DocumentList/DocketDocument') AS x(t)
        ) DD;

        INSERT INTO @tblDocketInvoice
        (
            DocketId,
            InvoiceId,
            InvoiceNo,
            InvoiceDate,
            PartNo,
            PartDescription,
            TypeOfPackage,
            Length,
            Breadth,
            Height,
            InvoiceAmount,
            Packages,
            VolumetricWeight,
            ActualWeight,
            ChargedWeight,
            EwayBillNo,
            EwayBillIssueDate,
            EwayBillExpiryDate
        )
        SELECT
            (
                SELECT DocketId FROM @tblDocket
            ),
            DI.InvoiceId,
            DI.InvoiceNo,
            DI.InvoiceDate,
            DI.PartNo,
            DI.PartDescription,
            DI.TypeOfPackage,
            DI.Length,
            DI.Breadth,
            DI.Height,
            DI.InvoiceAmount,
            DI.Packages,
            DI.VolumetricWeight,
            DI.ActualWeight,
            DI.ChargedWeight,
            ISNULL(DI.EwayBillNo, ''),
            DI.EwayBillIssueDate,
            DI.EwayBillExpiryDate
        FROM
        (
            SELECT t.value('InvoiceId[1]', 'BIGINT') AS InvoiceId,
                   t.value('InvoiceNo[1]', 'NVARCHAR(100)') AS InvoiceNo,
                   t.value('InvoiceDate[1]', 'date') AS InvoiceDate,
                   t.value('PartNo[1]', 'NVARCHAR(50)') AS PartNo,
                   t.value('PartDescription[1]', 'NVARCHAR(100)') AS PartDescription,
                   t.value('TypeOfPackage[1]', 'smallint') AS TypeOfPackage,
                   t.value('Length[1]', 'numeric(9, 2)') AS Length,
                   t.value('Breadth[1]', 'numeric(9, 2)') AS Breadth,
                   t.value('Height[1]', 'numeric(9, 2)') AS Height,
                   t.value('InvoiceAmount[1]', 'numeric(12, 2)') AS InvoiceAmount,
                   t.value('Packages[1]', 'INT') AS Packages,
                   t.value('VolumetricWeight[1]', 'numeric(12, 3)') AS VolumetricWeight,
                   t.value('ActualWeight[1]', 'numeric(12, 3)') AS ActualWeight,
                   t.value('ChargedWeight[1]', 'numeric(12, 3)') AS ChargedWeight,
                   t.value('EwayBillNo[1]', 'varchar(12)') AS EwayBillNo,
                   t.value('EwayBillIssueDate[1]', 'date') AS EwayBillIssueDate,
                   t.value('EwayBillExpiryDate[1]', 'date') AS EwayBillExpiryDate
            FROM @XmlDocket.nodes('Docket/InvoiceList/DocketInvoice') AS x(t)
        ) DI;

        DECLARE @IsPartVolumetric BIT =
                (
                    SELECT IsPartVolumetric FROM @tblDocket
                );

        IF @IsPartVolumetric = 1
        BEGIN
            INSERT INTO @tblDocketInvoicePart
            (
                DocketId,
                InvoiceId,
                PartId,
                PartName,
                Quantity,
                PartAmount,
                IsCod,
                PackingTypeId,
                ReferenceNo
            )
            SELECT
                (
                    SELECT DocketId FROM @tblDocket
                ),
                DIP.InvoiceId,
                DIP.PartId,
                ISNULL(DIP.PartName, ''),
                DIP.PartQuantity,
                DIP.PartAmount,
                DIP.IsCod,
                DIP.PackingTypeId,
                DIP.ReferenceNo
            FROM
            (
                SELECT t.value('InvoiceId[1]', 'BIGINT') AS InvoiceId,
                       t.value('PartId[1]', 'int') AS PartId,
                       t.value('PartName[1]', 'NVARCHAR(100)') AS PartName,
                       t.value('PartQuantity[1]', 'numeric(12, 3)') AS PartQuantity,
                       t.value('PartAmount[1]', 'numeric(12, 3)') AS PartAmount,
                       t.value('IsCod[1]', 'bit') AS IsCod,
                       t.value('PackingTypeId[1]', 'SMALLINT') AS PackingTypeId,
                       t.value('ReferenceNo[1]', 'VARCHAR') AS ReferenceNo
                FROM @XmlDocket.nodes('Docket/InvoiceList/DocketInvoice') AS x(t)
            ) DIP;
        END;
        ELSE
        BEGIN
            INSERT INTO @tblDocketInvoicePart
            (
                DocketId,
                InvoiceId,
                PartId,
                PartName,
                Quantity,
                PartAmount,
                IsCod,
                PackingTypeId,
                ReferenceNo
            )
            SELECT
                (
                    SELECT DocketId FROM @tblDocket
                ),
                DIP.InvoiceId,
                DIP.PartId,
                ISNULL(DIP.PartName, ''),
                DIP.PartQuantity,
                DIP.PartAmount,
                DIP.IsCod,
                DIP.PackingTypeId,
                DIP.ReferenceNo
            FROM
            (
                SELECT t.value('InvoiceId[1]', 'BIGINT') AS InvoiceId,
                       t.value('PartId[1]', 'int') AS PartId,
                       t.value('PartName[1]', 'NVARCHAR(100)') AS PartName,
                       t.value('PartQuantity[1]', 'numeric(12, 3)') AS PartQuantity,
                       t.value('PartAmount[1]', 'numeric(12, 3)') AS PartAmount,
                       t.value('IsCod[1]', 'bit') AS IsCod,
                       t.value('PackingTypeId[1]', 'SMALLINT') AS PackingTypeId,
                       t.value('ReferenceNo[1]', 'VARCHAR') AS ReferenceNo
                FROM @XmlDocket.nodes('Docket/InvoiceList/DocketInvoice/PartList/InvoicePart') AS x(t)
            ) DIP;
        END;
        INSERT INTO @tblDocketChargeDetail
        (
            DocketId,
            ChargeCode,
            ChargeRateTypeId,
            ChargeAmount
        )
        SELECT
            (
                SELECT DocketId FROM @tblDocket
            ),
            DC.ChargeCode,
            DC.ChargeRateTypeId,
            DC.ChargeAmount
        FROM
        (
            SELECT t.value('ChargeCode[1]', 'tinyint') AS ChargeCode,
                   t.value('ChargeRateTypeId[1]', 'tinyint') AS ChargeRateTypeId,
                   t.value('ChargeAmount[1]', 'numeric(12, 2)') AS ChargeAmount
            FROM @XmlDocket.nodes('Docket/ChargeList/MasterCharge') AS x(t)
        ) DC;

        INSERT INTO @tblDocketTaxDetail
        (
            DocketId,
            TaxCode,
            TaxAmount
        )
        SELECT
            (
                SELECT DocketId FROM @tblDocket
            ),
            DC.TaxCode,
            DC.TaxAmount
        FROM
        (
            SELECT t.value('TaxCode[1]', 'tinyint') AS TaxCode,
                   t.value('TaxAmount[1]', 'numeric(12, 2)') AS TaxAmount
            FROM @XmlDocket.nodes('Docket/TaxList/MasterTax') AS x(t)
        ) DC;


        DECLARE @DocketNo VARCHAR(25),
                @IsBookedByBa BIT = 0,
                @BookedById SMALLINT,
                @DocketType VARCHAR(50);

        SELECT @DocketNo = DocketNo,
               @CurrentLocationId = FromLocationId,
               @DocketType = DocketType
        FROM @tblDocket;

        IF @DocketType != 'CMP'
        BEGIN
            UPDATE DCR
            SET DCR.Used = DCR.Used + 1,
                @IsBookedByBa = CASE
                                    WHEN DCR.AllotedCategory = 'B' THEN
                                        1
                                    ELSE
                                        0
                                END,
                @BookedById = DCR.AllotedTo
            FROM dbo.CL_DCR DCR
            WHERE DCR.DocumentTypeId = 1
                  AND @DocketNo
                  BETWEEN CAST(SeriesFrom AS NUMERIC) AND CAST(SeriesTo AS NUMERIC)
                  AND
                  (
                      LEN(@DocketNo) = LEN(SeriesFrom)
                      OR LEN(@DocketNo) = LEN(SeriesTo)
                  );
        END;


        INSERT INTO dbo.CL_Docket
        (
            DocketId,
            DocketNo,
            DocketDate,
            FromLocationId,
            ToLocationId,
            FromCityId,
            ToCityId,
            TransportModeId,
            PaybasId,
            Edd,
            Packages,
            ActualWeight,
            ChargedWeight,
            BusinessTypeId,
            ServiceTypeId,
            BillLocationId,
            CustomerReferenceNo,
            EntryBy,
            EntryDate,
            IsOld,
            CompanyId,
            StatusId,
			ConsignmentType,
			CustomerType,
			transporterGstNo,
			  IsRTO,
              ForwordDocketNo

        )
        SELECT DocketId,
               DocketNo,
               DocketDate,
               FromLocationId,
               ToLocationId,
               FromCityId,
               ToCityId,
               TransportModeId,
               PaybasId,
               Edd,
               Packages,
               ActualWeight,
               ChargedWeight,
               BusinessTypeId,
               ServiceTypeId,
               BillLocationId,
               CustomerReferenceNo,
               EntryBy,
               EntryDate,
               IsOld,
               CompanyId,
               1,
			   ConsignmentType,
			   CustomerType,
			   transporterGstNo,
			  IsRTO,
              ForwordDocketNo
        FROM @tblDocket;

        INSERT INTO dbo.CL_Docket_Detail
        (
            DocketId,
            Remarks,
            PickupDeliveryTypeId,
            LoadTypeId,
            IndustryId,
            DivisionId,
            IsLocal,
            IsOda,
            IsDeferment,
            IsVolumetric,
            IsPartVolumetric,
            IsCod,
            IsDacc,
            IsPermit,
            IsMultiPickup,
            IsMultiDelivery,
            MotherDocketId,
            IsCarrierRisk,
            PolicyNo,
            PolicyDate,
            ModvatCovers,
            InternalCovers,
            CustomerReferenceDate,
            CustomerGatepassNo,
            CustomerDeliveryNo,
            PrivateMark,
            TPNo,
            EntrysheetNo,
            ObdNo,
            EngineNo,
            ModelNo,
            GpsNo,
            ChassisNo,
            PermitReceivedAt,
            PermitNo,
            PermitDate,
            PermitValidityDate,
            PermitReceivedDate,
            CftRatio,
            ServiceTaxRegisterNo,
            LocalServiceTaxRegisterNo,
            ConsignorId,
            ConsignorName,
            ConsignorAddressId,
            ConsignorAddress1,
            ConsignorAddress2,
            ConsignorCityId,
            ConsignorPincode,
            ConsignorMobileNo,
            ConsignorEmailId,
            ConsignorGstTinNo,
            ConsigneeId,
            ConsigneeName,
            ConsigneeAddressId,
            ConsigneeAddress1,
            ConsigneeAddress2,
            ConsigneeCityId,
            ConsigneePincode,
            ConsigneeMobileNo,
            ConsigneeEmailId,
            ConsigneeGstTinNo,
            VehicleNo,
            IsPodUploaded,
            DocketDateTime,
            PfmLocationId,
            IsPodForward,
            IsBookedByBa,
            BookedById,
            IsPickupThroughSameVehicle,
            IsDeliveryThroughSameVehicle,
            VendorTypeId,
            TotalCubic,
            GstExemptionDeclarationFileName,
            OrderNo,
			PincodeId,
			 IsAppointment,  -- Add this line
			 AppointmentDate
        )
        SELECT DocketId,
               Remarks,
               PickupDeliveryTypeId,
               LoadTypeId,
               IndustryId,
               DivisionId,
               IsLocal,
               IsOda,
               IsDeferment,
               IsVolumetric,
               IsPartVolumetric,
               IsCod,
               IsDacc,
               IsPermit,
               IsMultiPickup,
               IsMultiDelivery,
               MotherDocketId,
               IsCarrierRisk,
               PolicyNo,
               PolicyDate,
               ModvatCovers,
               InternalCovers,
               CustomerReferenceDate,
               CustomerGatepassNo,
               CustomerDeliveryNo,
               PrivateMark,
               TPNo,
               EntrysheetNo,
               ObdNo,
               EngineNo,
               ModelNo,
               GpsNo,
               ChassisNo,
               PermitReceivedAt,
               PermitNo,
               PermitDate,
               PermitValidityDate,
               PermitReceivedDate,
               CftRatio,
               ServiceTaxRegisterNo,
               LocalServiceTaxRegisterNo,
               ConsignorId,
               ConsignorName,
               ConsignorAddressId,
               ConsignorAddress1,
               ConsignorAddress2,
               ConsignorCityId,
               ConsignorPincode,
               ConsignorMobileNo,
               ConsignorEmailId,
               ISNULL(ConsignorGstTinNo, ''),
               ConsigneeId,
               ConsigneeName,
               ConsigneeAddressId,
               ConsigneeAddress1,
               ConsigneeAddress2,
               ConsigneeCityId,
               ConsigneePincode,
               ConsigneeMobileNo,
               ConsigneeEmailId,
               ISNULL(ConsigneeGstTinNo, ''),
               VehicleNo,
               IsPodUploaded,
               DocketDateTime,
               ToLocationId,
               0,
               @IsBookedByBa,
               CASE
                   WHEN @IsBookedByBa = 1 THEN
                       @BookedById
                   ELSE
                       EntryBy
               END,
               IsPickupThroughSameVehicle,
               IsDeliveryThroughSameVehicle,
               VendorTypeId,
               TotalCubic,
               GstExemptionDeclarationFileName,
               OrderNo,
			   PincodeId,
			    ISNULL(IsAppointment, 0),
				AppointmentDate
        FROM @tblDocket;

        INSERT INTO dbo.CL_Docket_Charge
        (
            DocketId,
            ContractCustomerId,
            ContractId,
            FreightContractId,
            ProductTypeId,
            PackagingTypeId,
            FtlTypeId,
            RateTypeId,
            Freight,
            FreightRate,
            SubTotal,
            TaxTotal,
            GrandTotal,
            TaxPercentageTotal,
            DeclarationFileName,
            GstSacId,
            GstServiceTypeId,
            BillingStateId,
            GstStateId,
            GstTinNo,
            IsRcm,
            IsInterState,
            GstAmount,
            IsBillingPartyGstPayer,
            GstPaidById,
            CompanyGstTinNo,
            PartyGstId,
            CompanyGstId,
            VendorId,
            VendorGrandTotal,
            IsBulky,
            BulkyAmount
        )
        SELECT DocketId,
               ContractCustomerId,
               ContractId,
               FreightContractId,
               ProductTypeId,
               PackagingTypeId,
               FtlTypeId,
               RateTypeId,
               Freight,
               FreightRate,
               SubTotal,
               TaxTotal,
               GrandTotal,
               TaxPercentageTotal,
               DeclarationFileName,
               GstSacId,
               GstServiceTypeId,
               BillingStateId,
               GstStateId,
               GstTinNo,
               IsRcm,
               IsInterState,
               GstAmount,
               IsBillingPartyGstPayer,
               ServiceTaxPayerId,
               CompanyGstTinNo,
               PartyGstId,
               CompanyGstId,
               VendorId,
               VendorGrandTotal,
               IsBulky,
               BulkyAmount
        FROM @tblDocket;

        INSERT INTO dbo.CL_Docket_Document
        (
            DocketId,
            StateDocumentId,
            DocumentNo
        )
        SELECT DocketId,
               StateDocumentId,
               DocumentNo
        FROM @tblDocketDocument;

        INSERT INTO dbo.CL_Docket_Invoice
        (
            DocketId,
            InvoiceId,
            InvoiceNo,
            InvoiceDate,
            TypeOfPackage,
            Length,
            Breadth,
            Height,
            InvoiceAmount,
            Packages,
            VolumetricWeight,
            ActualWeight,
            ChargedWeight,
            EwayBillNo,
            EwayBillIssueDate,
            EwayBillExpiryDate
        )
        SELECT DocketId,
               --( SELECT    COALESCE(MAX(InvoiceId), 0)          
               --  FROM      dbo.CL_Docket_Invoice          
               --) + ROW_NUMBER() OVER ( ORDER BY 1 / 0 ) ,          
               --( ROW_NUMBER() OVER ( ORDER BY ( SELECT          
               --        1          
               --                               ) ) ) ,          
               InvoiceId,
               InvoiceNo,
               InvoiceDate,
               TypeOfPackage,
               Length,
               Breadth,
               Height,
               InvoiceAmount,
               Packages,
               VolumetricWeight,
               ActualWeight,
               ChargedWeight,
               EwayBillNo,
               EwayBillIssueDate,
               EwayBillExpiryDate
        FROM @tblDocketInvoice;

        INSERT INTO dbo.CL_Docket_Invoice_Part
        (
            DocketId,
            InvoiceId,
            PartId,
            PartName,
            Quantity,
            PartAmount,
            IsCod,
            PackingTypeId,
            ReferenceNo
        )
        SELECT DocketId,
               InvoiceId,
               PartId,
               PartName,
               Quantity,
               PartAmount,
               IsCod,
               PackingTypeId,
               ReferenceNo
        FROM @tblDocketInvoicePart
        WHERE PartId > 0;

        INSERT INTO dbo.CL_Docket_Charge_Detail
        (
            DocketId,
            ChargeCode,
            ChargeRateTypeId,
            ChargeAmount
        )
        SELECT DocketId,
               ChargeCode,
               ChargeRateTypeId,
               ChargeAmount
        FROM @tblDocketChargeDetail
        WHERE ChargeAmount > 0;

        INSERT INTO dbo.CL_Docket_Tax_Detail
        (
            DocketId,
            TaxCode,
            TaxAmount
        )
        SELECT DocketId,
               TaxCode,
               TaxAmount
        FROM @tblDocketTaxDetail
        WHERE TaxAmount > 0;

        DECLARE @DeliveryProcessId TINYINT = 0;

        SELECT @DeliveryProcessId = CONVERT(TINYINT, RuleValue)
        FROM dbo.CL_Master_Rules
        WHERE ModuleId = 1
              AND RuleId = 60;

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
        SELECT DocketId,
               '.',
               ToLocationId,
               Packages,
               ActualWeight,
               ChargedWeight,
               CASE
                   WHEN D.IsOld = 0 THEN
                       CASE
                           WHEN D.IsLocal = 0 THEN
                               @CurrentLocationId
                           ELSE
                               D.ToLocationId
                       END
                   ELSE
                       D.ToLocationId
               END,
               CASE
                   WHEN D.IsOld = 0 THEN
                       CASE
                           WHEN D.IsLocal = 0 THEN
                               'Available For LS/MF @ ' +
                               (
                                   SELECT LocationCode
                                   FROM dbo.CL_Master_Location
                                   WHERE LocationId = @CurrentLocationId
                               )
                           ELSE
                               'Available For DRS @ ' +
                               (
                                   SELECT LocationCode
                                   FROM dbo.CL_Master_Location
                                   WHERE LocationId = @CurrentLocationId
                               )
                       END
                   ELSE
                       'Available For Delivery MR @' +
                       (
                           SELECT LocationCode
                           FROM dbo.CL_Master_Location
                           WHERE LocationId = D.ToLocationId
                       )
               END,
               CASE
                   WHEN D.IsOld = 0 THEN
                       CASE
                           WHEN D.IsLocal = 0 THEN
                               'Booking Stock'
                           ELSE
                               'Delivery Stock'
                       END
                   ELSE
                       'Delivery Stock'
               END,
               CASE
                   WHEN D.IsOld = 0 THEN
                       CASE
                           WHEN D.IsLocal = 0 THEN
                               0
                           ELSE
                               D.Packages
                       END
                   ELSE
                       0
               END,
               CASE
                   WHEN D.IsOld = 0 THEN
                       CASE
                           WHEN D.IsLocal = 0 THEN
                               0
                           ELSE
                               D.ActualWeight
                       END
                   ELSE
                       0
               END,
               CASE
                   WHEN D.IsOld = 0 THEN
                       CASE
                           WHEN D.IsLocal = 0 THEN
                               1
                           ELSE
                               4
                       END
                   ELSE
                       4
               END,
               CASE
                   WHEN D.IsOld = 0 THEN
                       CASE
                           WHEN D.IsLocal = 0 THEN
                               1
                           ELSE
                               4
                       END
                   ELSE
                       4
               END,
               CASE
                   WHEN D.IsOld = 0 THEN
                       CASE
                           WHEN D.IsLocal = 0 THEN
                               1
                           ELSE
                               8
                       END
                   ELSE
                       8
               END,
               CASE
                   WHEN D.IsLocal = 1 THEN
                       D.DocketDate
                   ELSE
                       NULL
               END,
               CASE
                   WHEN D.IsLocal = 1 THEN
                       @DeliveryProcessId
                   ELSE
                       0
               END,
               IsAvailableForDRS,
               ISNULL(IsDelivered, 0)
        FROM @tblDocket D;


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
        SELECT DocketId,
               '.',
               DocketDateTime,
               'Docket Booking',
               GETDATE(),
               @CurrentLocationId,
               0
        FROM @tblDocket D;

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
        SELECT DocketId,
               '.',
               DocketDateTime,
               CASE
                   WHEN D.IsOld = 0 THEN
                       CASE
                           WHEN D.IsLocal = 0 THEN
                               'Available For LS/MF @ ' +
                               (
                                   SELECT LocationCode
                                   FROM dbo.CL_Master_Location
                                   WHERE LocationId = @CurrentLocationId
                               )
                           ELSE
                               'Available For DRS @ ' +
                               (
                                   SELECT LocationCode
                                   FROM dbo.CL_Master_Location
                                   WHERE LocationId = @CurrentLocationId
                               )
                       END
                   ELSE
                       'Available For Delivery MR @' +
                       (
                           SELECT LocationCode
                           FROM dbo.CL_Master_Location
                           WHERE LocationId = D.ToLocationId
                       )
               END,
               GETDATE(),
               @CurrentLocationId,
               CASE
                   WHEN D.IsOld = 0 THEN
                       CASE
                           WHEN D.IsLocal = 0 THEN
                               1
                           ELSE
                               8
                       END
                   ELSE
                       8
               END
        FROM @tblDocket D;


        --History Table Insert          
        DECLARE @HistoryId BIGINT;
        SET @HistoryId =
        (
            SELECT ISNULL(MAX(HistoryId), 0) + 1 FROM dbo.CL_Docket_History
        );

        INSERT INTO dbo.CL_Docket_History
        (
            HistoryId,
            DocketId,
            DocketNo,
            DocketDate,
            FromLocationId,
            ToLocationId,
            FromCityId,
            ToCityId,
            TransportModeId,
            PaybasId,
            Edd,
            Packages,
            ActualWeight,
            ChargedWeight,
            BusinessTypeId,
            ServiceTypeId,
            BillLocationId,
            CustomerReferenceNo,
            EntryBy,
            EntryDate,
            IsOld,
            CompanyId
        )
        SELECT @HistoryId,
               DocketId,
               DocketNo,
               DocketDate,
               FromLocationId,
               ToLocationId,
               FromCityId,
               ToCityId,
               TransportModeId,
               PaybasId,
               Edd,
               Packages,
               ActualWeight,
               ChargedWeight,
               BusinessTypeId,
               ServiceTypeId,
               BillLocationId,
               CustomerReferenceNo,
               EntryBy,
               EntryDate,
               IsOld,
               CompanyId
        FROM @tblDocket;

        INSERT INTO dbo.CL_Docket_Detail_History
        (
            HistoryId,
            DocketId,
            Remarks,
            PickupDeliveryTypeId,
            LoadTypeId,
            IndustryId,
            DivisionId,
            IsLocal,
            IsOda,
            IsDeferment,
            IsVolumetric,
            IsPartVolumetric,
            IsCod,
            IsDacc,
            IsPermit,
            IsMultiPickup,
            IsMultiDelivery,
            MotherDocketId,
            IsCarrierRisk,
            PolicyNo,
            PolicyDate,
            ModvatCovers,
            InternalCovers,
            CustomerReferenceDate,
            CustomerGatepassNo,
            CustomerDeliveryNo,
            PrivateMark,
            TPNo,
            EntrysheetNo,
            ObdNo,
            EngineNo,
            ModelNo,
            GpsNo,
            ChassisNo,
            PermitReceivedAt,
            PermitNo,
            PermitDate,
            PermitValidityDate,
            PermitReceivedDate,
            CftRatio,
            ServiceTaxRegisterNo,
            LocalServiceTaxRegisterNo,
            ConsignorId,
            ConsignorName,
            ConsignorAddressId,
            ConsignorAddress1,
            ConsignorAddress2,
            ConsignorCityId,
            ConsignorPincode,
            ConsignorMobileNo,
            ConsignorEmailId,
            ConsignorGstTinNo,
            ConsigneeId,
            ConsigneeName,
            ConsigneeAddressId,
            ConsigneeAddress1,
            ConsigneeAddress2,
            ConsigneeCityId,
            ConsigneePincode,
            ConsigneeMobileNo,
            ConsigneeEmailId,
            ConsigneeGstTinNo,
            VehicleNo,
            IsPodUploaded,
            DocketDateTime,
            PfmLocationId,
            IsPodForward,
            IsBookedByBa,
            BookedById,
            IsPickupThroughSameVehicle,
            IsDeliveryThroughSameVehicle,
            VendorTypeId,
            TotalCubic,
			  IsAppointment  -- Add this line
        )
        SELECT @HistoryId,
               DocketId,
               Remarks,
               PickupDeliveryTypeId,
               LoadTypeId,
               IndustryId,
               DivisionId,
               IsLocal,
               IsOda,
               IsDeferment,
               IsVolumetric,
               IsPartVolumetric,
               IsCod,
               IsDacc,
               IsPermit,
               IsMultiPickup,
               IsMultiDelivery,
               MotherDocketId,
               IsCarrierRisk,
               PolicyNo,
               PolicyDate,
               ModvatCovers,
               InternalCovers,
               CustomerReferenceDate,
               CustomerGatepassNo,
               CustomerDeliveryNo,
               PrivateMark,
               TPNo,
               EntrysheetNo,
               ObdNo,
               EngineNo,
               ModelNo,
               GpsNo,
               ChassisNo,
               PermitReceivedAt,
               PermitNo,
               PermitDate,
               PermitValidityDate,
               PermitReceivedDate,
               CftRatio,
               ServiceTaxRegisterNo,
               LocalServiceTaxRegisterNo,
               ConsignorId,
               ConsignorName,
               ConsignorAddressId,
               ConsignorAddress1,
               ConsignorAddress2,
               ConsignorCityId,
               ConsignorPincode,
               ConsignorMobileNo,
               ConsignorEmailId,
               ISNULL(ConsignorGstTinNo, ''),
               ConsigneeId,
               ConsigneeName,
               ConsigneeAddressId,
               ConsigneeAddress1,
               ConsigneeAddress2,
               ConsigneeCityId,
               ConsigneePincode,
               ConsigneeMobileNo,
               ConsigneeEmailId,
               ISNULL(ConsigneeGstTinNo, ''),
               VehicleNo,
               IsPodUploaded,
               DocketDateTime,
               ToLocationId,
               0,
               @IsBookedByBa,
               CASE
                   WHEN @IsBookedByBa = 1 THEN
                       @BookedById
                   ELSE
                       EntryBy
               END,
               IsPickupThroughSameVehicle,
               IsDeliveryThroughSameVehicle,
               VendorTypeId,
               TotalCubic,
			   ISNULL(IsAppointment, 0) 
        FROM @tblDocket;

        INSERT INTO dbo.CL_Docket_Charge_History
        (
            HistoryId,
            DocketId,
            ContractCustomerId,
            ContractId,
            FreightContractId,
            ProductTypeId,
            PackagingTypeId,
            FtlTypeId,
            RateTypeId,
            Freight,
            FreightRate,
            SubTotal,
            TaxTotal,
            GrandTotal,
            TaxPercentageTotal,
            DeclarationFileName,
            GstSacId,
            GstServiceTypeId,
            BillingStateId,
            GstStateId,
            GstTinNo,
            IsRcm,
            IsInterState,
            GstAmount,
            IsBillingPartyGstPayer,
            GstPaidById,
            CompanyGstTinNo,
            PartyGstId,
            CompanyGstId,
            VendorId,
            VendorGrandTotal,
            IsBulky,
            BulkyAmount
        )
        SELECT @HistoryId,
               DocketId,
               ContractCustomerId,
               ContractId,
               FreightContractId,
               ProductTypeId,
               PackagingTypeId,
               FtlTypeId,
               RateTypeId,
               Freight,
               FreightRate,
               SubTotal,
               TaxTotal,
               GrandTotal,
               TaxPercentageTotal,
               DeclarationFileName,
               GstSacId,
               GstServiceTypeId,
               BillingStateId,
               GstStateId,
               GstTinNo,
               IsRcm,
               IsInterState,
               GstAmount,
               IsBillingPartyGstPayer,
               ServiceTaxPayerId,
               CompanyGstTinNo,
               PartyGstId,
               CompanyGstId,
               VendorId,
               VendorGrandTotal,
               IsBulky,
               BulkyAmount
        FROM @tblDocket;

        INSERT INTO dbo.CL_Docket_Document_History
        (
            HistoryId,
            DocketId,
            StateDocumentId,
            DocumentNo
        )
        SELECT @HistoryId,
               DocketId,
               StateDocumentId,
               DocumentNo
        FROM @tblDocketDocument;

        INSERT INTO dbo.CL_Docket_Invoice_History
        (
            HistoryId,
            DocketId,
            InvoiceId,
            InvoiceNo,
            InvoiceDate,
            TypeOfPackage,
            Length,
            Breadth,
            Height,
            InvoiceAmount,
            Packages,
            VolumetricWeight,
            ActualWeight,
            ChargedWeight,
            EwayBillNo,
            EwayBillIssueDate,
            EwayBillExpiryDate
        )
        SELECT @HistoryId,
               DocketId,
               --( SELECT    COALESCE(MAX(InvoiceId), 0)          
               --  FROM      dbo.CL_Docket_Invoice          
               --) + ROW_NUMBER() OVER ( ORDER BY 1 / 0 ) ,          
               --( ROW_NUMBER() OVER ( ORDER BY ( SELECT          
               --                                  1          
               --                               ) ) ) ,          
               InvoiceId,
               InvoiceNo,
               InvoiceDate,
               TypeOfPackage,
               Length,
               Breadth,
               Height,
               InvoiceAmount,
               Packages,
               VolumetricWeight,
               ActualWeight,
               ChargedWeight,
               EwayBillNo,
               EwayBillIssueDate,
               EwayBillExpiryDate
        FROM @tblDocketInvoice;

        INSERT INTO dbo.CL_Docket_Invoice_Part_History
        (
            HistoryId,
            DocketId,
            InvoiceId,
            PartId,
            PartName,
            Quantity,
            PartAmount,
            IsCod,
            PackingTypeId,
            ReferenceNo
        )
        SELECT @HistoryId,
               DocketId,
               InvoiceId,
               PartId,
               PartName,
               Quantity,
               PartAmount,
               IsCod,
               PackingTypeId,
               ReferenceNo
        FROM @tblDocketInvoicePart
        WHERE PartId > 0;

        INSERT INTO dbo.CL_Docket_Charge_Detail_History
        (
            HistoryId,
            DocketId,
            ChargeCode,
            ChargeRateTypeId,
            ChargeAmount
        )
        SELECT @HistoryId,
               DocketId,
               ChargeCode,
               ChargeRateTypeId,
               ChargeAmount
        FROM @tblDocketChargeDetail
        WHERE ChargeAmount > 0;

        INSERT INTO dbo.CL_Docket_Tax_Detail_History
        (
            HistoryId,
            DocketId,
            TaxCode,
            TaxAmount
        )
        SELECT @HistoryId,
               DocketId,
               TaxCode,
               TaxAmount
        FROM @tblDocketTaxDetail
        WHERE TaxAmount > 0;

        INSERT INTO dbo.CL_Docket_Summary_History
        (
            HistoryId,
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
            IsDelivered
        )
        SELECT @HistoryId,
               DocketId,
               '.',
               ToLocationId,
               Packages,
               ActualWeight,
               ChargedWeight,
               CASE
                   WHEN D.IsOld = 0 THEN
                       CASE
                           WHEN D.IsLocal = 0 THEN
                               @CurrentLocationId
                           ELSE
                               D.ToLocationId
                       END
                   ELSE
                       D.ToLocationId
               END,
               CASE
                   WHEN D.IsOld = 0 THEN
                       CASE
                           WHEN D.IsLocal = 0 THEN
                               'Available For LS/MF @ ' +
                               (
                                   SELECT LocationCode
                                   FROM dbo.CL_Master_Location
                                   WHERE LocationId = @CurrentLocationId
                               )
                           ELSE
                               'Available For DRS @ ' +
                               (
                                   SELECT LocationCode
                                   FROM dbo.CL_Master_Location
                                   WHERE LocationId = @CurrentLocationId
                               )
                       END
                   ELSE
                       'Available For Delivery MR @' +
                       (
                           SELECT LocationCode
                           FROM dbo.CL_Master_Location
                           WHERE LocationId = D.ToLocationId
                       )
               END,
               CASE
                   WHEN D.IsOld = 0 THEN
                       CASE
                           WHEN D.IsLocal = 0 THEN
                               'Booking Stock'
                           ELSE
                               'Delivery Stock'
                       END
                   ELSE
                       'Delivery Stock'
               END,
               CASE
                   WHEN D.IsOld = 0 THEN
                       CASE
                           WHEN D.IsLocal = 0 THEN
                               0
                           ELSE
                               D.Packages
                       END
                   ELSE
                       0
               END,
               CASE
                   WHEN D.IsOld = 0 THEN
                       CASE
                           WHEN D.IsLocal = 0 THEN
                               0
                           ELSE
                               D.ActualWeight
                       END
                   ELSE
                       0
               END,
               CASE
                   WHEN D.IsOld = 0 THEN
                       CASE
                           WHEN D.IsLocal = 0 THEN
                               1
                           ELSE
                               4
                       END
                   ELSE
                       4
               END,
               CASE
                   WHEN D.IsOld = 0 THEN
                       CASE
                           WHEN D.IsLocal = 0 THEN
                               1
                           ELSE
                               4
                       END
                   ELSE
                       4
               END,
               CASE
                   WHEN D.IsOld = 0 THEN
                       CASE
                           WHEN D.IsLocal = 0 THEN
                               1
                           ELSE
                               8
                       END
                   ELSE
                       8
               END,
               CASE
                   WHEN D.IsLocal = 1 THEN
                       D.DocketDate
                   ELSE
                       NULL
               END,
               CASE
                   WHEN D.IsLocal = 1 THEN
                       @DeliveryProcessId
                   ELSE
                       0
               END,
               ISNULL(D.IsDelivered, 0)
        FROM @tblDocket D;

        --History Table Insert Over          


        DECLARE @VehicleNo NVARCHAR(50) =
                (
                    SELECT VehicleNo FROM @tblDocket
                );

        DECLARE @CreateTripsheet BIT =
                (
                    SELECT CASE
                               WHEN RuleValue = 'Y' THEN
                                   1
                               ELSE
                                   0
                           END
                    FROM dbo.CL_Master_Rules
                    WHERE ModuleId = 1
                          AND RuleId = 50
                );
        IF @VehicleNo IS NOT NULL
           AND @VehicleNo <> ''
           AND @CreateTripsheet = 1
        BEGIN

            DECLARE @tblTripsheetHeader TABLE
            (
                [CompanyId] [TINYINT],
                [TripsheetId] [BIGINT],
                [TripsheetNo] [VARCHAR](25),
                [TripsheetDate] [DATE],
                [TripsheetTime] [TIME],
                [TripsheetDateTime] [DATETIME],
                [ManualTripsheetNo] [NVARCHAR](50),
                [StartLocationId] [SMALLINT],
                [StartLocation] [VARCHAR](10),
                [EndLocationId] [SMALLINT],
                [Category] [TINYINT],
                [SubCategory] [TINYINT],
                [CustomerId] [SMALLINT],
                [VehicleId] [SMALLINT],
                [StartKm] [INT],
                [FromCityId] [SMALLINT],
                [ToCityId] [SMALLINT],
                [RouteId] [INT],
                [DriverBalance] [NUMERIC](18, 2),
                [IsThcAttached] [BIT],
                [IsFuelSlipProvided] [BIT],
                [EntryBy] [SMALLINT],
                [EntryDate] [DATETIME],
                [FirstDriverName] [NVARCHAR](50),
                [FirstDriverMobileNo] [NVARCHAR](15),
                [FirstDriverLicenseNo] [NVARCHAR](25),
                [FirstDriverLicenseIssueBy] [NVARCHAR](50),
                [FirstDriverLicenseValidityDate] [DATE],
                [SecondDriverName] [NVARCHAR](50),
                [SecondDriverMobileNo] [NVARCHAR](15),
                [SecondDriverLicenseNo] [NVARCHAR](25),
                [SecondDriverLicenseIssueBy] [NVARCHAR](50),
                [SecondDriverLicenseValidityDate] [DATE],
                [TransitTimeHour] [TINYINT],
                [TransitTimeMinute] [TINYINT],
                [CheckListCheckedBy] [NVARCHAR](25),
                [CheckListCheckedDate] [DATE],
                [CheckListApprovedBy] [NVARCHAR](25),
                [CheckListApprovedDate] [DATE],
                [EndKm] [INT],
                [OpCloseStatus] [BIT],
                [FinCloseStatus] [BIT],
                [OpCloseDateTime] [DATETIME],
                [FinCloseDateTime] [DATETIME],
                [PreparedBy] [NVARCHAR](50),
                [CheckedBy] [NVARCHAR](50),
                [ApprovedBy] [NVARCHAR](50),
                [AuditedBy] [NVARCHAR](50),
                [DriverSettlementStatus] [BIT],
                [FirstDriverId] [SMALLINT],
                [SecondDriverId] [SMALLINT],
                [IsBilled] [BIT],
                [UseFuelCard] [BIT],
                [UseCashCard] [BIT],
                [AdvancePlace] [NVARCHAR](50),
                [AdvanceDate] [DATE],
                [AdvanceAmount] [NUMERIC](12, 2),
                [AdvanceLocationId] [SMALLINT],
                [AdvanceLocationCode] [VARCHAR](10),
                [AdvancePaidBy] [NVARCHAR](50),
                [FinYear] [VARCHAR](4),
                [AdvanceCardId] [SMALLINT],
                [DocketDetails] [NVARCHAR](MAX)
            );

            DECLARE @tblTripsheetDocketDetails TABLE
            (
                DocketId BIGINT
            );

            DECLARE @XmlTripsheet XML;
            DECLARE @XMLTripsheetDocketDetail XML;

            INSERT INTO @tblTripsheetHeader
            (
                CompanyId,
                TripsheetId,
                TripsheetNo,
                TripsheetDate,
                TripsheetTime,
                TripsheetDateTime,
                ManualTripsheetNo,
                StartLocationId,
                StartLocation,
                EndLocationId,
                Category,
                SubCategory,
                CustomerId,
                VehicleId,
                StartKm,
                FromCityId,
                ToCityId,
                RouteId,
                DriverBalance,
                IsThcAttached,
                IsFuelSlipProvided,
                EntryBy,
                EntryDate,
                FirstDriverName,
                FirstDriverMobileNo,
                FirstDriverLicenseNo,
                FirstDriverLicenseIssueBy,
                FirstDriverLicenseValidityDate,
                SecondDriverName,
                SecondDriverMobileNo,
                SecondDriverLicenseNo,
                SecondDriverLicenseIssueBy,
                SecondDriverLicenseValidityDate,
                TransitTimeHour,
                TransitTimeMinute,
                CheckListCheckedBy,
                CheckListCheckedDate,
                CheckListApprovedBy,
                CheckListApprovedDate,
                EndKm,
                OpCloseStatus,
                FinCloseStatus,
                OpCloseDateTime,
                FinCloseDateTime,
                PreparedBy,
                CheckedBy,
                ApprovedBy,
                AuditedBy,
                DriverSettlementStatus,
                FirstDriverId,
                SecondDriverId,
                IsBilled,
                UseFuelCard,
                UseCashCard,
                AdvancePlace,
                AdvanceDate,
                AdvanceAmount,
                AdvanceLocationId,
                AdvanceLocationCode,
                AdvancePaidBy,
                FinYear,
                AdvanceCardId,
                DocketDetails
            )
            SELECT D.CompanyId,                     -- CompanyId - tinyint          
                   0,                               -- TripsheetId - bigint          
                   '',                              -- TripsheetNo - varchar(25)          
                   CONVERT(DATE, D.DocketDateTime), -- TripsheetDate - date          
                   CONVERT(TIME, D.DocketDateTime), -- TripsheetTime - time          
                   D.DocketDateTime,
                   'NA',                            -- ManualTripsheetNo - nvarchar(50)          
                   D.FromLocationId,                -- StartLocationId - smallint          
                   (
                       SELECT LocationCode
                       FROM dbo.CL_Master_Location
                       WHERE LocationId = D.FromLocationId
                   ),                               -- StartLocation - varchar(10)          
                   D.ToLocationId,                  -- EndLocationId - smallint          
                   0,                               -- Category - tinyint          
                   NULL,                            -- SubCategory - tinyint          
                   CDC.ContractCustomerId,          -- CustomerId - smallint          
                   (
                       SELECT VehicleId FROM dbo.CL_Master_Vehicle WHERE VehicleNo = D.VehicleNo
                   ),                               -- VehicleId - smallint          
                   (
                       SELECT StartKm FROM dbo.CL_Master_Vehicle WHERE VehicleNo = D.VehicleNo
                   ),                               -- StartKm - int          
                   D.FromCityId,                    -- FromCityId - smallint          
                   D.ToCityId,                      -- ToCityId - smallint          
                   NULL,                            -- RouteId - int          
                   0,                               -- DriverBalance - numeric          
                   0,                               -- IsThcAttached - bit          
                   0,                               -- IsFuelSlipProvided - bit          
                   D.EntryBy,                       -- EntryBy - smallint          
                   GETDATE(),                       -- EntryDate - datetime          
                   '',                              -- FirstDriverName - nvarchar(50)          
                   '',                              -- FirstDriverMobileNo - nvarchar(15)          
                   '',                              -- FirstDriverLicenseNo - nvarchar(25)          
                   '',                              -- FirstDriverLicenseIssueBy - nvarchar(50)          
                   GETDATE(),                       -- FirstDriverLicenseValidityDate - date          
                   '',                              -- SecondDriverName - nvarchar(50)          
                   '',                              -- SecondDriverMobileNo - nvarchar(15)          
                   '',                              -- SecondDriverLicenseNo - nvarchar(25)          
                   '',                              -- SecondDriverLicenseIssueBy - nvarchar(50)          
                   NULL,                            -- SecondDriverLicenseValidityDate - date          
                   0,                               -- TransitTimeHour - tinyint          
                   0,                               -- TransitTimeMinute - tinyint          
                   NULL,                            -- CheckListCheckedBy - nvarchar(25)          
                   NULL,                            -- CheckListCheckedDate - date          
                   NULL,                            -- CheckListApprovedBy - nvarchar(25)          
                   NULL,                            -- CheckListApprovedDate - date          
                   0,                               -- EndKm - int          
                   0,                               -- OpCloseStatus - bit          
                   0,                               -- FinCloseStatus - bit          
                   NULL,                            -- OpCloseDateTime - datetime          
                   NULL,                            -- FinCloseDateTime - datetime          
                   NULL,                            -- PreparedBy - nvarchar(50)          
                   NULL,                            -- CheckedBy - nvarchar(50)          
                   NULL,                            -- ApprovedBy - nvarchar(50)          
                   NULL,                            -- AuditedBy - nvarchar(50)          
                   0,                               -- DriverSettlementStatus - bit          
                   NULL,                            -- FirstDriverId - smallint          
                   NULL,                            -- SecondDriverId - smallint          
                   0,                               -- IsBilled - bit          
                   0,                               -- UseFuelCard - bit          
                   0,                               -- UseCashCard - bit          
                   '',                              -- AdvancePlace - nvarchar(50)          
                   NULL,                            -- AdvanceDate - date          
                   0,                               -- AdvanceAmount - numeric          
                   0,                               -- AdvanceLocationId - smallint          
                   '',                              -- AdvanceLocationCode - varchar(10)          
                   '',                              -- AdvancePaidBy - nvarchar(50)          
                   '',                              -- FinYear - varchar(4)          
                   0,                               -- AdvanceCardId - smallint          
                   ''
            FROM @tblDocket D
                INNER JOIN dbo.CL_Docket_Charge CDC
                    ON CDC.DocketId = D.DocketId;


            INSERT INTO @tblTripsheetDocketDetails
            (
                DocketId
            )
            VALUES
            (
                (
                    SELECT DocketId FROM @tblDocket
                ) -- DocketId - bigint          
                );

            SET @XmlTripsheet =
            (
                SELECT * FROM @tblTripsheetHeader FOR XML PATH('Tripsheet')
            );

            SET @XMLTripsheetDocketDetail =
            (
                SELECT * FROM @tblTripsheetDocketDetails FOR XML PATH('DocketDetail')
            );

            SET @XmlTripsheet.modify('insert sql:variable("@XMLTripsheetDocketDetail") as first into (/Tripsheet/DocketDetails)[1]');

            EXEC dbo.Usp_Tripsheet_Insert @XmlTripsheet,
                                          @Id OUTPUT,
                                          @No OUTPUT,
                                          @IsSuccessfull OUTPUT;

        END;

        DECLARE @DocketId BIGINT,
                @EmailId VARCHAR(100),
                @ConsignorId BIGINT;

        SELECT @DocketId = DocketId
        FROM @tblDocket;

        INSERT INTO CL_Docket_Status_Trn
        (
            DocketId,
            StatueDate,
            Status,
            Remarks,
            EntryDate,
            EntryBy,
            IsActive
        )
        SELECT DocketId,
               DocketDate,
               1,
               'Booked',
               GETDATE(),
               EntryBy,
               1
        FROM CL_Docket
        WHERE DocketId = @DocketId;

        SELECT @ConsignorId = detail.ConsignorId,
               @EmailId = ISNULL(Customer.EmailId1, '')
        FROM CL_Docket docket
            INNER JOIN CL_Docket_Detail detail
                ON detail.DocketId = docket.DocketId
            INNER JOIN CL_Master_Customer Customer
                ON Customer.CustomerId = detail.ConsigneeId
        WHERE docket.DocketId = @DocketId;

        --if @ConsignorId in(2, 5) --and @EmailId <> ''          
        --begin          
        --EXEC CL_Docket_Email @DocketId, 'Booked';
        --end          

		EXEC CL_Docket_Email @DocketId

        IF (ISNULL(@IsUpload, 0) = 0)
        BEGIN
            SELECT DocketId AS DocumentId,
                   DocketNo AS DocumentNo,
                   @Id AS DocumentId2,
                   @No AS DocumentNo2,
                   1 AS IsSuccessfull
            FROM @tblDocket;
        END;

    END TRY
    BEGIN CATCH
        DECLARE @ErrorMessage NVARCHAR(MAX) = ERROR_MESSAGE();
        RAISERROR(@ErrorMessage, 16, 1);
    END CATCH;
END;

