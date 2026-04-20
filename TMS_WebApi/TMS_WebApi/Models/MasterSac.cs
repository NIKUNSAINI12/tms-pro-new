
using System;
using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
    public class MasterSac : BaseModel
    {
        public byte SacId { get; set; }

        [StringLength(100, ErrorMessage = "SAC Name must be minimum 2 and maximum 100 character long", MinimumLength = 2)]
        [Required(ErrorMessage = "Please enter SAC Name")]
        public string SacName { get; set; }

        [StringLength(25, ErrorMessage = "SAC Code must be minimum 2 and maximum 25 character long", MinimumLength = 2)]
        [Required(ErrorMessage = "Please enter SAC Code")]
        public string SacCode { get; set; }

        [Range(0, 100, ErrorMessage = "Please enter a Rate between 0 to 100")]
        public decimal GstRate { get; set; }

        public bool IsRcm { get; set; }

        public string? ServiceType { get; set; }

        public string? TransportMode { get; set; }
    }
}
















//namespace TMSWebAPI.Models
//{
//    public class MasterSac : BaseModel
//    {
//        public byte SacId { get; set; }

//        public string SacName { get; set; }

//        public string SacCode { get; set; }

//        public Decimal GstRate { get; set; }

//        public bool IsRcm { get; set; }

//        public string ServiceType { get; set; }

//        public string TransportMode { get; set; }
//    }
//}
