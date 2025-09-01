namespace BankOfPratianAppln
{
    /// <summary>
    /// Exception thrown when the minimum balance requirement is not met.
    /// </summary>
    public class MinBalanceNeedsToBeMaintainedException : ApplicationException
    {
        public MinBalanceNeedsToBeMaintainedException(string message) : base(message) { }
    }
}