


using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
    public class MasterVehicle:BaseModel
    {
        public string? FtlTypeName { get; set; }

        public short? VehicleId { get; set; }

        [Required(ErrorMessage = "Please enter Vehicle No")]
        [StringLength(50, ErrorMessage = "Vehicle No must be minimum 2 and maximum 50 character long", MinimumLength = 2)]
        public string VehicleNo { get; set; }

        [Required(ErrorMessage = "Please select Vehicle Type")]
        public short VehicleTypeId { get; set; }

        [Required(ErrorMessage = "Please select Vendor")]
        public short VendorId { get; set; }
         
        [Required(ErrorMessage = "Please select Ftl Type")]
        public byte FtlTypeId { get; set; }

        public bool IsActive { get; set; }

        [Required(ErrorMessage = "Please select Location ")]
        public short LocationId { get; set; }

        public byte VendorTypeId { get; set; }

        public int? StartKm { get; set; }

        public string?VehicleTypeName { get; set; }

        public string? VendorTypeName { get; set; }

        public decimal? Capacity { get; set; }

        public string? VendorName { get; set; }

        public string? LocationName { get; set; }

        public virtual MasterVehicleDetail MasterVehicleDetail { get; set; }
    }


    public class VehicleCheckRequest
    {
        public string? VehicleNo { get; set; }
        public short? VehicleId { get; set; }
    }

}
