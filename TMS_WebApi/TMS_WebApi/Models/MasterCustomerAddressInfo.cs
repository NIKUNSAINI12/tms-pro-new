using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
    public class MasterCustomerAddressInfo
    {
        public short? CustomerId { get; set; }
        public string? Address1 { get; set; }
        public string? Address2 { get; set; }
        public int? CityId { get; set; }
        public string? Pincode { get; set; }
        public byte? CountryId { get; set; }
        public short? StateId { get; set; }
        public string? CountryName { get; set; }
        public string? StateName { get; set; }
        public string? CityName { get; set; }
    }
}
