//// Models/VehicleTypeMst.cs
//using System;
//using System.Xml.Serialization;

//namespace TMSWebAPI.Models
//{
//    [XmlRoot("MasterVehicleType")]
//    public class MasterVehicleType : BaseModel
//    {
//        public byte VehicleTypeId { get; set; }
//        public string? Manufacturer { get; set; }
//        public string? VehicleTypeName { get; set; }
//        public string? ModelNo { get; set; }
//        public string? VehicleTypeDescription { get; set; }
//        public decimal? GrossVehicleWeight { get; set; }
//        public decimal? UnladenWeight { get; set; }
//        public byte? FuelTypeId { get; set; }
//        public decimal? Length { get; set; }
//        public decimal? Width { get; set; }
//        public decimal? Height { get; set; }
//        public decimal? Capacity { get; set; }

//        // Read-only properties for display purposes (from JOINs in stored procedures)
//        public string? FuelTypeName { get; set; }
//        public string? EntryByName { get; set; }
//        public DateTime? EntryDate { get; set; }
//        public string? UpdateByName { get; set; }
//        public DateTime? UpdateDate { get; set; }
//    }
//}

using System;
using System.ComponentModel.DataAnnotations;
using System.Xml.Serialization;

namespace TMSWebAPI.Models
{
    [XmlRoot("MasterVehicleType")]
    public class MasterVehicleType : BaseModel
    {
        public byte? VehicleTypeId { get; set; }

        [Required(ErrorMessage = "Manufacturer is required.")]
        [StringLength(50, ErrorMessage = "Manufacturer cannot exceed 50 characters.")]
        public string? Manufacturer { get; set; }

        [Required(ErrorMessage = "Vehicle Type Name is required.")]
        [StringLength(50, ErrorMessage = "Vehicle Type Name cannot exceed 50 characters.")]
        public string? VehicleTypeName { get; set; }

        [Required(ErrorMessage = "Model Number is required.")]
        [StringLength(50, ErrorMessage = "Model Number cannot exceed 50 characters.")]
        public string? ModelNo { get; set; }

        [StringLength(50, ErrorMessage = "Vehicle Type Description cannot exceed 50 characters.")]
        public string? VehicleTypeDescription { get; set; }

        [Required(ErrorMessage = "Gross Vehicle Weight is required.")]
        [Range(0, 9999999.99, ErrorMessage = "Gross Vehicle Weight is out of range.")]
        public decimal? GrossVehicleWeight { get; set; }

        [Required(ErrorMessage = "Unladen Weight is required.")]
        [Range(0, 9999999.99, ErrorMessage = "Unladen Weight is out of range.")]
        public decimal? UnladenWeight { get; set; }

        [Range(0, 9999999.99, ErrorMessage = "Capacity is out of range.")]
        public decimal? Capacity { get; set; }

        [Required(ErrorMessage = "Fuel Type ID is required.")]
        public byte? FuelTypeId { get; set; }

        [Required(ErrorMessage = "Length is required.")]
        [Range(0, 9999.99, ErrorMessage = "Length is out of range.")]
        public decimal? Length { get; set; }

        [Required(ErrorMessage = "Width is required.")]
        [Range(0, 9999.99, ErrorMessage = "Width is out of range.")]
        public decimal? Width { get; set; }

        [Required(ErrorMessage = "Height is required.")]
        [Range(0, 9999.99, ErrorMessage = "Height is out of range.")]
        public decimal? Height { get; set; }

        // Optional fields
        public string? FuelTypeName { get; set; }
        public string? EntryByName { get; set; }
        public DateTime? EntryDate { get; set; }
        public string? UpdateByName { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}
