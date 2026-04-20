
//using System.ComponentModel.DataAnnotations;

//namespace TMSWebAPI.Models
//{
//    public class FuelSurchargeRevision : BaseModel
//    {
//        public FuelSurchargeRevision()
//        {
//            this.MasterFuelSurchargeRevisionRate = new List<MasterFuelSurchargeRevisionRate>();
//        }

//        public short RevisionId { get; set; }

//        [Required(ErrorMessage = "Please select ContractId")]
//        public string ContractIdList { get; set; }

//        public string ManualContractIdList { get; set; }

//        [DataType(DataType.DateTime)]
//        [Required(ErrorMessage = "From Date is required")]
//        public DateTime FromDate { get; set; }

//        [Required(ErrorMessage = "To Date is required")]
//        [DataType(DataType.DateTime)]
//        public DateTime ToDate { get; set; }

//        public List<MasterFuelSurchargeRevisionRate> MasterFuelSurchargeRevisionRate { get; set; }
//    }
//}






using System.ComponentModel.DataAnnotations;
using TMSWebAPI.Models;

public class FuelSurchargeRevision : BaseModel
{
    public FuelSurchargeRevision()
    {
        this.MasterFuelSurchargeRevisionRate = new List<MasterFuelSurchargeRevisionRate>();
    }

    public short RevisionId { get; set; }

    [Required(ErrorMessage = "Please select ContractId")]
    public string ContractIdList { get; set; }

    public string ManualContractIdList { get; set; }
    public DateTime FromDate { get; set; }


    public DateTime ToDate { get; set; }

    // 👇 Add fields required by SP
    public string CustomerId { get; set; }  // Comma separated IDs
    public short PaybasId { get; set; }
    public decimal Rate { get; set; }
    public short RateType { get; set; }
    public List<MasterFuelSurchargeRevisionRate> MasterFuelSurchargeRevisionRate { get; set; }
}
