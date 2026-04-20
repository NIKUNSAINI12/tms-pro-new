using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
    public class MasterHsn : BaseModel
    {
        public byte HsnId { get; set; }

        
        [StringLength(25, ErrorMessage = "HSN Code must be minimum 2 and maximum 25 character long", MinimumLength = 2)]
        [Required(ErrorMessage = "Please enter HSN Code")]
        public string HsnCode { get; set; }

        [Required(ErrorMessage = "Please enter HSN Name")]
       
        [StringLength(100, ErrorMessage = "HSN Name must be minimum 2 and maximum 100 character long", MinimumLength = 2)]
        public string HsnName { get; set; }
    }

}
