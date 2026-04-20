using System;
using System.Collections.Generic;
using System.Text;

namespace Printing.Models
{
    public class ModelDocketConfig
    {
        public bool IsToPincode { get; set; }
        public bool IsComputerized { get; set; }
        public string FromCity { get; set; }
        public string ToCity { get; set; }
        public string LocationId { get; set; }
        public string LocationName { get; set; }
    }
}
