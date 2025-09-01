namespace BankOfPratianAppln
{
    /// <summary>
    /// Represents an external transfer transaction.
    /// </summary>
    public class ExternalTransfer : Transaction
    {
        public ExternalAccount ToExternalAccount { get; set; }
        public string FromAccPin { get; set; }
    }
}