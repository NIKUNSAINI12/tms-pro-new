//using Microsoft.AspNetCore.Mvc;
//using System.ComponentModel.DataAnnotations;

//namespace TMSWebAPI.Models
//{
//    //public class MasterPackagingMeasurement
//    //{

//        public class MasterPackagingMeasurement : BaseModel
//        {
//            public short? PackagingTypeId { get; set; }


//            public string PackagingType { get; set; }


//            public Decimal Length { get; set; }


//            public Decimal Breadth { get; set; }


//            public Decimal Height { get; set; }


//            public string MeasurementType { get; set; }

//            public string MeasurementTypeName { get; set; }
//        }

//    }


using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
    public class MasterPackagingMeasurement : BaseModel
    {
        public short? PackagingTypeId { get; set; }

        [Required(ErrorMessage = "Packaging Type is required")]
        [StringLength(100, ErrorMessage = "Packaging Type cannot exceed 100 characters")]
        public string PackagingType { get; set; }

        [Required(ErrorMessage = "Length is required")]
        [Range(0, 999.99, ErrorMessage = "Length must be between 0 and 999.99")]
        public Decimal Length { get; set; }

        [Required(ErrorMessage = "Breadth is required")]
        [Range(0, 999.99, ErrorMessage = "Breadth must be between 0 and 999.99")]
        public Decimal Breadth { get; set; }

        [Required(ErrorMessage = "Height is required")]
        [Range(0, 999.99, ErrorMessage = "Height must be between 0 and 999.99")]
        public Decimal Height { get; set; }

        [Required(ErrorMessage = "Measurement Type is required")]
        [StringLength(1, ErrorMessage = "Measurement Type must be 1 character")]
        public string MeasurementType { get; set; }

        public string MeasurementTypeName { get; set; }
    }
}