//  
// Type: CodeLock.Models.MasterMenuAccess
//  
//  
//  

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TMSWebAPI.Models
{
    public class MasterMenuAccess : BaseModel
    {

        public byte RoleId { get; set; }

        public string? RoleName { get; set; }

        public List<MasterMenu> MasterMenuList { get; set; }
    }




    public class MenuAccessDTO
    {
      
        public int RoleId { get; set; }
        public byte CompanyId { get; set; }
        public bool IsActive { get; set; }

        public string? Active { get; set; }

        [JsonIgnore]
        public string? EntryBy { get; set; }
        public List<MenuDTO> MasterMenuList { get; set; }
    }

    public class MenuDTO
    {
        public int CompanyId { get; set; }
        public bool IsActive { get; set; }
        [JsonIgnore]
        public string? EntryBy { get; set; }
        public int RoleId { get; set; }
        public int MenuId { get; set; }
    }

}
