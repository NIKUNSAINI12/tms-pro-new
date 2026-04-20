

namespace TMSWebAPI.Models
{
    public class MasterMenu : BaseModel
    {
        public byte RoleId { get; set; }


        public short MenuId { get; set; }

        public string? LinkText { get; set; }

        public string? ActionName { get; set; }

        public string? ControllerName { get; set; }

        public string? AreaName { get; set; }

        public short? ParentMenuId { get; set; }
        public string? ParentMenu { get; set; }
        public string? ModuleName { get; set; }
        public int? ModuleId { get; set; }

        public byte? MenuLevel { get; set; }

        public short? UserId { get; set; }

        public short? SubModuleId { get; set; }
        public string? SubModuleName { get; set; }
        public string? IconName { get; set; }
        public string? Breadcrumb { get; set; }
        public int? MenuOrder { get; set; }



        
        

    }
}
