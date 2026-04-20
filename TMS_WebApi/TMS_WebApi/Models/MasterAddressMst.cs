using System;
using System.ComponentModel.DataAnnotations;
using System.Xml.Serialization;

namespace TMSWebAPI.Models
{
    [XmlRoot("MasterAddress")]
    public class MasterAddressMst : BaseModel
    {
        public short? AddressId { get; set; } // SMALLINT in DB

        [Required(ErrorMessage = "AddressCode is required.")]
        [StringLength(10, ErrorMessage = "AddressCode cannot exceed 10 characters.")]
        public string AddressCode { get; set; }

        [StringLength(15, ErrorMessage = "MobileNo cannot exceed 15 characters.")]
        public string? MobileNo { get; set; }

        [StringLength(50, ErrorMessage = "EmailId cannot exceed 50 characters.")]
        [EmailAddress(ErrorMessage = "EmailId is not valid.")]
        public string? EmailId { get; set; }

        [Required(ErrorMessage = "Pincode is required.")]
        [StringLength(10, ErrorMessage = "Pincode cannot exceed 10 characters.")]
        public string Pincode { get; set; }

        [Required(ErrorMessage = "Address1 is required.")]
        [StringLength(300, ErrorMessage = "Address1 cannot exceed 300 characters.")]
        public string Address1 { get; set; }

        [StringLength(300, ErrorMessage = "Address2 cannot exceed 300 characters.")]
        public string? Address2 { get; set; }

        [Required(ErrorMessage = "CityId is required.")]
        [Range(1, short.MaxValue, ErrorMessage = "CityId must be greater than 0.")]
        public short CityId { get; set; } // SMALLINT in DB

        public string? CityName { get; set; }
    }
}