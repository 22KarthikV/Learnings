namespace BankOfPratianAppln
{
    /// <summary>
    /// Represents a policy for an account, defining the minimum balance and rate of interest.
    /// </summary>
    public class Policy : IPolicy
    {
        private double minBalance;
        private double rateOfInterest;

        /// <summary>
        /// Initializes a new instance of the <see cref="Policy"/> class with the specified minimum balance and rate of interest.
        /// </summary>
        /// <param name="minBalance">The minimum balance required for the account.</param>
        /// <param name="rateOfInterest">The rate of interest applicable to the account.</param>
        public Policy(double minBalance, double rateOfInterest)
        {
            this.minBalance = minBalance;
            this.rateOfInterest = rateOfInterest;
        }

        /// <summary>
        /// Gets the minimum balance required for the account.
        /// </summary>
        /// <returns>The minimum balance.</returns>
        public double GetMinBalance() => minBalance;

        /// <summary>
        /// Gets the rate of interest applicable to the account.
        /// </summary>
        /// <returns>The rate of interest.</returns>
        public double GetRateOfInterest() => rateOfInterest;
    }
}