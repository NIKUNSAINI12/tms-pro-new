
//using Microsoft.AspNetCore.Mvc;


//using System.ComponentModel.DataAnnotations;
//using System.Xml.Serialization;

//namespace TMSWebAPI.Models
//{
//    public class MasterAccountGroup : BaseModel
//    {

//        public short AccountGroupId { get; set; }


//        public byte AccountCategoryId { get; set; }


//        public short? ParentGroupId { get; set; }


//        public string GroupCode { get; set; }


//        public byte GroupLevel { get; set; }
//        public string ManualGroupCode { get; set; }


//        public string GroupName { get; set; }


//        public string CategoryName { get; set; }


//        public string ParentGroupName { get; set; }
//    }
//}
using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
    public class MasterAccountGroup : BaseModel
    {
        public short AccountGroupId { get; set; }

        [Required(ErrorMessage = "Please select Account Category")]
        public byte AccountCategoryId { get; set; }

        public short ParentGroupId { get; set; }

        public string? GroupCode { get; set; }

        public byte? GroupLevel { get; set; }

        [Required(ErrorMessage = "Please enter Manual GroupCode")]
        [StringLength(10, ErrorMessage = "Manual GroupCode must be minimum 6 and maximum 10 character long", MinimumLength = 6)]
        public string ManualGroupCode { get; set; }

        [StringLength(50, ErrorMessage = "Group Name must be minimum 2 and maximum 50 character long", MinimumLength = 2)]
        [Required(ErrorMessage = "Please enter Group Name")]
        public string GroupName { get; set; }

        public string? CategoryName { get; set; }

        public string? ParentGroupName { get; set; }
    }
}

