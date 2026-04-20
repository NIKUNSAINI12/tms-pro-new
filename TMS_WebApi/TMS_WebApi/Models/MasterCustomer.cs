using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{

    public class MasterCustomer : BaseModel
    {

        public MasterCustomer()
        {
            this.MasterCustomerDetail = new MasterCustomerDetail();
            this.MasterCustomerAddressInfo = new Models.MasterCustomerAddressInfo();
        }
        public string? VendorId { get; set; }
        public string? SavedVendorName { get; set; }

        public short CustomerId { get; set; }

        //[Display(Name = "System Code")]
        public string? SystemCode { get; set; }

        public string? RCM { get; set; }

        //[Display(Name = "Is RCM")]
        public bool? IsRCM { get; set; }

        //[Display(Name = "Group Code")]
        //[Required(ErrorMessage = "Please select group code")]
        public string? GroupCode { get; set; }

        //[Display(Name = "Group Code")]
        public string? GroupName { get; set; }


        //[Required(ErrorMessage = "Customer Code is required")]
        //[Display(Name = "Customer Code")]
        public string? CustomerCode { get; set; }

        //[Required(ErrorMessage = "CustomerName is required")]
        //[StringLength(100, ErrorMessage = "CustomerName must be minimum 2 and maximum 100 character long", MinimumLength = 2)]
        public string? CustomerName { get; set; }

        public string? CustomerLocation { get; set; }
        public string? DeliveryLocId { get; set; }

        //[Display(Name = "PayBasId")]
        public string? PayBasId { get; set; }

        //[Display(Name = "PayBas")]




        public string? PayBasName { get; set; }

        //[Display(Name = "Customer Location")]
        public string? SavedCustomerLocation { get; set; }
        public string? SavedDeliveryCustomerLocation { get; set; }



        //[Display(Name = "PayBas")]
        public MasterGeneral[]? PayBas { get; set; }

        public MasterCustomerDetail MasterCustomerDetail { get; set; }
        public MasterCustomerAddressInfo MasterCustomerAddressInfo { get; set; }

        public string? Address1 { get; set; }
        public string? Address2 { get; set; }
        public string? CityId { get; set; }
        public string? CityName { get; set; }
        public string? EmailId { get; set; }
        public string? MobileNo { get; set; }
        public string? Pincode { get; set; }
        public string? GstTinNo { get; set; }
        public int? TotalCustomers { get; set; }
        public int? FilterCustomers { get; set; }
        public bool? IsWalkIn { get; set; }
        public string? PanNo { get; set; }
        public string? PhoneNo { get; set; }
        public string? PanNoMobileNo { get; set; }


        /* ================= AUTO EMAIL CONFIG ================= */

        public MasterCustomerSharedEmailConfig? SharedEmailConfig { get; set; }
        public List<MasterCustomerEmailReportConfig>? EmailReportConfigs { get; set; }

    }



    public class MasterCustomerSharedEmailConfig
    {
        public string? Username { get; set; }
        public string? Password { get; set; }
        public byte? Security { get; set; }     // None / SSL / TLS
        public string? SmtpHost { get; set; }
        public int? Port { get; set; }
    }

    public class MasterCustomerEmailReportConfig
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



    public class CustomerDetail
    {
        public string? CustomerCode { get; set; }
        [Required(ErrorMessage = "Group Code is required")]
        public string GroupCode { get; set; }
        public string CustomerName { get; set; }
        public string GstTinNo { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public int? CityId { get; set; }
        public string MobileNo { get; set; }
        public string EmailId { get; set; }
        public string Pincode { get; set; }
        public bool? IsWalkIn { get; set; }
    }
    public class GetBycustomerName
    {
        public short CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerCode { get; set; }
        public string GstTinNo { get; set; }
        public bool IsActive { get; set; }
    }

    public class CustomerExcelData
    {
        public string GroupName { get; set; }
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string IndustryName { get; set; }
        public string GstTinNo { get; set; }
        public bool IsActive { get; set; }
        public string TypeOfOwnershipName { get; set; }
        public string? CustomerLocation { get; set; }
        public string? DeliveryLocId { get; set; }
        public string PayBasName { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string CityName { get; set; }
        public string Pincode { get; set; }
        public string UpdateByName { get; set; }
        public string UpdateDate { get; set; }
        public string EntryByName { get; set; }
        public string EntryDate { get; set; }
    }


    public class CustomerNameCheckRequest
    {
        public string CustomerName { get; set; }
        public short CustomerId { get; set; }
    }
}
