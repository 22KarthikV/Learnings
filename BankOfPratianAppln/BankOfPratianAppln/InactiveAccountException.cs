namespace BankOfPratianAppln
{
    /// <summary>
    /// Exception thrown when an account is inactive.
    /// </summary>
    public class InactiveAccountException : ApplicationException
    {
        public InactiveAccountException(string message) : base(message) { }
    }
}