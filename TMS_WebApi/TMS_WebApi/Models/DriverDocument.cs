using TMSWebAPI.Helper;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using System.Xml.Serialization;
using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
    public class DriverDocument:BaseModel
    {
        public short DriverId { get; set; }

        [Display(Name = "Document Type")]
        public byte? DocumentTypeId { get; set; }

        public string? DocumentTypeName { get; set; }

        [Display(Name = "Document Name")]
        public string? DocumentName { get; set; }

        // For API, we'll handle file upload differently
        public string? DocumentPath { get; set; }

        public DateTime? EntryDate { get; set; }

        public short? EntryBy { get; set; }
    }



    public class DriverCheckRequest
    {
        public string DriverName { get; set; }

        public string DriverCode { get; set; }

        public short LocationId { get; set; }
    }

    // For driver search/autocomplete
    public class DriverSearchRequest
    {
        public string? DriverName { get; set; }
        public string? LocationCode { get; set; }

        public short? LocationId { get; set; }
    }

    // For getting driver by vehicle
    public class DriverVehicleRequest
    {
        public short LocationId { get; set; }

        public short VehicleId { get; set; }
    }

    // For getting locations by driver
    public class DriverLocationRequest
    {
        public int DriverId { get; set; }
    }

    // For trip sheet rule
    public class TripSheetRuleRequest
    {
        public short? VehicleId { get; set; }
    }

    // For driver verification
    public class DriverVerificationRequest
    {
        public string LicenseNo { get; set; }

        public DateTime DoB { get; set; }
    }
}
