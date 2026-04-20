
using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
  public class BaseModel : Base
  {
   // [Display(Name = "Entry By")]
    public string? EntryByName { get; set; }

   // [Display(Name = "Update By")]
    public string? UpdateByName { get; set; }
  }


    public class JwtSettings
    {
        public string Key { get; set; }
        public string Issuer { get; set; }
        public string Audience { get; set; }
    }
}


