
namespace BankAppExceptionLab
{
    [Serializable]
    internal class InactiveAccountException : ApplicationException
    {
        public InactiveAccountException()
        {
        }

        public InactiveAccountException(string? message) : base(message)
        {
        }

        public InactiveAccountException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}