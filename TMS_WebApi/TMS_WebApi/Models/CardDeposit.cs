using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
    //public class CardDeposit
    //{
    //}
    public class CardDeposit:BaseModel
    {

        public string CardTypeId { get; set; }

     
        public short AccountId { get; set; }
        public bool IsFuelCard { get; set; }
          public short BankAccountId { get; set; }
        public string BankAccountCode { get; set; }
   public List<MasterCard> CardDetailList { get; set; }
    }
}

