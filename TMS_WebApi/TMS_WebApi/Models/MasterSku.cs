//using Microsoft.AspNetCore.Mvc;
//using System.ComponentModel.DataAnnotations;

//namespace TMSWebAPI.Models
//{
//public class MasterSku : BaseModel
//{
//    public int SkuId { get; set; }
//    public string SkuCode { get; set; }
//    public string SkuName { get; set; }
//    public byte UomId { get; set; }
//    public string Manufacture { get; set; }
//    public string MaterialCategoryId { get; set; }
//    public string SkuSize { get; set; }
//    public string SkuType { get; set; }
//    public string Size { get; set; }
//    public string Type { get; set; }
//    public string MaterialCategory { get; set; }
//    public string Uom { get; set; }
//    public string Remark { get; set; }

//}
//}

using System;
using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
    public class MasterSku : BaseModel
    {
        [Required(ErrorMessage = "Please enter SKU Id")]
        public byte SkuId { get; set; }

        [StringLength(50, ErrorMessage = "SKU Code must be maximum 50 character long")]
        public string? SkuCode { get; set; }

        [StringLength(50, ErrorMessage = "SKU Name must be maximum 50 character long")]
        public string? SkuName { get; set; }

        [Required(ErrorMessage = "Please enter UOM Id")]
        public byte UomId { get; set; }

        [Required(ErrorMessage = "Please enter Manufacture")]
        [StringLength(50, ErrorMessage = "Manufacture must be minimum 2 and maximum 50 character long", MinimumLength = 2)]
        public string Manufacture { get; set; }

        [Required(ErrorMessage = "Please enter Material Category Id")]
        public byte MaterialCategoryId { get; set; }

        [Required(ErrorMessage = "Please enter SKU Size")]
        public byte SkuSize { get; set; }

        [Required(ErrorMessage = "Please enter SKU Type")]
        public byte SkuType { get; set; }

        public string? Size { get; set; }
        public string? Type { get; set; }
        public string? MaterialCategory { get; set; }
        public string? Uom { get; set; }

        [Required(ErrorMessage = "Please enter Remark")]
        [StringLength(200, ErrorMessage = "Remark must be minimum 2 and maximum 200 character long", MinimumLength = 2)]
        public string Remark { get; set; }
    }
}

