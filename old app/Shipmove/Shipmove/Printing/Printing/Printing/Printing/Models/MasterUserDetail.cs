using System;
using System.Collections.Generic;
using System.Text;

namespace Printing.Models
{
    public class MasterUserDetail
    {
        public short UserId { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public byte CompanyId { get; set; }
        public short UserTypeMapId { get; set; }
        public short LocationId { get; set; }
        public string LocationCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string CompanyName { get; set; }
        public ModelMenu menu { get; set; }
    }
}
