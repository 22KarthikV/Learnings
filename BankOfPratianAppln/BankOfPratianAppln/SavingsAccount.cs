namespace BankOfPratianAppln
{
    /// <summary>
    /// Represents a savings account.
    /// </summary>
    public class SavingsAccount : Account
    {
        public SavingsAccount()
        {
            accNo = "SAV" + IDGenerator.GenerateID();
        }

        public override string GetAccType() => "Savings";

        public override bool Open()
        {
            active = true;
            dateOfOpening = DateTime.Now;
            return true;
        }

        public override bool Close()
        {
            active = false;
            balance = 0;
            return true;
        }
    }
}