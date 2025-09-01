namespace BankOfPratianAppln
{
    /// <summary>
    /// Exception thrown when an invalid PIN is provided.
    /// </summary>
    public class InvalidPinException : ApplicationException
    {
        public InvalidPinException(string message) : base(message) { }
    }
}