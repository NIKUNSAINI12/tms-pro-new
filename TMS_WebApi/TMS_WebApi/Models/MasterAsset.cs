//using Microsoft.AspNetCore.Mvc;
//using System.ComponentModel.DataAnnotations;

//namespace TMSWebAPI.Models
//{
//    public class MasterAsset : BaseModel
//    {
//        public string? UnitsOfMeasurement { get; set; }
//        public short AssetId { get; set; }
//        public string AssetCode { get; set; }
//        public string AssetName { get; set; }
//        public string AssetPrefix { get; set; }
//        public short AssetGroupId { get; set; }
//        public byte UomId { get; set; }
//        public byte? AssetCategory { get; set; }
//        public string? Category { get; set; }
//        public byte? DepreciationMethod { get; set; }
//        public string? Method { get; set; }
//        public Decimal DepreciationRate { get; set; }
//        public string? AssetGroup { get; set; }
//    }
//}

using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
namespace TMSWebAPI.Models
{
    public class MasterAsset : BaseModel
    {
        public string? UnitsOfMeasurement { get; set; }

      
        public short? AssetId { get; set; }

        //[Required(ErrorMessage = "Please enter Asset Code")]
        //[StringLength(10, ErrorMessage = "Asset Code must be minimum 2 and maximum 10 character long", MinimumLength = 2)]
        public string? AssetCode { get; set; }

        [Required(ErrorMessage = "Please enter Asset Name")]
        [StringLength(100, ErrorMessage = "Asset Name must be minimum 2 and maximum 100 character long", MinimumLength = 2)]
        public string AssetName { get; set; }

        [Required(ErrorMessage = "Please enter Asset Prefix")]
        [StringLength(100, ErrorMessage = "Asset Prefix must be minimum 2 and maximum 100 character long", MinimumLength = 2)]
        public string AssetPrefix { get; set; }

        [Required(ErrorMessage = "Please enter Asset Group Id")]
        public short AssetGroupId { get; set; }

        [Required(ErrorMessage = "Please enter UOM Id")]
        public byte UomId { get; set; }

        public byte? AssetCategory { get; set; }

        public string? Category { get; set; }

        public byte? DepreciationMethod { get; set; }

        public string? Method { get; set; }

        [Required(ErrorMessage = "Please enter Depreciation Rate")]
        [Range(0.01, 99.99, ErrorMessage = "Depreciation Rate must be between 0.01 and 99.99")]
        public Decimal DepreciationRate { get; set; }

        public string? AssetGroup { get; set; }
    }
}
