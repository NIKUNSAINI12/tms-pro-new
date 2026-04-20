using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
    public class TenantConfig
    {
        [Key]
        public int CompanyId { get; set; }
        
        [Required]
        [StringLength(255)]
        public string CompanyName { get; set; }
        
        [Required]
        public string ConnectionString { get; set; }
        
        public bool IsActive { get; set; } = true;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
