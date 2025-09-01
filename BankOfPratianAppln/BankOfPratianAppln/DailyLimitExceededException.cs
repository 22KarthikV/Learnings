namespace BankOfPratianAppln
{
    /// <summary>
    /// Exception thrown when a transaction exceeds the daily limit.
    /// </summary>
    public class DailyLimitExceededException : ApplicationException
    {
        public DailyLimitExceededException(string message) : base(message) { }
    }
}