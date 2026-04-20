
using System;

using System.Xml.Serialization;



namespace TMSWebAPI.Models
{
    [XmlRoot("MasterAddress")]

    public class AddressMasterMst:BaseModel
    {
            public string? AddressId { get; set; }
            public string? AddressCode { get; set; }
            public string? MobileNo { get; set; }
            public string? EmailId { get; set; }
             public string? Pincode { get; set; }
            public string? Address1 { get; set; }
            public string? Address2 { get; set; }
            public short? CityId { get; set; }
            public string? City { get; set; }
        }
    }



