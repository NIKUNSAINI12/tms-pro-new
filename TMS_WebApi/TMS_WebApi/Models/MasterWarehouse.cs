using System;
using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
    public class MasterWarehouse:BaseModel
    {
        public byte WarehouseId { get; set; }

        [StringLength(50, ErrorMessage = "Warehouse Name must be minimum 2 and maximum 50 character long", MinimumLength = 2)]
        [Required(ErrorMessage = "Please enter Warehouse Name")]
        public string WarehouseName { get; set; } = string.Empty;

        [Required]
        public short LocationId { get; set; }

        [StringLength(50, ErrorMessage = "Description cannot exceed 50 characters")]
        public string? Description { get; set; }

        // Properties from stored procedure result (read-only)
        public string? LocationCode { get; set; }
        public string? EntryByName { get; set; }
        public string? UpdateByName { get; set; }

    }
}