
using System.Xml.Serialization;

namespace TMSWebAPI.Models
{
    // Main model for XML serialization
    [XmlRoot("MasterUserWarehouseMapping")]
    public class MasterUserWarehouseMapping
    {
        [XmlArray("WarehouseList")]
        [XmlArrayItem("MasterUserWarehouseMapping")]
        public List<UserWarehouseMappingItem> WarehouseList { get; set; } = new List<UserWarehouseMappingItem>();
    }

    // Individual warehouse mapping item
    public class UserWarehouseMappingItem
    {
        [XmlElement("UserId")]
        public short UserId { get; set; }

        [XmlElement("WarehouseId")]
        public short WarehouseId { get; set; }

        [XmlElement("IsActive")]
        public bool IsActive { get; set; }

        [XmlElement("UpdateBy")]
        public short UpdateBy { get; set; }
    }

    // Model for GetById response
    public class UserWarehouseInfo
    {
        public short WarehouseId { get; set; }
        public string WarehouseName { get; set; } = string.Empty;
        public short UserId { get; set; }
        public bool IsActive { get; set; }
    }

    // Result model for Update operation
    public class UpdateResult
    {
        public bool IsSuccessfull { get; set; }
        public string Message { get; set; } = string.Empty;
        public short UserId { get; set; }
    }

    // Generic result models (if not already defined)
  
  

  
}