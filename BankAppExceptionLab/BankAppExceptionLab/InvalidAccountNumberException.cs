
namespace BankAppExceptionLab
{
    [Serializable]
    internal class InvalidAccountNumberException : ApplicationException
    {
        public InvalidAccountNumberException()
        {
        }

        public InvalidAccountNumberException(string? message) : base(message)
        {
        }

        public InvalidAccountNumberException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}