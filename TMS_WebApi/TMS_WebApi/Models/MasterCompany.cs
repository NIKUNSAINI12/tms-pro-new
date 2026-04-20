using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace TMSWebAPI.Models
{
  
        public class MasterCompany : BaseModel
        {
         
              public string? CompanyId { get; set; }

        //[Display(Name = "Company Code")]
        public string? CompanyCode { get; set; }

           // [Remote("IsCompanyNameAvailable", "Company", AdditionalFields = "CompanyId,_CompanyIdToken", ErrorMessage = "Company Name already exists.", HttpMethod = "POST")]
            //[StringLength(50, ErrorMessage = "Company Name must be minimum 2 and maximum 50 character long", MinimumLength = 2)]
            //[Required(ErrorMessage = "Please enter Company Name")]
           
            public string CompanyName { get; set; }

           
           // [Required(ErrorMessage = "Please enter Company Address")]
           // [StringLength(300, ErrorMessage = "Company Address must be minimum 2 and maximum 300 character long", MinimumLength = 2)]
            public string CompanyAddress { get; set; }

           // [Required(ErrorMessage = "Please select Start Date")]
           // [DataType(DataType.DateTime)]
           
            public DateTime StartDate { get; set; }

            //[Required(ErrorMessage = "Please enter Contact Person")]
            
            //[StringLength(100, ErrorMessage = "Contact Person must be minimum 2 and maximum 100 character long", MinimumLength = 2)]
            public string ContactPerson { get; set; }

           // [Required(ErrorMessage = "Please enter Mobile No")]
           
           // [MobileAnnotation]
            public string MobileNo { get; set; }

           // [GstInNoAnnotation]

            public string GstTinNo { get; set; }

          
         //   [PanNoAnnotation]
            public string PANNo { get; set; }

           // [StringLength(15, ErrorMessage = "TAN No. must be minimum 2 and maximum 15 character long", MinimumLength = 2)]
      
            public string TANNo { get; set; }

            //[StringLength(25, ErrorMessage = "Registration No. must be minimum 2 and maximum 25 character long", MinimumLength = 2)]
    
            public string RegistrationNo { get; set; }

         
         //   [StringLength(100, ErrorMessage = "Punch Line must be minimum 2 and maximum 100 character long", MinimumLength = 2)]
            public string PunchLine { get; set; }

       
            public string BankName { get; set; }
     
            public string BankAccountNo { get; set; }
          
            public string RTGSN_EFTCode { get; set; }
      
            public string MICRCode { get; set; }
        
            public string DocketSeriesLength { get; set; }
        public string? Logo { get; set; }

       [XmlIgnore]
        [IgnoreDataMember]
        [JsonIgnore]

        public IFormFile? LogoFile { get; set; }


        }

    }

