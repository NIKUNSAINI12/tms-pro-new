using System;
using System.Collections.Generic;
using System.Text;

namespace Printing.Models
{
    public class MasterVehicle
    {
        public string FtlTypeName { get; set; }

        public short VehicleId { get; set; }
        public string VehicleNo { get; set; }

        public short VehicleTypeId { get; set; }

        public short VendorId { get; set; }

        public byte FtlTypeId { get; set; }

        public short LocationId { get; set; }

        public byte VendorTypeId { get; set; }

        public int? StartKm { get; set; }

        public string VehicleTypeName { get; set; }

        public string VendorTypeName { get; set; }

        public Decimal? Capacity { get; set; }

        public string VendorName { get; set; }

        public string LocationName { get; set; }
        public string DriverName { get; set; }
        public int DriverCount { get; set; }

    }
}
