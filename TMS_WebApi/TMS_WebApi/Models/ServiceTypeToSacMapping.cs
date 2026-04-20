using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
    public class ServiceTypeToSacMapping : BaseModel
    {
        public byte ServiceTypeId { get; set; }

        public string? ServiceType { get; set; }

        [Required(ErrorMessage = "Please select SAC")]
        public byte SacId { get; set; }
    }
}
