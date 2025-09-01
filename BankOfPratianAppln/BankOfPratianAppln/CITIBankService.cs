namespace BankOfPratianAppln
{
    /// <summary>
    /// Represents the CITI Bank service.
    /// </summary>
    public class CITIBankService : IExternalBankService
    {
        public bool Deposit(string accId, double amt)
        {
            // Simulating deposit to CITI Bank
            Console.WriteLine($"Deposited {amt} to CITI Bank account {accId}");
            return true;
        }
    }
}