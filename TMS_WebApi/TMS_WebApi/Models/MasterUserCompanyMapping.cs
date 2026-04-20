// Models/MasterUserCompanyMapping.cs
using System;
using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
    public class MasterUserCompanyMapping : BaseModel
    {
        [Required]
        public short UserId { get; set; }

        [Required]
        public byte CompanyId { get; set; }

        [Required]
        public bool IsActive { get; set; } = true;

        // Properties from stored procedure result (read-only)
        public string? UserName { get; set; }
        public string? CompanyName { get; set; }
    }

    // For the GetById endpoint which returns company list for a user
    public class UserCompanyMappingDetail
    {
        public string CompanyName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public short UserId { get; set; }
        public byte CompanyId { get; set; }
    }

    // For Update operation - wrapper for multiple company mappings
    public class UserCompanyMappingUpdate
    {
        [Required]
        public short UserId { get; set; }

        [Required]
        public short UpdateBy { get; set; }

        [Required]
        public List<CompanyMappingItem> CompanyList { get; set; } = new List<CompanyMappingItem>();
    }

    public class CompanyMappingItem
    {
        [Required]
        public short UserId { get; set; }

        [Required]
        public byte CompanyId { get; set; }

        [Required]
        public bool IsActive { get; set; } = true;

        [Required]
        public short UpdateBy { get; set; }
    }
}