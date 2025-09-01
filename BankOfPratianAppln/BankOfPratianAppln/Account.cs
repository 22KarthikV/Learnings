namespace BankOfPratianAppln
{
    /// <summary>
    /// Represents an abstract base class for an account, implementing common properties and methods for various account types.
    /// </summary>
    public abstract class Account : IAccount
    {
        /// <summary>
        /// The account number.
        /// </summary>
        protected string accNo;

        /// <summary>
        /// The name of the account holder.
        /// </summary>
        protected string name;

        /// <summary>
        /// The PIN for accessing the account.
        /// </summary>
        protected string pin;

        /// <summary>
        /// Indicates whether the account is active.
        /// </summary>
        protected bool active;

        /// <summary>
        /// The date when the account was opened.
        /// </summary>
        protected DateTime dateOfOpening;

        /// <summary>
        /// The balance of the account.
        /// </summary>
        protected double balance;

        /// <summary>
        /// The privilege type of the account.
        /// </summary>
        protected PrivilegeType privilegeType;

        /// <summary>
        /// Gets the account number.
        /// </summary>
        public string AccNo => accNo;

        /// <summary>
        /// Gets or sets the name of the account holder.
        /// </summary>
        public string Name
        {
            get => name;
            set => name = value;
        }

        /// <summary>
        /// Gets or sets the PIN for accessing the account.
        /// </summary>
        public string Pin
        {
            get => pin;
            set => pin = value;
        }

        /// <summary>
        /// Gets or sets whether the account is active.
        /// </summary>
        public bool Active
        {
            get => active;
            set => active = value;
        }

        /// <summary>
        /// Gets or sets the date when the account was opened.
        /// </summary>
        public DateTime DateOfOpening
        {
            get => dateOfOpening;
            set => dateOfOpening = value;
        }

        /// <summary>
        /// Gets or sets the balance of the account.
        /// </summary>
        public double Balance
        {
            get => balance;
            set => balance = value;
        }

        /// <summary>
        /// Gets or sets the privilege type of the account.
        /// </summary>
        public PrivilegeType PrivilegeType
        {
            get => privilegeType;
            set => privilegeType = value;
        }

        /// <summary>
        /// Abstract method to get the type of the account.
        /// </summary>
        /// <returns>A string representing the type of the account.</returns>
        public abstract string GetAccType();

        /// <summary>
        /// Abstract method to open the account. Implementations should define the logic for opening an account.
        /// </summary>
        /// <returns>True if the account was successfully opened; otherwise, false.</returns>
        public abstract bool Open();

        /// <summary>
        /// Abstract method to close the account. Implementations should define the logic for closing an account.
        /// </summary>
        /// <returns>True if the account was successfully closed; otherwise, false.</returns>
        public abstract bool Close();
    }
}