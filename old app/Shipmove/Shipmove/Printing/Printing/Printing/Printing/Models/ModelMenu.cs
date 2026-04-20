using System;
using System.Collections.Generic;
using System.Text;

namespace Printing.Models
{
    public class ModelMenu
    {
        public bool IsPRS { get; set; }
        public bool IsDRS { get; set; }
        public bool IsLoadingSheet { get; set; }
        public bool IsStockUpdate { get; set; }
        public bool IsDocket { get; set; }
        public bool IsTripsheet { get; set; }
        public bool IsDriver { get; set; }
        public bool IsScanBox { get; set; }
        public bool IsPrinterSetup { get; set; }
    }
}
