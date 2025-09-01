
namespace BankAppExceptionLab
{
    [Serializable]
    internal class InvalidAmountException : ApplicationException
    {
        public InvalidAmountException()
        {
        }

        public InvalidAmountException(string? message) : base(message)
        {
        }

        public InvalidAmountException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}