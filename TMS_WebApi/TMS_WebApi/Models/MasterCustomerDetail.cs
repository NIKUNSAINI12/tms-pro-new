namespace TMSWebAPI.Models
{
    public class MasterCustomerDetail
    {
        public string? VendorId { get; set; }
        public string? SavedVendorName { get; set; }


        public bool? IsAutoEmailReportEnabled { get; set; }


        public string? Password { get; set; }

       
        public string PanNo { get; set; }

        public string? GstTinNo { get; set; }

        public string IndustryId { get; set; }

        public string? IndustryName { get; set; }


      
        public string TypeOfOwnershipId { get; set; }
        public string? TypeOfOwnershipName { get; set; }

       
        public string? MobileNo { get; set; }

        
        public string? EmailId { get; set; }

      
        public string? CustomerLocation { get; set; }
        public string? DeliveryLocId { get; set; }




        //[Display(Name = "Name")]
        public string? DecisionMakerName { get; set; }
        //[Display(Name = "Designation")]
        public string? DecisionMakerDesignation { get; set; }

        //[Display(Name = "Mobile No")]
        public string? DecisionMakerMobileNo { get; set; }

        //[Display(Name = "EmailId")]
        //[EmailAnnotation]
        public string? DecisionMakerEmailId { get; set; }
        //[Display(Name = "Name")]
        public string? SalesPersonBookingDealName { get; set; }
        //[Display(Name = "Designation")]
        public string? SalesPersonBookingDealDesignation { get; set; }

        //[Display(Name = "Mobile No")]
        public string? SalesPersonBookingDealMobileNo { get; set; }

        //[Display(Name = "EmailId")]
        //[Required(ErrorMessage = "Please enter Email Id")]
        //[EmailAnnotation]
        public string? SalesPersonBookingDealEmailId { get; set; }

        //[Display(Name = "Name")]
        public string SalesPersonClosingDealName { get; set; }
        //[Display(Name = "Designation")]
        public string SalesPersonClosingDealDesignation { get; set; }

    
        public string SalesPersonClosingDealMobileNo { get; set; }

        //[Display(Name = "EmailId")]
        //[EmailAnnotation]
        public string SalesPersonClosingDealEmailId { get; set; }

        //[Display(Name = "Entry By")]
        public short EntryBy { get; set; }

        //[Display(Name = "Milkrun Hrs/Day")]
        public bool IsMilkrunHrsPerDayEnabled { get; set; }

        //[Display(Name = "Lane ID")]
        public bool IsLaneID { get; set; }
        //[Display(Name = "Is Truck Forward Note")]
        public bool IsTruckForwardNote { get; set; }

        //[Display(Name = "Customer Type")]
        //[Required(ErrorMessage = "Please select Customer Type")]
        public Byte CustomerTypeId { get; set; }
        public string? CustomerTypeName { get; set; }
        //[Display(Name = "Phone No")]
        //[Required(ErrorMessage = "Please enter Phone No.")]
        public string? PhoneNo { get; set; }

    }
}
