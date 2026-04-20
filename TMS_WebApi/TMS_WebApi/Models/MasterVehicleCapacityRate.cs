using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
    public class MasterVehicleCapacityRate : BaseModel
    {
        public MasterVehicleCapacityRate()
        {
            this.Details = new List<VehicleCapacityRateDetail>();
        }

        public short VendorId { get; set; }

 
        [Required(ErrorMessage = "Please enter Vendor")]
        public string VendorCode { get; set; }

        public string VendorName { get; set; }

        
        [DataType(DataType.DateTime)]
        [Required(ErrorMessage = "Please select Start Date")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "Please select End Date")]
        [DataType(DataType.DateTime)]
        
        public DateTime EndDate { get; set; }

        [Required(ErrorMessage = "Please enter Email Id")]
        public string EmailId { get; set; }

        [Required(ErrorMessage = "Please enter Content For Auto Email")]
        public string ContentForAutoMail { get; set; }

        public List<VehicleCapacityRateDetail> Details { get; set; }
    }

}



//namespace TMSWebAPI.Models
//{
//    public class MasterVehicleCapacityRate : BaseModel
//    {
//        public MasterVehicleCapacityRate()
//        {
//            this.Details = new List<VehicleCapacityRateDetail>();
//        }

//        public short VendorId { get; set; }

//        public string VendorCode { get; set; }

//        public string VendorName { get; set; }

//        public DateTime StartDate { get; set; }

//        public DateTime EndDate { get; set; }

//        public string EmailId { get; set; }

//        public string ContentForAutoMail { get; set; }

//        public List<VehicleCapacityRateDetail> Details { get; set; }
//    }
//}
