using System;
using System.Collections.Generic;
using System.Text;

namespace Printing.Models
{
    public class DocketCartonListByTripsheetResponse
    {
        public DocketCartonListByTripsheetResponse()
        {
            this.TripsheetDocketCartonList = new List<TripsheetDocketCarton>();
            this.DocumentList = new List<DocumentList>();
            this.DocketList = new List<DocketList>();

        }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<TripsheetDocketCarton> TripsheetDocketCartonList { get; set; }
        public List<DocumentList> DocumentList { get; set; }
        public List<DocketList> DocketList { get; set; }
        public MasterVehicle Vehicle { get; set; }
    }

    public class DocketList
    {
        public long DocketId { get; set; }
        public string DocketNo { get; set; }
        public string FromLocation { get; set; }
        public string ToLocation { get; set; }
        public string ConsignorName { get; set; }
        public string ConsigneeName { get; set; }
        public int TotalPackages { get; set; }
        public long DocumentId { get; set; }
        public string DocumentNo { get; set; }
        public string DocumentDate { get; set; }
        public decimal ScanedPkt { get; set; }
        public decimal Pkt { get; set; }
        public string DocketDate { get; set; }
        public string Edd { get; set; }
        public string FromCity { get; set; }
        public string ToCity { get; set; }
        public string TransportMode { get; set; }
        public string Paybas { get; set; }
        public string DocketStatus { get; set; }
        public string VehicleNo { get; set; }
        public string DocumentName { get; set; }
        public string DocumentNamePath { get; set; }
    }


    public class DocumentList
    {
        public long DocumentId { get; set; }
        public string DocumentNo { get; set; }
        public string DocumentDate { get; set; }
        public decimal ScanedPkt { get; set; }
        public decimal Pkt { get; set; }
        public string ConsignorName { get; set; }
        public string CustomerName { get; set; }
        public string VehicleNo { get; set; }
        public string DriverName { get; set; }
        public string LogCount { get; set; }
        public string CompletedCount { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public string StartKm { get; set; }
        public string EndKm { get; set; }
        public string KmRun { get; set; }
        public string Category { get; set; }
        public string ProductId { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string TransitTime { get; set; }
        public string ConsigneeName { get; set; }
        public string EWaybillNo { get; set; }
        public string InvoiceNo { get; set; }
        public decimal InvoiceValue { get; set; }
        public decimal NoOfPackages { get; set; }
        public decimal Weight { get; set; }
        public decimal Deliveredpkgs { get; set; }
        public string Status { get; set; }
        public string StatusName { get; set; }
        public string Remarks { get; set; }
        public decimal TollTaxCharges { get; set; }
        public decimal ParkingCharges { get; set; }
        public decimal DetentionNightCharges { get; set; }
        public decimal UnloadingCharges { get; set; }
        public decimal SundayHolidayCharges { get; set; }
        public string DocketNo { get; set; }
        public string ConsignorAddress { get; set; }
        public string Paybas { get; set; }
        public string TransportMode { get; set; }
    }

    public class TripsheetDocketCarton
    {
        public string CNoteNo { get; set; }
        public string BarCodeNo { get; set; }
        public int TotalBox { get; set; }
        public string Shortcode { get; set; }
        public string FromCity { get; set; }
        public string ToCity { get; set; }
        public bool IsScaned { get; set; }
        public string Scaned { get; set; }
        public string RefNo { get; set; }
        public string BarCodeNoPrint { get; set; }
        public string Consignor { get; set; }
        public string Consignee { get; set; }

        public long DocumentId { get; set; }
        public string DocumentNo { get; set; }
        public string DocumentDate { get; set; }
        public string ScanedPkt { get; set; }
        public string Pkt { get; set; }
        public string ConsignorName { get; set; }
        public string ConsignorAddress { get; set; }
        public string ConsignorMobileNo { get; set; }
        public string sno { get; set; }
        public string ConsigneeName { get; set; }
        public string TransportMode { get; set; }

        //

    }
    public class TripsheetRequest
    {
        public string tripsheetNo { get; set; }
        public string UserId { get; set; }
        public string LocationId { get; set; }
        public string CompanyId { get; set; }
        public long DocumentId { get; set; }
        public string DocumentType { get; set; }
        public int EntryBy { get; set; }
        public byte[] ImageData { get; set; }
        public string DocumentName { get; set; }
        public string DocketNo { get; set; }
        public string StatusId { get; set; }
        public string Remarks { get; set; }

        public List<TripsheetDocketCarton> TripsheetDocketCartonList { get; set; }

    }
    public class TripsheetApi
    {
        public string CompanyId { get; set; }
        public string LocationId { get; set; }
        public string CustomerId { get; set; }
        public string VehicleId { get; set; }
        public string ManualTripsheetNo { get; set; }

        public string EntryBy { get; set; }
    }

    public class DeliveryStatus
    {
        public string StatusId { get; set; }
        public string Status { get; set; }
    }
}
