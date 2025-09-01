namespace BankOfPratianAppln
{
    /// <summary>
    /// Represents the ICICI Bank service.
    /// </summary>
    public class ICICIBankService : IExternalBankService
    {
        public bool Deposit(string accId, double amt)
        {
            // Simulating deposit to ICICI Bank
            Console.WriteLine($"Deposited {amt} to ICICI Bank account {accId}");
            return true;
        }
    }
}