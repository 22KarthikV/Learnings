namespace BankOfPratianAppln
{
    /// <summary>
    /// Represents a transaction in the bank.
    /// </summary>
    public class Transaction
    {
        public int TransID { get; set; }
        public string FromAccountNo { get; set; }
        public DateTime TransDate { get; set; }
        public double Amount { get; set; }
        public TransactionStatus Status { get; set; }
    }
}