namespace BankOfPratianAppln
{
    /// <summary>
    /// Exception thrown when an invalid policy type is encountered.
    /// </summary>
    public class InvalidPolicyTypeException : ApplicationException
    {
        public InvalidPolicyTypeException(string message) : base(message) { }
    }
}