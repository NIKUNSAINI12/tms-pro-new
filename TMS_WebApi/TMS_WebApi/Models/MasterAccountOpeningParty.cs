//namespace TMSWebAPI.Models
//{
//    public class MasterAccountOpeningParty
//    {
//    }
//}

  

using System;
using System.ComponentModel.DataAnnotations;
using TMSWebAPI.Models;

namespace TMSWebAPI.Models
{
    public class MasterAccountOpeningParty : BaseModel
    {
        public string FinYear { get; set; }

    
        public byte PartyType { get; set; }

     
        public byte? VendorTypeId { get; set; }

        public short? PartyId { get; set; }

        public string? PartyCode { get; set; }

        public short LocationId { get; set; }
       // public short? CompanyId { get; set; }

        public short AccountId { get; set; }

        
        public Decimal DebitAmount { get; set; }

      
        public Decimal CreditAmount { get; set; }
    }
    public class AccountOpeningPartyCreditDebitRequest
    {
        public byte PartType { get; set; }
        public short PartyId { get; set; }
        public short LocationId { get; set; }
        public short AccountId { get; set; }
        public string FinYear { get; set; }
    }
}
