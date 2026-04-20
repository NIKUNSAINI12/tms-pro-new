


using System;
using System.ComponentModel.DataAnnotations;
using System.Xml.Serialization;
using Microsoft.AspNetCore.Http;

namespace TMSWebAPI.Models
{
    [XmlRoot("MasterVendor")]
    public class VendorMaster : BaseModel
    {

        public short? VendorId { get; set; }

        [Required(ErrorMessage = "VendorName is required.")]
        [StringLength(100, ErrorMessage = "VendorName cannot exceed 100 characters.")]
        public string? VendorName { get; set; }

        //[Required(ErrorMessage = "VendorCode is required.")]
        //[StringLength(10, ErrorMessage = "VendorCode cannot exceed 10 characters.")]
        public string? VendorCode { get; set; }

        [Required(ErrorMessage = "VendorTypeId is required.")]
        [Range(1, byte.MaxValue, ErrorMessage = "VendorTypeId must be between 1 and 255.")]
        public byte? VendorTypeId { get; set; }

        public int? ContractApplicableId { get; set; }


        // Nested detail
        public VendorDetailMst? MasterVendorDetail { get; set; }

        // Comma separated service Ids
        public string? VendorService { get; set; }

        public MasterGeneral[]? PayBas { get; set; }

        // Comma separated location Ids
        public string? VendorLocation { get; set; }
        public string? SavedVendorLocation { get; set; }
        public string? SavedVendorService { get; set; }

        /* ================= AUTO EMAIL CONFIG ================= */

        public MasterVendorSharedEmailConfig? SharedEmailConfig { get; set; }
        public List<MasterVendorEmailReportConfig>? EmailReportConfigs { get; set; }


        public string? PayBasId { get; set; }

        //[Display(Name = "PayBas")]




        public string? PayBasName { get; set; }

    }

    public class MasterVendorSharedEmailConfig
    {
        public string? Username { get; set; }
        public string? Password { get; set; }
        public byte? Security { get; set; }     // None / SSL / TLS
        public string? SmtpHost { get; set; }
        public int? Port { get; set; }
    }

    public class MasterVendorEmailReportConfig
    {
        public string? SenderEmail { get; set; }
        public string? EmailCC { get; set; }
        public string? EmailBCC { get; set; }
        public string? ReportIds { get; set; }
        public string? ReportNames { get; set; }

        /// <summary>
        /// Comma separated report ids (1,2,3)
        /// </summary>
        public string? Reports { get; set; }

        public byte Frequency { get; set; }   // Daily / Weekly / Monthly
        public DateTime? Time { get; set; }
        public DateTime? timming { get; set; }

        public byte? Format { get; set; }      // PDF / Excel
        public bool? IsEnabled { get; set; }
    }

    public class VendorDetailMst : BaseModel
    {

        public short? VendorId { get; set; }

        [StringLength(25, ErrorMessage = "Password cannot exceed 25 characters.")]
        public string? Password { get; set; }


        [StringLength(15, ErrorMessage = "PanNo cannot exceed 10 characters.")]
        public string? PanNo { get; set; }


        [StringLength(15, ErrorMessage = "GstTinNo cannot exceed 15 characters.")]
        public string? GstTinNo { get; set; }

        [StringLength(15, ErrorMessage = "MobileNo cannot exceed 15 characters.")]
        public string? MobileNo { get; set; }

        [StringLength(50, ErrorMessage = "EmailId cannot exceed 50 characters.")]
        [EmailAddress(ErrorMessage = "EmailId is not valid.")]
        public string? EmailId { get; set; }

        [StringLength(150, ErrorMessage = "Address cannot exceed 150 characters.")]
        public string? Address { get; set; }

        [StringLength(250, ErrorMessage = "Remarks cannot exceed 250 characters.")]
        public string? Remarks { get; set; }

        public bool? IsBlackListed { get; set; }

        [XmlIgnore]
        public IFormFile? TdsCertificatefile { get; set; }

        [StringLength(400, ErrorMessage = "TdsCertificate cannot exceed 400 characters.")]
        public string? TdsCertificate { get; set; }

        public bool? IsTDSApplicable { get; set; }

        [Range(0, 100, ErrorMessage = "TDSRate must be between 0 and 100.")]
        public decimal? TDSRate { get; set; }

        public short? TdsAccountId { get; set; }
        public short? StateId { get; set; }
        public short? CityId { get; set; }
        public bool? IsAutoEmailEnabled { get; set; }
       

        //public bool? IsGstApplicable { get; set; }
        //public long? VendorGstId { get; set; }
        //public long? CompanyGstId { get; set; }


    }
}
