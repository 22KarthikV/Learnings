
namespace BankAppExceptionLab
{
    [Serializable]
    internal class InvalidPinException : ApplicationException
    {
        public InvalidPinException()
        {
        }

        public InvalidPinException(string? message) : base(message)
        {
        }

        public InvalidPinException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}