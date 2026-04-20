


using System;
using System.ComponentModel.DataAnnotations;
using System.Xml.Serialization;
using Microsoft.AspNetCore.Http;

namespace TMSWebAPI.Models
{
    [XmlRoot("MasterCompany")]
    public class CompanyMasterMst : BaseModel
    {
        //[Required(ErrorMessage = "Company Code is required")]
        //[StringLength(10, ErrorMessage = "Company Code cannot exceed 10 characters")]
        public string? CompanyCode { get; set; }

        [Required(ErrorMessage = "Company Name is required")]
        [StringLength(50, ErrorMessage = "Company Name cannot exceed 50 characters")]
        public string CompanyName { get; set; }

        [Required(ErrorMessage = "Company Address is required")]
        [StringLength(300, ErrorMessage = "Company Address cannot exceed 300 characters")]
        public string CompanyAddress { get; set; }

        [Required(ErrorMessage = "Contact Person is required")]
        [StringLength(100, ErrorMessage = "Contact Person cannot exceed 100 characters")]
        public string ContactPerson { get; set; }

        [Required(ErrorMessage = "Mobile No is required")]
        [StringLength(15, ErrorMessage = "Mobile No cannot exceed 15 characters")]
        public string MobileNo { get; set; }

        [StringLength(15, ErrorMessage = "GST TIN No cannot exceed 15 characters")]
        public string? GstTinNo { get; set; }

        [StringLength(15, ErrorMessage = "PAN No cannot exceed 15 characters")]
        public string? PANNo { get; set; }

        [StringLength(15, ErrorMessage = "TAN No cannot exceed 15 characters")]
        public string? TANNo { get; set; }

        [StringLength(25, ErrorMessage = "Registration No cannot exceed 25 characters")]
        public string? RegistrationNo { get; set; }

        [StringLength(100, ErrorMessage = "Punch Line cannot exceed 100 characters")]
        public string? PunchLine { get; set; }

        public string? CompanyLogo { get; set; }

        // File upload for Logo
        [XmlIgnore]
        public IFormFile? CompanyLogoFile { get; set; }

        [StringLength(50, ErrorMessage = "Email ID cannot exceed 50 characters")]
        public string? EmailId { get; set; }

        [Required(ErrorMessage = "Start Date is required")]
        public string StartDate { get; set; }

        public string? Website { get; set; }
    }
}