using System;
using System.Collections.Generic;
using System.Text;

namespace Printing.Models
{
   public class ModelMainApi
    {

        public ModelMainApi()
        {
            this.DocumentList = new List<ModelMainApi>();
        }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string UserId { get; set; }
        public string LocationId { get; set; }
        public string CompanyId { get; set; }
        public string DocumentType { get; set; }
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
        public string EntryBy { get; set; }
        public bool IsStarted { get; set; }
        public bool InCompleted { get; set; }
        public byte[] ImageData { get; set; }
        public string PODFileName { get; set; }
        public int TotalTrip { get; set; }
        public int CompleteTrip { get; set; }
        public int PendingTrip { get; set; }

        public List<ModelMainApi> DocumentList { get; set; }
        public string CustomerId { get; set; }
        public string VehicleId { get; set; }
        public string ConsigneeId { get; set; }
        public string ConsignorId { get; set; }
        public string FromLocationId { get; set; }
        public string ToLocationId { get; set; }
        public string FromCityId { get; set; }
        public string ToCityId { get; set; }
        public string ToPincodeId { get; set; }
        public string PaybasId { get; set; }
        public string TransportModeId { get; set; }
        public int NoofPkt { get; set; }
        public decimal ActualWeight { get; set; }
        public string DocketType { get; set; }
        public bool IsConsignorWalking { get; set; }
        public bool IsConsigneeWalking { get; set; }
        public string ServiceTypeId { get; set; }
    }

}
