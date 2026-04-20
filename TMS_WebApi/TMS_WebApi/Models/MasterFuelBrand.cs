//using Microsoft.AspNetCore.Mvc;
//using System.ComponentModel.DataAnnotations;

//namespace TMSWebAPI.Models
//{
//    public class MasterFuelBrand : BaseModel
//    {
//        public byte FuelBrandId { get; set; }
//        public string FuelBrandName { get; set; }
//        public short VendorId { get; set; }
//        public string VendorCode { get; set; }
//        public string VendorName { get; set; }
//        public MultiCheckBox[] FuelType { get; set; }
//        public string FuelTypes { get; set; }
//        public bool IsDiesel { get; set; }
//        public bool IsPetrol { get; set; }
//        public bool IsCng { get; set; }
//    }

//    public class MultiCheckBox
//    {
//        public MultiCheckBox()
//        {
//            this.Name = string.Empty;
//            this.Value = string.Empty;
//            this.IsChecked = false;
//        }
//        public string Name { get; set; }
//        public string Value { get; set; }
//        public bool IsChecked { get; set; }
//    }
//}

using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
namespace TMSWebAPI.Models
{
    public class MasterFuelBrand : BaseModel
    {
        [Required(ErrorMessage = "Please enter Fuel Brand Id")]
        public byte FuelBrandId { get; set; }

        [Required(ErrorMessage = "Please enter Fuel Brand Name")]
        [StringLength(25, ErrorMessage = "Fuel Brand Name must be minimum 2 and maximum 25 character long", MinimumLength = 2)]
        public string FuelBrandName { get; set; }

        [Required(ErrorMessage = "Please enter Vendor Id")]
        public short VendorId { get; set; }

        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public MultiCheckBox[]? FuelType { get; set; }
        public string? FuelTypes { get; set; }

        [Required(ErrorMessage = "Please specify if Diesel is available")]
        public bool IsDiesel { get; set; }

        [Required(ErrorMessage = "Please specify if Petrol is available")]
        public bool IsPetrol { get; set; }

        [Required(ErrorMessage = "Please specify if CNG is available")]
        public bool IsCng { get; set; }
    }

    public class MultiCheckBox
    {
        public MultiCheckBox()
        {
            this.Name = string.Empty;
            this.Value = string.Empty;
            this.IsChecked = false;
        }

        public string Name { get; set; }
        public string Value { get; set; }
        public bool IsChecked { get; set; }
    }
}