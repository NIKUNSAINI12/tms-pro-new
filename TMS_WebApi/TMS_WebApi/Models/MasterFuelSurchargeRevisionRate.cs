namespace TMSWebAPI.Models
{
    public class MasterFuelSurchargeRevisionRate
    {
        public short TransportModeId { get; set; }

        public Decimal Rate { get; set; }

        public bool IsActive { get; set; }

        public string TransportMode { get; set; }

        public short RevisionId { get; set; }
    }

}
