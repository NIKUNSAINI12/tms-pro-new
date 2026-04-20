


namespace TMSWebAPI.Models
{
    public class MasterCustomerBillFormat : BaseModel
    {
        public string CustomerId { get; set; }

        public byte FormatId { get; set; }

        public string? CustomerName { get; set; }

        public string? GroupCode { get; set; }

        public string? CustomerCode { get; set; }

        public string? Description { get; set; }

        public string? PaybasId { get; set; }

        public string? Paybas { get; set; }

        public string? TransportModeId { get; set; }

        public string? TransportMode { get; set; }

        public string? ServiceTypeId { get; set; }

        public string? ServiceType { get; set; }

        //public List<MasterCustomerBillFormat> CustomerBillFormatList { get; set; }
    }
}

