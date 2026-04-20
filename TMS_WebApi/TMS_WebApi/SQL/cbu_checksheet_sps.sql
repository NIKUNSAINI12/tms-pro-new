-- 1. Table with all checkpoints + remarks
CREATE OR ALTER TABLE CL_Scan_Cbu_CheckSheet (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    DocumentId BIGINT NOT NULL, -- PRS/DRS ID
    BarcodeNo NVARCHAR(100) NOT NULL,
    
    -- Identification
    ModelVariant NVARCHAR(200),
    ModelColor NVARCHAR(100),
    ChassisNoMatch BIT DEFAULT 0,
    ChassisNoRemark NVARCHAR(MAX),
    EngineNoMatch BIT DEFAULT 0,
    EngineNoRemark NVARCHAR(MAX),
    MfgDate DATE,
    OdometerReading NVARCHAR(100),

    -- Physical Condition (Standard)
    HasScratches BIT DEFAULT 0,
    ScratchesRemark NVARCHAR(MAX),
    HasDents BIT DEFAULT 0,
    DentsRemark NVARCHAR(MAX),
    HasBrokenParts BIT DEFAULT 0,
    BrokenPartsRemark NVARCHAR(MAX),
    HasPaintDamage BIT DEFAULT 0,
    PaintDamageRemark NVARCHAR(MAX),
    HasSeatIssues BIT DEFAULT 0,
    SeatIssuesRemark NVARCHAR(MAX),
    HasRust BIT DEFAULT 0,
    RustRemark NVARCHAR(MAX),
    HasOilLeakage BIT DEFAULT 0,
    OilLeakageRemark NVARCHAR(MAX),

    -- Physical Condition (From Handwritten Notes)
    HasHorn BIT DEFAULT 0,
    HornRemark NVARCHAR(MAX),
    HasLights BIT DEFAULT 0,
    LightsRemark NVARCHAR(MAX),
    HasProtectiveCovers BIT DEFAULT 0,
    ProtectiveCoversRemark NVARCHAR(MAX),
    HasMissingPackaging BIT DEFAULT 0,
    MissingPackagingRemark NVARCHAR(MAX),
    HasTyrePressure BIT DEFAULT 0,
    TyrePressureRemark NVARCHAR(MAX),
    HasTyreConditionCuts BIT DEFAULT 0,
    TyreConditionCutsRemark NVARCHAR(MAX),
    HasSareeGuardLegGuard BIT DEFAULT 0,
    SareeGuardLegGuardRemark NVARCHAR(MAX),

    -- Accessories
    HasMirrors BIT DEFAULT 0,
    MirrorsRemark NVARCHAR(MAX),
    HasToolKit BIT DEFAULT 0,
    ToolKitRemark NVARCHAR(MAX),
    HasOwnerManual BIT DEFAULT 0,
    OwnerManualRemark NVARCHAR(MAX),
    HasSpareKey BIT DEFAULT 0,
    SpareKeyRemark NVARCHAR(MAX),
    HasPlateBracket BIT DEFAULT 0,
    PlateBracketRemark NVARCHAR(MAX),
    HasIndicators BIT DEFAULT 0,
    IndicatorsRemark NVARCHAR(MAX),

    -- Documentation
    HasInvoice BIT DEFAULT 0,
    InvoiceRemark NVARCHAR(MAX),
    HasEwayBill BIT DEFAULT 0,
    EwayBillRemark NVARCHAR(MAX),
    HasDespatchList BIT DEFAULT 0,
    DespatchListRemark NVARCHAR(MAX),
    HasPdiClearance BIT DEFAULT 0,
    PdiClearanceRemark NVARCHAR(MAX),

    -- Confirmation
    DamageRecorded BIT DEFAULT 0,
    DamageDetails NVARCHAR(MAX),
    SignatureFile NVARCHAR(500),

    -- Metadata
    CreatedDate DATETIME DEFAULT GETDATE(),
    CreatedBy INT,
    UpdatedDate DATETIME,
    UpdatedBy INT,

    CONSTRAINT UK_CL_Scan_Cbu UNIQUE (DocumentId, BarcodeNo)
);
GO

-- 2. Upsert Procedure
CREATE OR ALTER PROCEDURE Usp_Api_UpsertCbuCheckSheet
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
    @HasSpareKeyRemark NVARCHAR(MAX) = NULL, -- Note: spare key remark column name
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
    @SignatureFile NVARCHAR(500) = NULL,
    @UserId INT = 0
AS
BEGIN
    SET NOCOUNT ON;
    
    IF EXISTS (SELECT 1 FROM CL_Scan_Cbu_CheckSheet WHERE DocumentId = @DocumentId AND BarcodeNo = @BarcodeNo)
    BEGIN
        UPDATE CL_Scan_Cbu_CheckSheet SET 
            ModelVariant=@ModelVariant, ModelColor=@ModelColor, ChassisNoMatch=@ChassisNoMatch, ChassisNoRemark=@ChassisNoRemark,
            EngineNoMatch=@EngineNoMatch, EngineNoRemark=@EngineNoRemark, MfgDate=@MfgDate, OdometerReading=@OdometerReading,
            HasScratches=@HasScratches, ScratchesRemark=@ScratchesRemark, HasDents=@HasDents, DentsRemark=@DentsRemark,
            HasBrokenParts=@HasBrokenParts, BrokenPartsRemark=@BrokenPartsRemark, HasPaintDamage=@HasPaintDamage, PaintDamageRemark=@PaintDamageRemark,
            HasSeatIssues=@HasSeatIssues, SeatIssuesRemark=@SeatIssuesRemark, HasRust=@HasRust, RustRemark=@RustRemark,
            HasOilLeakage=@HasOilLeakage, OilLeakageRemark=@OilLeakageRemark, HasHorn=@HasHorn, HornRemark=@HornRemark,
            HasLights=@HasLights, LightsRemark=@LightsRemark, HasProtectiveCovers=@HasProtectiveCovers, ProtectiveCoversRemark=@ProtectiveCoversRemark,
            HasMissingPackaging=@HasMissingPackaging, MissingPackagingRemark=@MissingPackagingRemark, HasTyrePressure=@HasTyrePressure, TyrePressureRemark=@TyrePressureRemark,
            HasTyreConditionCuts=@HasTyreConditionCuts, TyreConditionCutsRemark=@TyreConditionCutsRemark, HasSareeGuardLegGuard=@HasSareeGuardLegGuard, SareeGuardLegGuardRemark=@SareeGuardLegGuardRemark,
            HasMirrors=@HasMirrors, MirrorsRemark=@MirrorsRemark, HasToolKit=@HasToolKit, ToolKitRemark=@ToolKitRemark,
            HasOwnerManual=@HasOwnerManual, OwnerManualRemark=@OwnerManualRemark, HasSpareKey=@HasSpareKey, SpareKeyRemark=@HasSpareKeyRemark,
            HasPlateBracket=@HasPlateBracket, PlateBracketRemark=@PlateBracketRemark, HasIndicators=@HasIndicators, IndicatorsRemark=@IndicatorsRemark,
            HasInvoice=@HasInvoice, InvoiceRemark=@InvoiceRemark, HasEwayBill=@HasEwayBill, EwayBillRemark=@EwayBillRemark,
            HasDespatchList=@HasDespatchList, DespatchListRemark=@DespatchListRemark, HasPdiClearance=@HasPdiClearance, PdiClearanceRemark=@PdiClearanceRemark,
            DamageRecorded=@DamageRecorded, DamageDetails=@DamageDetails, UpdatedDate=GETDATE(), UpdatedBy=@UserId,
            SignatureFile = ISNULL(@SignatureFile, SignatureFile)
        WHERE DocumentId = @DocumentId AND BarcodeNo = @BarcodeNo;
    END
    ELSE
    BEGIN
        INSERT INTO CL_Scan_Cbu_CheckSheet (
            DocumentId, BarcodeNo, ModelVariant, ModelColor, ChassisNoMatch, ChassisNoRemark, EngineNoMatch, EngineNoRemark, MfgDate, OdometerReading,
            HasScratches, ScratchesRemark, HasDents, DentsRemark, HasBrokenParts, BrokenPartsRemark, HasPaintDamage, PaintDamageRemark,
            HasSeatIssues, SeatIssuesRemark, HasRust, RustRemark, HasOilLeakage, OilLeakageRemark, HasHorn, HornRemark,
            HasLights, LightsRemark, HasProtectiveCovers, ProtectiveCoversRemark, HasMissingPackaging, MissingPackagingRemark, HasTyrePressure, TyrePressureRemark,
            HasTyreConditionCuts, TyreConditionCutsRemark, HasSareeGuardLegGuard, SareeGuardLegGuardRemark,
            HasMirrors, MirrorsRemark, HasToolKit, ToolKitRemark, HasOwnerManual, OwnerManualRemark, HasSpareKey, SpareKeyRemark,
            HasPlateBracket, PlateBracketRemark, HasIndicators, IndicatorsRemark,
            HasInvoice, InvoiceRemark, HasEwayBill, EwayBillRemark, HasDespatchList, DespatchListRemark, HasPdiClearance, PdiClearanceRemark,
            DamageRecorded, DamageDetails, SignatureFile, CreatedDate, CreatedBy
        ) VALUES (
            @DocumentId, @BarcodeNo, @ModelVariant, @ModelColor, @ChassisNoMatch, @ChassisNoRemark, @EngineNoMatch, @EngineNoRemark, @MfgDate, @OdometerReading,
            @HasScratches, @ScratchesRemark, @HasDents, @DentsRemark, @HasBrokenParts, @BrokenPartsRemark, @HasPaintDamage, @PaintDamageRemark,
            @HasSeatIssues, @SeatIssuesRemark, @HasRust, @RustRemark, @HasOilLeakage, @OilLeakageRemark, @HasHorn, @HornRemark,
            @HasLights, @LightsRemark, @HasProtectiveCovers, @ProtectiveCoversRemark, @HasMissingPackaging, @MissingPackagingRemark, @HasTyrePressure, @TyrePressureRemark,
            @HasTyreConditionCuts, @TyreConditionCutsRemark, @HasSareeGuardLegGuard, @SareeGuardLegGuardRemark,
            @HasMirrors, @MirrorsRemark, @HasToolKit, @ToolKitRemark, @HasOwnerManual, @OwnerManualRemark, @HasSpareKey, @HasSpareKeyRemark,
            @HasPlateBracket, @PlateBracketRemark, @HasIndicators, @IndicatorsRemark,
            @HasInvoice, @InvoiceRemark, @HasEwayBill, @EwayBillRemark, @HasDespatchList, @DespatchListRemark, @HasPdiClearance, @PdiClearanceRemark,
            @DamageRecorded, @DamageDetails, @SignatureFile, GETDATE(), @UserId
        );
    END
    SELECT 1 AS IsSuccessfull, 'Saved' AS ErrorMessage;
END;
GO
