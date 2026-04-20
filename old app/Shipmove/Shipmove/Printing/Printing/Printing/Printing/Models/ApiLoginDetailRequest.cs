using System;
using System.Collections.Generic;
using System.Text;

namespace Printing.Models
{
    public class ApiLoginDetailRequest
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public short UserId { get; set; }
        public byte CompanyId { get; set; }
        public short UserTypeMapId { get; set; }
        public short LocationId { get; set; }
        public string LocationCode { get; set; }
    }
}
