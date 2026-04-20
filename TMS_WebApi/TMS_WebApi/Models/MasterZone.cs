using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
namespace TMSWebAPI.Models
{
    public class MasterZone : BaseModel
    {
        [Required(ErrorMessage = "Please enter Country Id")]
        public byte CountryId { get; set; }

        [Required(ErrorMessage = "Please enter Zone Id")]
        public byte ZoneId { get; set; }

        [StringLength(50, ErrorMessage = "Zone Name must be minimum 2 and maximum 50 character long", MinimumLength = 2)]
        public string? ZoneName { get; set; }
        public string? CountryName { get; set; }
    }
}