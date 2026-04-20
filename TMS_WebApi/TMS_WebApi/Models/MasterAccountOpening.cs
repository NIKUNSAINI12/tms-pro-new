using System.ComponentModel.DataAnnotations;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace TMSWebAPI.Models
{
    // [XmlRoot("MasterAccountOpeningList")]
    //public class MasterAccountOpeningList
    //{
    //    [XmlElement("MasterAccountOpening")]
    //    public List<MasterAccountOpening> Items { get; set; }
    //}




    //[XmlRoot("AccountOpening")]

    //public class MasterAccountOpening:BaseModel
    //{

    //    public bool IsLocationWise { get; set; }

    //    [Display(Name = "Location Code")]
    //    public short CodeId { get; set; }

    //    [Required(ErrorMessage = "Please enter Location")]
    //    public string Code { get; set; }

    //    [Display(Name = "Account Category")]
    //    [Required(ErrorMessage = "Please select Account Category")]
    //    public byte AccountCategoryId { get; set; }

    //    [Display(Name = "Account")]
    //    public short AccountId { get; set; }

    //    [Display(Name = "Location")]
    //    public short LocationId { get; set; }
    //    [XmlArray("Details")]
    //    [XmlArrayItem("Detail")]
    //    public List<AccountOpeningDetail> Details { get; set; }
    //}

    //public class AccountOpeningDetail 
    //{
    //    public short? CompanyId { get; set; }   // ✅ must match JSON "companyId"

    //    public bool IsChecked { get; set; }

    //    public short LocationId { get; set; }

    //    public string LocationCode { get; set; }

    //    public short AccountId { get; set; }

    //    public string AccountCode { get; set; }

    //    public string AccountDescription { get; set; }

    //    public Decimal DebitAmount { get; set; }

    //    public Decimal CreditAmount { get; set; }

    //    public string FinYear { get; set; }
    // }
    //public class AccountOpeningRequest
    //{
    //    public bool IsLocationWise { get; set; }
    //    public short Id { get; set; }
    //    public byte AccountCategoryId { get; set; }
    //    public short AccountId { get; set; }
    //    public short LocationId { get; set; }
    //    public string FinYear { get; set; }
    //}


    public class MasterAccountOpening : BaseModel
    {
        public bool IsLocationWise { get; set; }

        public short CodeId { get; set; }

        public string? Code { get; set; }

        public byte AccountCategoryId { get; set; }



        [Required(ErrorMessage = "AccountId is required.")]


        public short? AccountId { get; set; }

        [Required(ErrorMessage = "LocationId is required.")]
        [Range(1, short.MaxValue, ErrorMessage = "LocationId must be greater than 0.")]
        public short? LocationId { get; set; }

        public List<AccountOpeningDetail> Details { get; set; }
    }






    public class AccountOpeningRequest
    {
        public bool IsLocationWise { get; set; }
        public short Id { get; set; }
        public byte AccountCategoryId { get; set; }
        public short AccountId { get; set; }
        public short LocationId { get; set; }
        public string FinYear { get; set; }
    }

}
