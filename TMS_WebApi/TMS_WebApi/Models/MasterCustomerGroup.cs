using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
    public class MasterCustomerGroup : BaseModel
    {
        public MasterCustomerGroup()
        {
            this.GroupCode = string.Empty;
        }

        public string GroupCode { get; set; }

       
        public string? GroupName { get; set; }
    }
}
