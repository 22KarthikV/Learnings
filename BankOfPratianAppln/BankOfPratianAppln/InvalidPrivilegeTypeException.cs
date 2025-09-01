namespace BankOfPratianAppln
{
    /// <summary>
    /// Exception thrown when an invalid privilege type is encountered.
    /// </summary>
    public class InvalidPrivilegeTypeException : ApplicationException
    {
        public InvalidPrivilegeTypeException(string message) : base(message) { }
    }
}