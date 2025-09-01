namespace BankOfPratianAppln
{
    /// <summary>
    /// Represents an external account for fund transfers to other banks.
    /// </summary>
    public class ExternalAccount
    {
        public string AccNo { get; set; }
        public string BankCode { get; set; }
        public string BankName { get; set; }
    }
}