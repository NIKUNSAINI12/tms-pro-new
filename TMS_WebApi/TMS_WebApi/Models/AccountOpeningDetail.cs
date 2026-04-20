namespace TMSWebAPI.Models
{
    public class AccountOpeningDetail : Base
    {
        public bool IsChecked { get; set; }

        public short LocationId { get; set; }

        public string? LocationCode { get; set; }

        public short AccountId { get; set; }
        public byte? CompanyId { get; set; }

        public string? AccountCode { get; set; }

        public string? AccountDescription { get; set; }

        public Decimal DebitAmount { get; set; }

        public Decimal CreditAmount { get; set; }

        public string FinYear { get; set; }
        public string? EntryBy { get; set; }

    }
}
