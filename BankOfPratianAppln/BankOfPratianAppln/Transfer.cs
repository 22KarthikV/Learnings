namespace BankOfPratianAppln
{
    /// <summary>
    /// Represents a transfer between two accounts.
    /// </summary>
    public class Transfer
    {
        /// <summary>
        /// Gets or sets the account number from which the amount is being transferred.
        /// </summary>
        public string FromAccNo { get; set; }

        /// <summary>
        /// Gets or sets the account number to which the amount is being transferred.
        /// </summary>
        public string ToAccNo { get; set; }

        /// <summary>
        /// Gets or sets the amount to be transferred.
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        /// Gets or sets the PIN for authorization of the transfer.
        /// </summary>
        public string Pin { get; set; }
    }
}