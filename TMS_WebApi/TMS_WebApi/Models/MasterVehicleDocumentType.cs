//using System.ComponentModel.DataAnnotations;
//using System.Xml.Serialization;

//namespace TMSWebAPI.Models
//{
//    public class MasterVehicleDocumentType : BaseModel
//    {
//        public short VehicleDocumentId { get; set; }
//        public byte DocumentId { get; set; }
//        public string Document { get; set; }
//        public string? DocumentDescription { get; set; }
//        public bool IsStateWiseApplicable { get; set; }
//        public byte RenewalAuthorityId { get; set; }
//        public string RenewalAuthorityName { get; set; }
//        public short VehicleId { get; set; }
//        public string VehicleNo { get; set; }
//        public string DocumentNo { get; set; }
//        public string Notes { get; set; }
//        public bool IsAutoMailRequired { get; set; }
//        public Decimal Cost { get; set; }
//        public string AutoMailToID { get; set; }
//        public string? AutoMailCcID { get; set; }
//        public string? AutoMailBccID { get; set; }
//        public DateTime DocumentIssueDate { get; set; }
//        public DateTime DocumentExpiryDate { get; set; }

//        [XmlIgnore]
//        public IFormFile? DocumentAttachment { get; set; }
//        public string? UploadedDocumentName { get; set; }
//        public short ReminderDays { get; set; }
//        public short StateId { get; set; }
//        public string StateName { get; set; }
//        public string? Contents { get; set; }
//    }
//}

using System.ComponentModel.DataAnnotations;
using System.Xml.Serialization;
namespace TMSWebAPI.Models
{
    public class MasterVehicleDocumentType : BaseModel
    {
        [Required(ErrorMessage = "Please enter Vehicle Document Id")]
        public short VehicleDocumentId { get; set; }

        [Required(ErrorMessage = "Please enter Document Id")]
        public byte DocumentId { get; set; }

        public string? Document { get; set; }

        [StringLength(50, ErrorMessage = "Document Description must be maximum 50 character long")]
        public string? DocumentDescription { get; set; }

        [Required(ErrorMessage = "Please specify if document is state wise applicable")]
        public bool IsStateWiseApplicable { get; set; }

        [Required(ErrorMessage = "Please enter Renewal Authority Id")]
        public byte RenewalAuthorityId { get; set; }

        public string? RenewalAuthorityName { get; set; }

        [Required(ErrorMessage = "Please enter Vehicle Id")]
        public short VehicleId { get; set; }

        public string? VehicleNo { get; set; }

        [Required(ErrorMessage = "Please enter Document Number")]
        [StringLength(30, ErrorMessage = "Document Number must be minimum 2 and maximum 30 character long", MinimumLength = 2)]
        public string DocumentNo { get; set; }

        [Required(ErrorMessage = "Please enter Notes")]
        [StringLength(200, ErrorMessage = "Notes must be minimum 2 and maximum 200 character long", MinimumLength = 2)]
        public string Notes { get; set; }

        [Required(ErrorMessage = "Please specify if auto mail is required")]
        public bool IsAutoMailRequired { get; set; }

        [Required(ErrorMessage = "Please enter Cost")]
        [Range(0.00, 9999999999.99, ErrorMessage = "Cost must be between 0.00 and 9999999999.99")]
        public Decimal Cost { get; set; }

        [Required(ErrorMessage = "Please enter Auto Mail To ID")]
        [StringLength(50, ErrorMessage = "Auto Mail To ID must be minimum 5 and maximum 50 character long", MinimumLength = 5)]
        [EmailAddress(ErrorMessage = "Please enter valid Auto Mail To ID")]
        public string AutoMailToID { get; set; }

        [StringLength(50, ErrorMessage = "Auto Mail Cc ID must be maximum 50 character long")]
        [EmailAddress(ErrorMessage = "Please enter valid Auto Mail Cc ID")]
        public string? AutoMailCcID { get; set; }

        [StringLength(50, ErrorMessage = "Auto Mail Bcc ID must be maximum 50 character long")]
        [EmailAddress(ErrorMessage = "Please enter valid Auto Mail Bcc ID")]
        public string? AutoMailBccID { get; set; }

        [Required(ErrorMessage = "Please enter Document Issue Date")]
        public DateTime DocumentIssueDate { get; set; }

        [Required(ErrorMessage = "Please enter Document Expiry Date")]
        public DateTime DocumentExpiryDate { get; set; }

        [XmlIgnore]
        public IFormFile? DocumentAttachment { get; set; }

        [StringLength(400, ErrorMessage = "Uploaded Document Name must be maximum 400 character long")]
        public string? UploadedDocumentName { get; set; }

        [Required(ErrorMessage = "Please enter Reminder Days")]
        [Range(1, 32767, ErrorMessage = "Reminder Days must be between 1 and 32767")]
        public short ReminderDays { get; set; }

        [Required(ErrorMessage = "Please enter State Id")]
        public short StateId { get; set; }
        public string? StateName { get; set; }

        [StringLength(200, ErrorMessage = "Contents must be maximum 200 character long")]
        public string? Contents { get; set; }
    }
}