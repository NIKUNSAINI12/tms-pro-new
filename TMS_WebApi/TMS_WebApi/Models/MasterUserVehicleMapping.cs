using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
    public class MasterUserVehicleMapping : Base
    {

        public long? UserId { get; set; }
        public string? UserName { get; set; }
        public string? Vehicle { get; set; }
        public string? AssignDate { get; set; }
        public string? AssignBy { get; set; } 
        public string? NoOfVehicles { get; set; }
        public string? VehicleId { get; set; }
        public bool? IsChecked { get; set; }
        public List<MasterUserVehicleMapping>? VehicleList { get; set; }
     }
    }
