-- CBU Check Sheet Tables and Stored Procedures
-- Updated to replace Signature with Photo

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CL_Scan_Cbu_CheckSheet]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[CL_Scan_Cbu_CheckSheet](
        [Id] [bigint] IDENTITY(1,1) NOT NULL,
        [DocumentId] [bigint] NOT NULL,
        [BarcodeNo] [nvarchar](100) NOT NULL,
        [ModelVariant] [nvarchar](200) NULL,
        [ModelColor] [nvarchar](100) NULL,
        [ChassisNoMatch] [bit] NULL,
        [ChassisNoRemark] [nvarchar](max) NULL,
        [EngineNoMatch] [bit] NULL,
        [EngineNoRemark] [nvarchar](max) NULL,
        [MfgDate] [date] NULL,
        [OdometerReading] [nvarchar](100) NULL,
        [HasScratches] [bit] NULL,
        [ScratchesRemark] [nvarchar](max) NULL,
        [HasDents] [bit] NULL,
        [DentsRemark] [nvarchar](max) NULL,
        [HasBrokenParts] [bit] NULL,
        [BrokenPartsRemark] [nvarchar](max) NULL,
        [HasPaintDamage] [bit] NULL,
        [PaintDamageRemark] [nvarchar](max) NULL,
        [HasSeatIssues] [bit] NULL,
        [SeatIssuesRemark] [nvarchar](max) NULL,
        [HasRust] [bit] NULL,
        [RustRemark] [nvarchar](max) NULL,
        [HasOilLeakage] [bit] NULL,
        [OilLeakageRemark] [nvarchar](max) NULL,
        [ConditionRemarks] [nvarchar](max) NULL,
        [HasHorn] [bit] NULL,
        [HornRemark] [nvarchar](max) NULL,
        [HasLights] [bit] NULL,
        [LightsRemark] [nvarchar](max) NULL,
        [HasProtectiveCovers] [bit] NULL,
        [ProtectiveCoversRemark] [nvarchar](max) NULL,
        [HasMissingPackaging] [bit] NULL,
        [MissingPackagingRemark] [nvarchar](max) NULL,
        [HasTyrePressure] [bit] NULL,
        [TyrePressureRemark] [nvarchar](max) NULL,
        [HasTyreConditionCuts] [bit] NULL,
        [TyreConditionCutsRemark] [nvarchar](max) NULL,
        [HasSareeGuardLegGuard] [bit] NULL,
        [SareeGuardLegGuardRemark] [nvarchar](max) NULL,
        [HasMirrors] [bit] NULL,
        [MirrorsRemark] [nvarchar](max) NULL,
        [HasToolKit] [bit] NULL,
        [ToolKitRemark] [nvarchar](max) NULL,
        [HasOwnerManual] [bit] NULL,
        [OwnerManualRemark] [nvarchar](max) NULL,
        [HasSpareKey] [bit] NULL,
        [SpareKeyRemark] [nvarchar](max) NULL,
        [HasPlateBracket] [bit] NULL,
        [PlateBracketRemark] [nvarchar](max) NULL,
        [HasIndicators] [bit] NULL,
        [IndicatorsRemark] [nvarchar](max) NULL,
        [HasInvoice] [bit] NULL,
        [InvoiceRemark] [nvarchar](max) NULL,
        [HasEwayBill] [bit] NULL,
        [EwayBillRemark] [nvarchar](max) NULL,
        [HasDespatchList] [bit] NULL,
        [DespatchListRemark] [nvarchar](max) NULL,
        [HasPdiClearance] [bit] NULL,
        [PdiClearanceRemark] [nvarchar](max) NULL,
        [DamageRecorded] [bit] NULL,
        [DamageDetails] [nvarchar](max) NULL,
        [PhotoPath] [nvarchar](255) NULL,
        [CreatedDate] [datetime] DEFAULT GETDATE(),
        [UpdatedDate] [datetime] NULL,
        [UserId] [int] NULL,
        PRIMARY KEY (DocumentId, BarcodeNo)
    )
END
ELSE
BEGIN
    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('CL_Scan_Cbu_CheckSheet') AND name = 'ConditionRemarks')
    BEGIN
        ALTER TABLE CL_Scan_Cbu_CheckSheet ADD [ConditionRemarks] [nvarchar](max) NULL;
    END

    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('CL_Scan_Cbu_CheckSheet') AND name = 'PhotoFile')
    AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('CL_Scan_Cbu_CheckSheet') AND name = 'PhotoPath')
    BEGIN
        EXEC sp_rename 'CL_Scan_Cbu_CheckSheet.PhotoFile', 'PhotoPath', 'COLUMN';
    END

    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('CL_Scan_Cbu_CheckSheet') AND name = 'SignatureFile')
    AND NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('CL_Scan_Cbu_CheckSheet') AND name = 'PhotoPath')
    BEGIN
        EXEC sp_rename 'CL_Scan_Cbu_CheckSheet.SignatureFile', 'PhotoPath', 'COLUMN';
    END
END
GO

CREATE OR ALTER PROCEDURE [dbo].[Usp_Api_UpsertCbuCheckSheet]
    @DocumentId BIGINT,
    @BarcodeNo NVARCHAR(100),
    @ModelVariant NVARCHAR(200) = NULL,
    @ModelColor NVARCHAR(100) = NULL,
    @ChassisNoMatch BIT = 0,
    @ChassisNoRemark NVARCHAR(MAX) = NULL,
    @EngineNoMatch BIT = 0,
    @EngineNoRemark NVARCHAR(MAX) = NULL,
    @MfgDate DATE = NULL,
    @OdometerReading NVARCHAR(100) = NULL,
    @HasScratches BIT = 0,
    @ScratchesRemark NVARCHAR(MAX) = NULL,
    @HasDents BIT = 0,
    @DentsRemark NVARCHAR(MAX) = NULL,
    @HasBrokenParts BIT = 0,
    @BrokenPartsRemark NVARCHAR(MAX) = NULL,
    @HasPaintDamage BIT = 0,
    @PaintDamageRemark NVARCHAR(MAX) = NULL,
    @HasSeatIssues BIT = 0,
    @SeatIssuesRemark NVARCHAR(MAX) = NULL,
    @HasRust BIT = 0,
    @RustRemark NVARCHAR(MAX) = NULL,
    @HasOilLeakage BIT = 0,
    @OilLeakageRemark NVARCHAR(MAX) = NULL,
    @ConditionRemarks NVARCHAR(MAX) = NULL,
    @HasHorn BIT = 0,
    @HornRemark NVARCHAR(MAX) = NULL,
    @HasLights BIT = 0,
    @LightsRemark NVARCHAR(MAX) = NULL,
    @HasProtectiveCovers BIT = 0,
    @ProtectiveCoversRemark NVARCHAR(MAX) = NULL,
    @HasMissingPackaging BIT = 0,
    @MissingPackagingRemark NVARCHAR(MAX) = NULL,
    @HasTyrePressure BIT = 0,
    @TyrePressureRemark NVARCHAR(MAX) = NULL,
    @HasTyreConditionCuts BIT = 0,
    @TyreConditionCutsRemark NVARCHAR(MAX) = NULL,
    @HasSareeGuardLegGuard BIT = 0,
    @SareeGuardLegGuardRemark NVARCHAR(MAX) = NULL,
    @HasMirrors BIT = 0,
    @MirrorsRemark NVARCHAR(MAX) = NULL,
    @HasToolKit BIT = 0,
    @ToolKitRemark NVARCHAR(MAX) = NULL,
    @HasOwnerManual BIT = 0,
    @OwnerManualRemark NVARCHAR(MAX) = NULL,
    @HasSpareKey BIT = 0,
    @SpareKeyRemark NVARCHAR(MAX) = NULL,
    @HasPlateBracket BIT = 0,
    @PlateBracketRemark NVARCHAR(MAX) = NULL,
    @HasIndicators BIT = 0,
    @IndicatorsRemark NVARCHAR(MAX) = NULL,
    @HasInvoice BIT = 0,
    @InvoiceRemark NVARCHAR(MAX) = NULL,
    @HasEwayBill BIT = 0,
    @EwayBillRemark NVARCHAR(MAX) = NULL,
    @HasDespatchList BIT = 0,
    @DespatchListRemark NVARCHAR(MAX) = NULL,
    @HasPdiClearance BIT = 0,
    @PdiClearanceRemark NVARCHAR(MAX) = NULL,
    @DamageRecorded BIT = 0,
    @DamageDetails NVARCHAR(MAX) = NULL,
    @PhotoPath NVARCHAR(255) = NULL,
    @UserId INT = 0
AS
BEGIN
    SET NOCOUNT ON;
    
    IF EXISTS (SELECT 1 FROM CL_Scan_Cbu_CheckSheet WHERE DocumentId = @DocumentId AND BarcodeNo = @BarcodeNo)
    BEGIN
        UPDATE CL_Scan_Cbu_CheckSheet SET
            ModelVariant = @ModelVariant, ModelColor = @ModelColor,
            ChassisNoMatch = @ChassisNoMatch, ChassisNoRemark = @ChassisNoRemark,
            EngineNoMatch = @EngineNoMatch, EngineNoRemark = @EngineNoRemark,
            MfgDate = @MfgDate, OdometerReading = @OdometerReading,
            HasScratches = @HasScratches, ScratchesRemark = @ScratchesRemark,
            HasDents = @HasDents, DentsRemark = @DentsRemark,
            HasBrokenParts = @HasBrokenParts, BrokenPartsRemark = @BrokenPartsRemark,
            HasPaintDamage = @HasPaintDamage, PaintDamageRemark = @PaintDamageRemark,
            HasSeatIssues = @HasSeatIssues, SeatIssuesRemark = @SeatIssuesRemark,
            HasRust = @HasRust, RustRemark = @RustRemark,
            HasOilLeakage = @HasOilLeakage, OilLeakageRemark = @OilLeakageRemark,
            ConditionRemarks = @ConditionRemarks,
            HasHorn = @HasHorn, HornRemark = @HornRemark,
            HasLights = @HasLights, LightsRemark = @LightsRemark,
            HasProtectiveCovers = @HasProtectiveCovers, ProtectiveCoversRemark = @ProtectiveCoversRemark,
            HasMissingPackaging = @HasMissingPackaging, MissingPackagingRemark = @MissingPackagingRemark,
            HasTyrePressure = @HasTyrePressure, TyrePressureRemark = @TyrePressureRemark,
            HasTyreConditionCuts = @HasTyreConditionCuts, TyreConditionCutsRemark = @TyreConditionCutsRemark,
            HasSareeGuardLegGuard = @HasSareeGuardLegGuard, SareeGuardLegGuardRemark = @SareeGuardLegGuardRemark,
            HasMirrors = @HasMirrors, MirrorsRemark = @MirrorsRemark,
            HasToolKit = @HasToolKit, ToolKitRemark = @ToolKitRemark,
            HasOwnerManual = @HasOwnerManual, OwnerManualRemark = @OwnerManualRemark,
            HasSpareKey = @HasSpareKey, SpareKeyRemark = @SpareKeyRemark,
            HasPlateBracket = @HasPlateBracket, PlateBracketRemark = @PlateBracketRemark,
            HasIndicators = @HasIndicators, IndicatorsRemark = @IndicatorsRemark,
            HasInvoice = @HasInvoice, InvoiceRemark = @InvoiceRemark,
            HasEwayBill = @HasEwayBill, EwayBillRemark = @EwayBillRemark,
            HasDespatchList = @HasDespatchList, DespatchListRemark = @DespatchListRemark,
            HasPdiClearance = @HasPdiClearance, PdiClearanceRemark = @PdiClearanceRemark,
            DamageRecorded = @DamageRecorded, DamageDetails = @DamageDetails,
            PhotoPath = ISNULL(@PhotoPath, PhotoPath),
            UpdatedDate = GETDATE(),
            UserId = @UserId
        WHERE DocumentId = @DocumentId AND BarcodeNo = @BarcodeNo;
    END
    ELSE
    BEGIN
        INSERT INTO CL_Scan_Cbu_CheckSheet (
            DocumentId, BarcodeNo, ModelVariant, ModelColor, ChassisNoMatch, ChassisNoRemark, EngineNoMatch, EngineNoRemark, MfgDate, OdometerReading,
            HasScratches, ScratchesRemark, HasDents, DentsRemark, HasBrokenParts, BrokenPartsRemark, HasPaintDamage, PaintDamageRemark, HasSeatIssues, SeatIssuesRemark, HasRust, RustRemark, HasOilLeakage, OilLeakageRemark,
            HasHorn, HornRemark, HasLights, LightsRemark, HasProtectiveCovers, ProtectiveCoversRemark, HasMissingPackaging, MissingPackagingRemark, HasTyrePressure, TyrePressureRemark, HasTyreConditionCuts, TyreConditionCutsRemark, HasSareeGuardLegGuard, SareeGuardLegGuardRemark, ConditionRemarks,
            HasMirrors, MirrorsRemark, HasToolKit, ToolKitRemark, HasOwnerManual, OwnerManualRemark, HasSpareKey, SpareKeyRemark, HasPlateBracket, PlateBracketRemark, HasIndicators, IndicatorsRemark,
            HasInvoice, InvoiceRemark, HasEwayBill, EwayBillRemark, HasDespatchList, DespatchListRemark, HasPdiClearance, PdiClearanceRemark,
            DamageRecorded, DamageDetails, PhotoPath, CreatedDate, UserId
        ) VALUES (
            @DocumentId, @BarcodeNo, @ModelVariant, @ModelColor, @ChassisNoMatch, @ChassisNoRemark, @EngineNoMatch, @EngineNoRemark, @MfgDate, @OdometerReading,
            @HasScratches, @ScratchesRemark, @HasDents, @DentsRemark, @HasBrokenParts, @BrokenPartsRemark, @HasPaintDamage, @PaintDamageRemark, @HasSeatIssues, @SeatIssuesRemark, @HasRust, @RustRemark, @HasOilLeakage, @OilLeakageRemark,
            @HasHorn, @HornRemark, @HasLights, @LightsRemark, @HasProtectiveCovers, @ProtectiveCoversRemark, @HasMissingPackaging, @MissingPackagingRemark, @HasTyrePressure, @TyrePressureRemark, @HasTyreConditionCuts, @TyreConditionCutsRemark, @HasSareeGuardLegGuard, @SareeGuardLegGuardRemark, @ConditionRemarks,
            @HasMirrors, @MirrorsRemark, @HasToolKit, @ToolKitRemark, @HasOwnerManual, @OwnerManualRemark, @HasSpareKey, @SpareKeyRemark, @HasPlateBracket, @PlateBracketRemark, @HasIndicators, @IndicatorsRemark,
            @HasInvoice, @InvoiceRemark, @HasEwayBill, @EwayBillRemark, @HasDespatchList, @DespatchListRemark, @HasPdiClearance, @PdiClearanceRemark,
            @DamageRecorded, @DamageDetails, @PhotoPath, GETDATE(), @UserId
        );
    END
    
    SELECT 1 AS IsSuccessfull, 'Saved' AS ErrorMessage;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[Usp_Api_GetCbuCheckSheet]
    @DocumentId BIGINT,
    @BarcodeNo NVARCHAR(100)
AS
BEGIN
    SELECT * FROM CL_Scan_Cbu_CheckSheet WHERE DocumentId = @DocumentId AND BarcodeNo = @BarcodeNo;
END;
GO
