using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
    //public class MasterJobOrderWorkGroup
    //{
    //}

    public class MasterJobOrderWorkGroup : BaseModel
    {
        public byte? WorkGroupId { get; set; }
        [Required(ErrorMessage = "Work Group is required")]

        public string WorkGroup { get; set; }
    }
}
