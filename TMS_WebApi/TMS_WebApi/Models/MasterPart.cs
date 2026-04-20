using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
    //public class MasterPart
    //{

    //}

    public class MasterPart : BaseModel
    {
        public MasterPart()
        {
            PartDetails = new List<MasterPartDetail>();
        }

      //  public long? PartId { get; set; }


        //    public string PartCode { get; set; }


        //    public string PartNo { get; set; }


        //    public string PartName { get; set; }

        //    public string UserName { get; set; }
        //    public List<MasterPartDetail> PartDetails { get; set; }

        //}

        public long? PartId { get; set; }

        [Required(ErrorMessage = "Part Code is required")]
        [StringLength(25, ErrorMessage = "Part Code cannot exceed 25 characters")]
        public string PartCode { get; set; }

        [Required(ErrorMessage = "Part No is required")]
        [StringLength(100, ErrorMessage = "Part No cannot exceed 100 characters")]
        public string PartNo { get; set; }

        [Required(ErrorMessage = "Part Name is required")]
        [StringLength(500, ErrorMessage = "Part Name cannot exceed 500 characters")]
        public string PartName { get; set; }

        public string UserName { get; set; }

        public List<MasterPartDetail> PartDetails { get; set; }
    }

    public class MasterPartDetail
    {
        public long? PartId { get; set; }
        public short? PackingTypeId { get; set; }
        public string? PackingType { get; set; }
        public decimal? ActualWeight { get; set; }
        public int? Quantity { get; set; }
        public decimal? ActualWeightPerQuantity { get; set; }
        public byte? PackageDimensionsId { get; set; }
        public decimal? Length { get; set; }
        public decimal? Breadth { get; set; }
        public decimal? Height { get; set; }

        [Required(ErrorMessage = "CFT Ratio is required")]
        public decimal CftRatio { get; set; }
        public decimal? TotalCubic { get; set; }
        public decimal? CubicPerQuantity { get; set; }
        public short? ConsignorId { get; set; }
        public string? ConsignorCode { get; set; }
        public short? ConsigneeId { get; set; }
        public string? ConsigneeCode { get; set; }

        public bool IsReverse { get; set; }
    }


}
