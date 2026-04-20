using TMSWebAPI.Helper;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace TMSWebAPI.Models
{
    public class ClientMaster : BaseModel
    {
        public string? ClientId { get; set; }
        public string? ClientCode { get; set; }
        public int ClientTypeId { get; set; }
        public string? ClientType { get; set; }
        public int? ShipperId { get; set; }
        public string? shipperName { get; set; }
        public string CompanyName { get; set; }
        public string CIN { get; set; }
        public string RegisteredAddress { get; set; }
        public string ContactPersonName { get; set; }
        public string EmailId { get; set; }
        public string Phone { get; set; }
        public string PAN { get; set; }
        public string TAN { get; set; }
        public string GST { get; set; }
        public string WebsiteURL { get; set; }

        [XmlIgnore]
        [IgnoreDataMember]
        [JsonIgnore]
        public IFormFile? LogoFile { get; set; }
        public List<ClientMasterService> ClientServices { get; set; } = new();
        public List<ClientMasterContact> ClientContacts { get; set; } = new();
        public string? LogoPath { get; set; }
        public long ServiceId { get; set; }
        public string? ServiceName { get; set; }


    }

    public class ClientMasterService
    {
        public int? ClientServiceId { get; set; }
        public int SubServiceId { get; set; }
        public string? SubServiceName { get; set; }
       
    }

    public class ClientMasterContact
    {
        public int? ClientContactId { get; set; }
        public string RoleId { get; set; }
        public string? RoleName { get; set; }
        public string ContactName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
    }


}
