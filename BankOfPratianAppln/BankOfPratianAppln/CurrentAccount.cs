namespace BankOfPratianAppln
{
    /// <summary>
    /// Represents a current account.
    /// </summary>
    public class CurrentAccount : Account
    {
        public CurrentAccount()
        {
            accNo = "CUR" + IDGenerator.GenerateID();
        }

        public override string GetAccType() => "Current";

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