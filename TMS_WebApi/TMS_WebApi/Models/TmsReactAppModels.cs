using System;

namespace TMSWebAPI.Models
{
    public class DocketDeliveryDto
    {
        public long DocketId { get; set; }
        public string DocketNo { get; set; }
        public string DocketSuffix { get; set; }
        public DateTime? DocketDateTime { get; set; }
        
        public string DocketStatus { get; set; }
        public int StockTypeId { get; set; }
        
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string CurrentLocation { get; set; }
        
        public string ConsignorName { get; set; }
        public string ConsigneeName { get; set; }
        
        public DateTime? DeliveryDateTime { get; set; }
        public DateTime? EDD { get; set; }
        public string ReferenceNo { get; set; }
        
        public string PodUrl { get; set; }
        public string SigUrl { get; set; }
        public string PdfUrl { get; set; }
        public string ReceiverName { get; set; }
        public DateTime? PickupDate { get; set; }
        
        public int TotalPackages { get; set; }
        public decimal TotalActualWeight { get; set; }
        public decimal TotalChargedWeight { get; set; }
        
        public bool IsDelivered { get; set; }

        public string ConsigneeAddress1 { get; set; }
        public string ConsigneePincode { get; set; }
        public string ConsigneeCity { get; set; }
    }

    public class DocketStatusDto
    {
        public long DocketId { get; set; }
        public string DocketNo { get; set; }
        public string DocketSuffix { get; set; }
        public string ReferenceNo { get; set; }
        public DateTime? DocketDateTime { get; set; }
        public DateTime? CurrentStatusDateTime { get; set; }
        public string CurrentLocation { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public DateTime? DeliveryDateTime { get; set; }
        public DateTime? EDD { get; set; }
        // These must match the SQL column aliases exactly (ConsignorName / ConsigneeName)
        public string ConsignorName { get; set; }
        public string ConsigneeName { get; set; }
        public DateTime? PickupDate { get; set; }
        public string DocketStatus { get; set; }
        public int StatusId { get; set; }        // CodeId from CL_Master_General
        public int StockTypeId { get; set; }
        public bool IsDelivered { get; set; }
        public string PodUrl { get; set; }
        public string PdfUrl { get; set; }
        public string PodDate { get; set; }
        public string ReceiverName { get; set; }
        
        // Added Address Fields for Tracking App
        public string ConsigneeAddress { get; set; }
        public string ConsigneeCity { get; set; }
        public string ConsigneePincode { get; set; }
    }

    public class DocketStatusHistoryDto
    {
        public string HistoryId { get; set; }
        public string Status { get; set; }
        public DateTime? StatusDate { get; set; }
        public string Location { get; set; }
        public string Remark { get; set; }
        public bool IsActive { get; set; }
        public string StatusPhotoName { get; set; }
        public string StatusPhotoType { get; set; }
        public string StatusPhotoUrl { get; set; }
    }

    public class DocketPodDto
    {
        public long PodId { get; set; }
        public string PodUrl { get; set; }
        public string DocumentName { get; set; }
        public string ESignature { get; set; }
        public string SigUrl { get; set; }
        public DateTime UploadedOn { get; set; }  // maps to CL_Pod.EntryDate via alias
    }

    public class DrsPartHistoryDto
    {
        public long Id { get; set; }
        public string DrsNo { get; set; }
        public string PartName { get; set; }
        public decimal TotalQty { get; set; }
        public decimal DeliveredQty { get; set; }
        public DateTime? DeliveredOn { get; set; }
    }

    public class UpdateDocketStatusRequest
    {
        public string DocketNo { get; set; }
        public int StatusId { get; set; } // CodeId from CL_Master_General (CodeTypeId=77)
        public string Remarks { get; set; }
        public int? DeliveredPackages { get; set; } // Partial delivery packages
        public string? PodDocumentBase64 { get; set; } // Optional POD upload
        public string? SignatureDocumentBase64 { get; set; } // Optional Signature upload
        public long DriverId { get; set; }
        public int CompanyId { get; set; }
        public long LocationId { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
    }

    public class TmsStatusModel
    {
        public int CodeId { get; set; }
        public string CodeDesc { get; set; }
    }

    public class MarkDeliveredRequest
    {
        public long DriverId { get; set; }
        public long DocketId { get; set; }
        public DateTime DeliveryTime { get; set; }
        public string Remarks { get; set; }
    }

    public class LocationDto
    {
        public long LocationId { get; set; }
        public string LocationCode { get; set; }
        public string LocationName { get; set; }
        public long CityId { get; set; }
    }

    public class CustomerDto
    {
        public long CustomerId { get; set; }
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
    }

    public class PincodeDto
    {
        public long PincodeId { get; set; }
        public string Pincode { get; set; }
        public long CityId { get; set; }
        public string CityName { get; set; }
    }

    public class CityDto
    {
        public long CityId { get; set; }
        public string CityName { get; set; }
    }

    public class QuickDocketRequest
    {
        public long CustomerId { get; set; }
        public long ConsigneeId { get; set; }
        public long ConsignorId { get; set; }
        public long FromLocationId { get; set; }
        public long ToLocationId { get; set; }
        public long FromCityId { get; set; }
        public long ToCityId { get; set; }
        public long ToPincodeId { get; set; }
        public long FromPincodeId { get; set; }
        public long PaybasId { get; set; }
        public long TransportModeId { get; set; }
        public int NoofPkt { get; set; }
        public decimal ActualWeight { get; set; }
        public long EntryBy { get; set; }
        public long CompanyId { get; set; }
        public string DocketType { get; set; }
        public string DocketNo { get; set; }
        public bool IsConsignorWalking { get; set; }
        public bool IsConsigneeWalking { get; set; }
        public string ConsignorName { get; set; }
        public string ConsignorAddress1 { get; set; }
        public string ConsignorPincode { get; set; }
        public long ConsignorCityId { get; set; }
        public string ConsigneeName { get; set; }
        public string ConsigneeAddress1 { get; set; }
        public string ConsigneePincode { get; set; }
        public long ConsigneeCityId { get; set; }
        public byte ServiceTypeId { get; set; }
    }

    public class DashboardStatsDto
    {
        public int BookedCount { get; set; }
        public int InTransitCount { get; set; }
        public int DeliveredCount { get; set; }
    }

    public class DrsStatsDto
    {
        public int DeliveredCount { get; set; }
        public int UndeliveredCount { get; set; }
        public int PartiallyDeliveredCount { get; set; }
        public int BookedCount { get; set; }
    }

    public class MenuAccessDto
    {
        public string MenuKey { get; set; }
        public bool IsVisible { get; set; }
        public string Category { get; set; }
        public int? AllowedDistance { get; set; }
        public bool IsRequired { get; set; } // Whether this menu item is mandatory (e.g., photo must be captured)
    }

    public class DashboardAlertDto
    {
        public string DocketNo { get; set; }
        public string StatusDesc { get; set; }
        public DateTime? AlertTime { get; set; }
        public string Location { get; set; }
        public string Remark { get; set; }
        public bool IsDelivered { get; set; }
        public int StatusId { get; set; }
    }

    public class DashboardDataDto
    {
        public DashboardStatsDto Stats { get; set; }
        public DrsStatsDto DrsStats { get; set; }
        public System.Collections.Generic.List<DashboardAlertDto> Alerts { get; set; }
        public System.Collections.Generic.List<MenuAccessDto> MenuAccess { get; set; }
    }
    public class UpdateDocketRequest
    {
        public string DocketNo { get; set; }
        public long ConsignorId { get; set; }
        public string ConsignorName { get; set; }
        public string ConsignorAddress1 { get; set; }
        public string ConsignorPincode { get; set; }
        public long ConsignorCityId { get; set; }
        public long ConsigneeId { get; set; }
        public string ConsigneeName { get; set; }
        public string ConsigneeAddress1 { get; set; }
        public string ConsigneePincode { get; set; }
        public long ConsigneeCityId { get; set; }
        public long FromLocationId { get; set; }
        public long FromCityId { get; set; }
        public long ToLocationId { get; set; }
        public long ToCityId { get; set; }
        public long ToPincodeId { get; set; }
        public int NoofPkt { get; set; }
        public decimal ActualWeight { get; set; }
        public long PaybasId { get; set; }
        public long TransportModeId { get; set; }
        public long UpdatedBy { get; set; }
        public int CompanyId { get; set; }
        public long LocationId { get; set; }
    }

    public class DrsDto
    {
        public long DrsId { get; set; }
        public string DrsNo { get; set; }
        public DateTime? DrsDate { get; set; }
        public int? TotalDocket { get; set; }
        public int? TotalPackages { get; set; }
        public decimal? TotalActualWeight { get; set; }
        public string VehicleNo { get; set; }
        public string DriverName { get; set; }
        public string VendorName { get; set; }
        public string RouteName { get; set; }
        public int HasParts { get; set; }
    }

    public class DrsDocketResponse
    {
        public long DocketId { get; set; }
        public string DocketNo { get; set; }
        public string DocketSuffix { get; set; }
        public int Packages { get; set; }
        public string ConsigneeName { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string VehicleNo { get; set; }
        public string DriverName { get; set; }
        public string RouteName { get; set; }
        public decimal ActualWeight { get; set; }
    }

    public class DrsReasonModel
    {
        public int CodeTypeId { get; set; }
        public int ReasonId { get; set; }
        public string ReasonLabel { get; set; }
    }

    public class DrsDocketDto
    {
        public long DocketId { get; set; }
        public string DocketNo { get; set; }
        public string DocketSuffix { get; set; }
        public DateTime? DocketDate { get; set; }
        public string ConsignorName { get; set; }
        public string ConsigneeName { get; set; }
        public int? Packages { get; set; }
        public decimal? ActualWeight { get; set; }
        public decimal? ChargedWeight { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string Paybas { get; set; }
        public int? DeliveredPackages { get; set; }
        public bool? IsDelivered { get; set; }
        public bool? IsProcessed { get; set; }
        public string ConsigneeAddress { get; set; }
        public string ConsigneePincode { get; set; }
        public string ConsigneeCity { get; set; }
        public string ConsigneeMobileNo { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public int HasParts { get; set; }

        // Added for Pre-fill Support
        public string? DeliveryPersonName { get; set; }
        public string? PersonName { get; set; } // Alias for convenience
        public string? Remark { get; set; }
        public int? PartDeliveryReasonId { get; set; }
        public int? UndeliveredReasonId { get; set; }
        public bool? IsRTO { get; set; }
    }

    [System.Xml.Serialization.XmlRoot("DrsClose")]
    public class DrsCloseRequestDto
    {
        public long DrsId { get; set; }
        public string? DrsNo { get; set; }
        public int? UpdateBy { get; set; }
        public int? EndKm { get; set; }
        public int CompanyId { get; set; }
        public int LocationId { get; set; }

        [System.Xml.Serialization.XmlArray("DocketDetails")]
        [System.Xml.Serialization.XmlArrayItem("DrsDocket")]
        public System.Collections.Generic.List<DrsCloseDocketDto>? DocketDetails { get; set; }
    }

    public class DrsCloseDocketDto
    {
        public long DocketId { get; set; }
        public string? DocketNo { get; set; }
        public string? DocketSuffix { get; set; }

        public bool IsDelivered { get; set; }
        public DateTime? DeliveryDateTime { get; set; }
        public string? DeliveryTime { get; set; }
        public int? PendingPackages { get; set; }
        public int? DeliveredPackages { get; set; }

        [System.Xml.Serialization.XmlElement("PersonName")]
        public string? ReceiverName { get; set; }

        public string? ReceiverMobileNo { get; set; }
        public string? ReasonId { get; set; }
        public string? Remarks { get; set; }

        // New fields for DRS History Table
        public decimal? PendingAmount { get; set; }
        public string? DriverName { get; set; }
        public string? DriverPhone { get; set; }
        public string? VehicleNo { get; set; }

        [System.Xml.Serialization.XmlElement("DeliverPart")]
        public System.Collections.Generic.List<DeliveredPartItem>? PartDeliveries { get; set; }

        public byte? PartDeliveryReasonId { get; set; }
        public byte? LateDeliveryReasonId { get; set; }
        public byte? UndeliveredReasonId { get; set; }
        public decimal? AmountCollected { get; set; }
        public string? Remark { get; set; }
        public bool IsRto { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? UpdateSource { get; set; }
    // Removed DeliveredPartItem from here
        [System.Xml.Serialization.XmlIgnore]
        public string? DocumentName { get; set; } // POD filename
        
        [System.Xml.Serialization.XmlIgnore]
        public string? DocumentBase64 { get; set; } // Uploaded POD image
        
        [System.Xml.Serialization.XmlIgnore]
        public string? SignatureBase64 { get; set; } // Uploaded Signature image
        
        [System.Xml.Serialization.XmlIgnore]
        public string? SignatureName { get; set; } // Signature filename

        [System.Xml.Serialization.XmlIgnore]
        public string? ActionPhotoBase64 { get; set; } // Custom action status photo (Delivered/Partial/Undelivered)

        [System.Xml.Serialization.XmlIgnore]
        public string? ActionPhotoType { get; set; } // 'Delivered', 'Partial', 'Undelivered'

        [System.Xml.Serialization.XmlIgnore]
        public bool IsChecked { get; set; }
    }

    /// <summary>One part item reported by the driver during DRS close.</summary>
    public class DrsPartDeliveryItem
    {
        public long InvoiceId { get; set; }
        public int PartId { get; set; }
        public string? PartName { get; set; }
        public decimal TotalQty { get; set; }
        public decimal DeliveredQty { get; set; }
    }

    /// <summary>Data returned by Usp_Drs_GetDocketParts for the parts list UI.</summary>
    public class DrsPartDto
    {
        public long InvoiceId { get; set; }
        public int PartId { get; set; }
        public string PartName { get; set; } = "";
        public decimal TotalQty { get; set; }
        public decimal DeliveredSoFar { get; set; }
        public decimal RemainingQty { get; set; }
        public bool IsFullyDelivered { get; set; }
        public decimal PartAmount { get; set; }
        public bool IsCod { get; set; }
        public decimal DktFreight { get; set; }
        public decimal DktBrokerage { get; set; }
    }

    public class DeliveredPartItem
    {
        public long Id { get; set; } // The ID from CL_Drs_Detail_Part history table
        public long InvoiceId { get; set; }
        public int PartId { get; set; }
        public string? PartName { get; set; }
        public decimal TotalQty { get; set; }
        public decimal DeliveredQty { get; set; }
        public decimal CollectedAmount { get; set; }
    }

    public class SupportContactDto
    {
        public string PhoneNumber { get; set; }
        public string SupportName { get; set; }
    }

    public class LabelConfigDto
    {
        public int ConfigId { get; set; }
        public long UserId { get; set; }
        public int CompanyId { get; set; }
        public int LogoSpace { get; set; }
        public int BarcodeX { get; set; }
        public int BarcodeY { get; set; }
        public int BarcodeHeight { get; set; }
        public int BarcodeWidth { get; set; }
        public int BarcodeTextX { get; set; }
        public int BarcodeTextY { get; set; }
        public int DateX { get; set; }
        public int DateY { get; set; }
        public int PkgsX { get; set; }
        public int PkgsY { get; set; }
        public int ModeX { get; set; }
        public int ModeY { get; set; }
        public int CityOriginX { get; set; }
        public int CityOriginY { get; set; }
        public int CityDestX { get; set; }
        public int CityDestY { get; set; }
        public int CnorX { get; set; }
        public int CnorY { get; set; }
        public int CneeX { get; set; }
        public int CneeY { get; set; }
        public int BoxX { get; set; }
        public int BoxY { get; set; }
        public int BoxWidth { get; set; }
        public int BoxHeight { get; set; }
        public int GlobalX { get; set; }
        public int GlobalY { get; set; }
        public int FooterX { get; set; }
        public int FooterY { get; set; }
        public string FooterText { get; set; }
    }

    public class SaveLabelConfigRequest : LabelConfigDto { }

    // --- Scanning Models ---
    public class BarcodeScanItem
    {
        public string CNoteNo { get; set; }
        public int TotalBox { get; set; }
        public string BarCodeNo { get; set; }
        public bool IsScanned { get; set; } = false;
    }

    public class BarcodeScanListResponse : ModelResponse
    {
        public System.Collections.Generic.List<BarcodeScanItem> Barcodes { get; set; } = new System.Collections.Generic.List<BarcodeScanItem>();
    }

    public class BarcodeScanSubmitRequest
    {
        public long DocumentId { get; set; }
        public string DocumentType { get; set; } // PRS, DRS, LoadingSheet
        public long EntryBy { get; set; }
        public System.Collections.Generic.List<ScannedBarcodeDto> ScannedBarcodes { get; set; }
    }

    public class ScannedBarcodeDto
    {
        public string BarCode { get; set; }
        public long DocketId { get; set; }
    }

    public class PendingScanningTripsheet
    {
        public long Id { get; set; }
        public string DocumentNo { get; set; }
        public string DocumentDate { get; set; }
        public string DocumentType { get; set; }
        public int TotalDockets { get; set; }
        public int TotalPackages { get; set; }
        public bool IsScanned { get; set; }
        public string VehicleNo { get; set; }
        public string RouteName { get; set; }
        public string DriverName { get; set; }
        public double TotalWeight { get; set; }
        public string ConsignorName { get; set; }
        public string ConsigneeName { get; set; }
    }

    public class PendingScanningTripsheetResponse : ModelResponse
    {
        public System.Collections.Generic.List<PendingScanningTripsheet> Tripsheets { get; set; } = new System.Collections.Generic.List<PendingScanningTripsheet>();
    }
    public class DeleteHistoryStatusRequest
    {
        public string DocketNo { get; set; }
        public string HistoryId { get; set; }
        public long UserId { get; set; }
    }

    public class DeletePodRequest
    {
        public long PodId { get; set; }
        public long UserId { get; set; }
    }

    // --- CBU Check Sheet Models ---
    public class CbuCheckSheetRequest
    {
        public long DocumentId { get; set; }
        public string BarcodeNo { get; set; }

        // Section 1: Identification
        public string ModelVariant { get; set; }
        public string ModelColor { get; set; }
        public bool ChassisNoMatch { get; set; }
        public string ChassisNoRemark { get; set; }
        public bool EngineNoMatch { get; set; }
        public string EngineNoRemark { get; set; }
        public DateTime? MfgDate { get; set; }
        public string OdometerReading { get; set; }

        // Section 2: Physical Condition
        public bool HasScratches { get; set; }
        public string ScratchesRemark { get; set; }
        public bool HasDents { get; set; }
        public string DentsRemark { get; set; }
        public bool HasBrokenParts { get; set; }
        public string BrokenPartsRemark { get; set; }
        public bool HasPaintDamage { get; set; }
        public string PaintDamageRemark { get; set; }
        public bool HasSeatIssues { get; set; }
        public string SeatIssuesRemark { get; set; }
        public bool HasRust { get; set; }
        public string RustRemark { get; set; }
        public bool HasOilLeakage { get; set; }
        public string OilLeakageRemark { get; set; }
        public string ConditionRemarks { get; set; }

        // Added Physical Condition (Handwritten Labels)
        public bool HasHorn { get; set; }
        public string HornRemark { get; set; }
        public bool HasLights { get; set; }
        public string LightsRemark { get; set; }
        public bool HasProtectiveCovers { get; set; }
        public string ProtectiveCoversRemark { get; set; }
        public bool HasMissingPackaging { get; set; }
        public string MissingPackagingRemark { get; set; }
        public bool HasTyrePressure { get; set; }
        public string TyrePressureRemark { get; set; }
        public bool HasTyreConditionCuts { get; set; }
        public string TyreConditionCutsRemark { get; set; }
        public bool HasSareeGuardLegGuard { get; set; }
        public string SareeGuardLegGuardRemark { get; set; }

        // Section 3: Accessories
        public bool HasMirrors { get; set; }
        public string MirrorsRemark { get; set; }
        public bool HasToolKit { get; set; }
        public string ToolKitRemark { get; set; }
        public bool HasOwnerManual { get; set; }
        public string OwnerManualRemark { get; set; }
        public bool HasSpareKey { get; set; }
        public string SpareKeyRemark { get; set; } // Property name for spare key remark
        public bool HasPlateBracket { get; set; }
        public string PlateBracketRemark { get; set; }
        public bool HasIndicators { get; set; }
        public string IndicatorsRemark { get; set; }

        // Section 4: Documentation (New)
        public bool HasInvoice { get; set; }
        public string InvoiceRemark { get; set; }
        public bool HasEwayBill { get; set; }
        public string EwayBillRemark { get; set; }
        public bool HasDespatchList { get; set; }
        public string DespatchListRemark { get; set; }
        public bool HasPdiClearance { get; set; }
        public string PdiClearanceRemark { get; set; }

        // Confirmation & Signature
        public bool DamageRecorded { get; set; }
        public string DamageDetails { get; set; }
        public string PhotoBase64 { get; set; }

        public int UserId { get; set; }
    }
}
