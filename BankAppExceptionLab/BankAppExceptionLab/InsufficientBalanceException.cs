
namespace BankAppExceptionLab
{
    [Serializable]
    internal class InsufficientBalanceException : ApplicationException
    {
        public InsufficientBalanceException()
        {
        }

        public InsufficientBalanceException(string? message) : base(message)
        {
        }

        public InsufficientBalanceException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}