using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{

    public class MasterConsignorConsigneeMapping : BaseModel
    {
        public short? MappingId { get; set; }

     
        public short? ConsignorId { get; set; }
        public short ConsigneeId { get; set; }

        public short? BillingPartyId { get; set; }

        public string? ConsignorName { get; set; }

        public string? ConsigneeName { get; set; }


        public string? BillingPartyName { get; set; }

        public string? ConsignorCode { get; set; }

        public string? ConsigneeCode { get; set; }


        public string? BillingPartyCode { get; set; }
    }
}
