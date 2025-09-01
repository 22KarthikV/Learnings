namespace BankOfPratianAppln
{
    /// <summary>
    /// Factory class for creating accounts.
    /// </summary>
    public class AccountFactory
    {
        /// <summary>
        /// Creates an account instance based on the specified account type.
        /// </summary>
        /// <param name="accountType">The type of the account to be created.</param>
        /// <returns>An instance of <see cref="IAccount"/> representing the account.</returns>
        /// <exception cref="ArgumentException">Thrown if the provided account type is invalid.</exception>
        public static IAccount CreateAccount(AccountType accountType)
        {
            switch (accountType)
            {
                case AccountType.SAVINGS:
                    return new SavingsAccount();
                case AccountType.CURRENT:
                    return new CurrentAccount();
                default:
                    throw new ArgumentException("Invalid account type", nameof(accountType));
            }
        }
    }
}