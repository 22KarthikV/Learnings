namespace BankOfPratianAppln
{
    /// <summary>
    /// Defines the interface for a policy, including methods to retrieve the minimum balance and rate of interest.
    /// </summary>
    public interface IPolicy
    {
        /// <summary>
        /// Gets the minimum balance required for the account.
        /// </summary>
        /// <returns>The minimum balance.</returns>
        double GetMinBalance();

        /// <summary>
        /// Gets the rate of interest applicable to the account.
        /// </summary>
        /// <returns>The rate of interest.</returns>
        double GetRateOfInterest();
    }
}