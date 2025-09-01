namespace BankOfPratianAppln
{
    /// <summary>
    /// Represents an interface for external bank services.
    /// </summary>
    public interface IExternalBankService
    {
        bool Deposit(string accId, double amt);
    }
}