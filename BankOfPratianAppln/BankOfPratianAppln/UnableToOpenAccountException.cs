namespace BankOfPratianAppln
{
    /// <summary>
    /// Exception thrown when an account cannot be opened.
    /// </summary>
    public class UnableToOpenAccountException : ApplicationException
    {
        public UnableToOpenAccountException(string message) : base(message) { }
    }
}