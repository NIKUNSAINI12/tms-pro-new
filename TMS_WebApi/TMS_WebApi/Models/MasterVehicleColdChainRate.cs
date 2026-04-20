namespace TMSWebAPI.Models
{
    //public class MasterVehicleColdChainRate
    //{
    //}

    public class MasterVehicleColdChainRate : BaseModel
    {
        public short VehicleId { get; set; }

        public string VehicleNo { get; set; }

        public Decimal OutsideCityDryKmpl { get; set; }

        public Decimal WithinCityDryKmpl { get; set; }

        public Decimal OutsideCityReeferKmpl { get; set; }

        public Decimal WithinCityReeferKmpl { get; set; }

        public Decimal OutsideCityEmptyKmpl { get; set; }

        public Decimal WithinCityEmptyKmpl { get; set; }
    }

}
