
namespace BankAppExceptionLab
{
    [Serializable]
    internal class AccountOperationException : ApplicationException
    {
        public AccountOperationException()
        {
        }

        public AccountOperationException(string? message) : base(message)
        {
        }

        public AccountOperationException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}