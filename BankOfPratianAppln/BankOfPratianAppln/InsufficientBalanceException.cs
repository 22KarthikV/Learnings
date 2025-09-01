namespace BankOfPratianAppln
{
    /// <summary>
    /// Exception thrown when there is insufficient balance for a transaction.
    /// </summary>
    public class InsufficientBalanceException : ApplicationException
    {
        public InsufficientBalanceException(string message) : base(message) { }
    }
}