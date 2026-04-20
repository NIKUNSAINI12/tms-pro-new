using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
    public class MasterGenerals: BaseModel
    {
        [Required(ErrorMessage = "Please select Code Type")]
        [Display(Name = "Code Type")]
        public short CodeTypeId { get; set; }

        public short CodeId { get; set; }

        [Display(Name = "Code Description")]
        [StringLength(50, ErrorMessage = "Code Description must be minimum 2 and maximum 50 character long", MinimumLength = 2)]
        [Required(ErrorMessage = "Please enter Code Description")]
        public string CodeDescription { get; set; }

        [Display(Name = "Code Description")]
        public string CodeDescription1 { get; set; }

        //

        [Display(Name = "Code Type")]
        public string CodeType1 { get; set; }

        [Display(Name = "Code Type")]
        public string CodeType { get; set; }

        [Display(Name = "Used In")]
        public string UsedIn { get; set; }
    }
}
