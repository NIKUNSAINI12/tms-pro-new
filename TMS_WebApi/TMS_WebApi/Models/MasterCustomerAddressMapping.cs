using System.ComponentModel.DataAnnotations;
using System.Xml.Serialization;

namespace TMSWebAPI.Models
{
    [XmlRoot("MasterCustomerAddressMapping")]
    public class MasterCustomerAddressMapping : Base
    {
        [Required(ErrorMessage = "Customer ID is required")]
        public short CustomerId { get; set; }

        [XmlIgnore] // This won't be in XML as it's not in your expected structure
        public string? CustomerName { get; set; }

        [Required(ErrorMessage = "Address ID is required")]
        public short AddressId { get; set; }

        [XmlIgnore] // This won't be in XML as it's not in your expected structure
        public string? Address { get; set; }

        // This will contain the list of address mappings
        public List<AddressMappingItem> AddressList { get; set; }

        [XmlIgnore]
        public string? Pincode { get; set; }

        [XmlIgnore]
        public string? AddressCode { get; set; }

        //[Required(ErrorMessage = "Country ID is required")]
        //public byte CountryId { get; set; }

        [Required(ErrorMessage = "City ID is required")]
        public int CityId { get; set; }

        [Required(ErrorMessage = "State ID is required")]
        public int StateId { get; set; }

        [XmlIgnore]
        public string? CountryName { get; set; }

        [XmlIgnore]
        public string? StateName { get; set; }

        [XmlIgnore]
        public string? CityName { get; set; }
    }

    // Separate class for items in the AddressList
    public class AddressMappingItem : Base
    {
        [Required(ErrorMessage = "Customer ID is required")]
        public short CustomerId { get; set; }

        [Required(ErrorMessage = "Address ID is required")]
        public short AddressId { get; set; }

        public string? AddressCode { get; set; }
        public string? Address{ get; set; }
        public string? MobileNo{ get; set; }
        public string? EmailId{ get; set; }
        public string? AddresspinCode { get; set; }


        //[Required(ErrorMessage = "Country ID is required")]
        //public byte CountryId { get; set; }

        [Required(ErrorMessage = "State ID is required")]
        public short StateId { get; set; }

        [Required(ErrorMessage = "City ID is required")]
        public int CityId { get; set; }
    }
}