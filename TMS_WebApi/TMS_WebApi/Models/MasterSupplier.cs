namespace TMSWebAPI.Models
{
    public class MasterSupplier:BaseModel
    {
        public short SupplierId { get; set; }
        public string SupplierCode { get; set; }
        public string SupplierName { get; set; }
        public string MobileNo { get; set; }
        public string EmailId { get; set; }
        public string Address { get; set; }
    }
}
