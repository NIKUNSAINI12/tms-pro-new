//namespace TMSWebAPI.Models
//{
//    public class MasterCard
//    {
//    }
//}


//  
// Type: CodeLock.Models.MasterCard
//  
//  
//  

using System;
//using ExpressiveAnnotations.Attributes;
using System.ComponentModel.DataAnnotations;
using TMSWebAPI.Models;

namespace TMSWebAPI.Models
{
    public class MasterCard : BaseModel
    {
        public MasterCard()
        {
            this.VendorId = new short?((short)0);
        }


        public string CardType { get; set; }



        public string CardTypeId { get; set; }
        public short? CardId { get; set; }

        public string CardNo { get; set; }

        public short? VendorId { get; set; }

        public string VendorCode { get; set; }

        public string VendorName { get; set; }


        public string Vehicle { get; set; }

        public DateTime? DepositDate { get; set; }

        public string SavedVehicle { get; set; }

        public short AccountId { get; set; }

        public string AccountCode { get; set; }

        public int IsFuelCard { get; set; }

        public bool IsVehicle { get; set; }

        public Decimal CardLimit { get; set; }

        public Decimal? BalanceAmount { get; set; }

        public Decimal DepositAmount { get; set; }


        public byte PaymentMode { get; set; }

        public string FinYear { get; set; }

        public short LocationId { get; set; }
    }
}



//using System;
//using System.ComponentModel.DataAnnotations;

//namespace TMSWebAPI.Models
//{
//    public class MasterCard : BaseModel
//    {
//        public MasterCard()
//        {
//            this.VendorId = 0;
//        }

//        public short? CardId { get; set; }

//        [Required(ErrorMessage = "CardNo is required.")]
//        [StringLength(25, ErrorMessage = "CardNo cannot exceed 25 characters.")]
//        public string CardNo { get; set; }

//        public short? VendorId { get; set; }

//        public DateTime? IssueDate { get; set; }
//        public DateTime? ExpiryDate { get; set; }

//        public bool? IsActive { get; set; }

//        [Required(ErrorMessage = "AccountId is required.")]
//        [Range(1, short.MaxValue, ErrorMessage = "AccountId must be greater than 0.")]
//        public short AccountId { get; set; }



//        [Required(ErrorMessage = "IsFuelCard is required.")]
//        public int IsFuelCard { get; set; }

//        [Required(ErrorMessage = "CardLimit is required.")]
//        [Range(0, 999999999999.99, ErrorMessage = "CardLimit must be between 0 and 999999999999.99.")]
//        public decimal CardLimit { get; set; }

//        [Range(0, 999999999999.99, ErrorMessage = "BalanceAmount must be between 0 and 999999999999.99.")]
//        public decimal? BalanceAmount { get; set; }

//        [Required(ErrorMessage = "DepositAmount is required.")]
//        [Range(0, 999999999999.99, ErrorMessage = "DepositAmount must be between 0 and 999999999999.99.")]
//        public decimal DepositAmount { get; set; }

//        [Required(ErrorMessage = "PaymentMode is required.")]
//        [Range(1, byte.MaxValue, ErrorMessage = "PaymentMode must be between 1 and 255.")]
//        public byte PaymentMode { get; set; }

//        [Required(ErrorMessage = "FinYear is required.")]
//        [StringLength(5, ErrorMessage = "FinYear cannot exceed 5 characters.")]
//        public string FinYear { get; set; }

//        [Required(ErrorMessage = "LocationId is required.")]
//        [Range(1, short.MaxValue, ErrorMessage = "LocationId must be greater than 0.")]
//        public short LocationId { get; set; }

//        // Optional tracking / reference fields
//        public string CardType { get; set; }
//        public string CardTypeId { get; set; }
//        public string VendorCode { get; set; }
//        public string VendorName { get; set; }
//        public string Vehicle { get; set; }
//        public string SavedVehicle { get; set; }
//        public DateTime? DepositDate { get; set; }
//        public bool IsVehicle { get; set; }
//    }
//}

