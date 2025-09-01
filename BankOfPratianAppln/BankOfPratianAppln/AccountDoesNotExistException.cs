namespace BankOfPratianAppln
{
    /// <summary>
    /// Exception thrown when an account does not exist.
    /// </summary>
    public class AccountDoesNotExistException : ApplicationException
    {
        public AccountDoesNotExistException(string message) : base(message) { }
    }
}