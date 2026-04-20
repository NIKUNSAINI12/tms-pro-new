using System;
using System.Collections.Generic;
using System.Text;

namespace Printing.Models
{
    public class ModelResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string DocumentId { get; set; }
        public string DocumentNo { get; set; }
    }
}
