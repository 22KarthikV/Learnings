
namespace BankOfPratianAppln
{
    /// <summary>
    /// Manages bank accounts and transactions.
    /// </summary>
    public class AccountManager
    {
        private Dictionary<string, IAccount> accounts = new Dictionary<string, IAccount>();

        /// <summary>
        /// Creates a new account with the specified details and adds it to the account manager.
        /// </summary>
        /// <param name="name">The name of the account holder.</param>
        /// <param name="pin">The 4-digit PIN for the account.</param>
        /// <param name="balance">The initial balance of the account.</param>
        /// <param name="privilegeType">The privilege level of the account.</param>
        /// <param name="accountType">The type of the account to be created.</param>
        /// <returns>The newly created account.</returns>
        /// <exception cref="ArgumentException">Thrown if name is null or whitespace, PIN is invalid, or balance is negative.</exception>
        /// <exception cref="MinBalanceNeedsToBeMaintainedException">Thrown if the initial balance is below the minimum required balance.</exception>
        /// <exception cref="UnableToOpenAccountException">Thrown if the account cannot be opened.</exception>
        public IAccount CreateAccount(string name, string pin, double balance, PrivilegeType privilegeType, AccountType accountType)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty", nameof(name));

            if (string.IsNullOrWhiteSpace(pin) || pin.Length != 4 || !int.TryParse(pin, out _))
                throw new ArgumentException("PIN must be a 4-digit number", nameof(pin));

            if (balance < 0)
                throw new ArgumentException("Initial balance cannot be negative", nameof(balance));

            IAccount account = AccountFactory.CreateAccount(accountType);
            account.Name = name;
            account.Pin = pin;
            account.Balance = balance;
            account.PrivilegeType = privilegeType;

            IPolicy policy = PolicyFactory.GetInstance().CreatePolicy(accountType.ToString(), privilegeType.ToString());
            if (balance < policy.GetMinBalance())
            {
                throw new MinBalanceNeedsToBeMaintainedException($"Minimum balance of {policy.GetMinBalance()} is required.");
            }

            if (account.Open())
            {
                accounts[account.AccNo] = account;
                return account;
            }

            throw new UnableToOpenAccountException("Failed to open the account");
        }

        /// <summary>
        /// Withdraws a specified amount from an account.
        /// </summary>
        /// <param name="accNo">The account number to withdraw from.</param>
        /// <param name="amount">The amount to withdraw.</param>
        /// <param name="pin">The PIN of the account.</param>
        /// <returns>True if the withdrawal was successful; otherwise, false.</returns>
        /// <exception cref="AccountDoesNotExistException">Thrown if the account does not exist.</exception>
        /// <exception cref="InactiveAccountException">Thrown if the account is inactive.</exception>
        /// <exception cref="InvalidPinException">Thrown if the PIN is incorrect.</exception>
        /// <exception cref="InsufficientBalanceException">Thrown if there is not enough balance to withdraw the specified amount.</exception>
        /// <exception cref="MinBalanceNeedsToBeMaintainedException">Thrown if withdrawal would breach the minimum balance requirement.</exception>
        public bool Withdraw(string accNo, double amount, string pin)
        {
            if (!accounts.TryGetValue(accNo, out IAccount account))
                throw new AccountDoesNotExistException("Account does not exist");

            if (!account.Active)
                throw new InactiveAccountException("Account is inactive");

            if (account.Pin != pin)
                throw new InvalidPinException("Invalid PIN");

            if (account.Balance < amount)
                throw new InsufficientBalanceException("Insufficient balance");

            IPolicy policy = PolicyFactory.GetInstance().CreatePolicy(account.GetAccType(), account.PrivilegeType.ToString());
            if (account.Balance - amount < policy.GetMinBalance())
                throw new MinBalanceNeedsToBeMaintainedException($"Withdrawal would breach minimum balance of {policy.GetMinBalance()}");

            account.Balance -= amount;
            return true;
        }

        /// <summary>
        /// Deposits a specified amount into an account.
        /// </summary>
        /// <param name="accNo">The account number to deposit into.</param>
        /// <param name="amount">The amount to deposit.</param>
        /// <returns>True if the deposit was successful; otherwise, false.</returns>
        /// <exception cref="AccountDoesNotExistException">Thrown if the account does not exist.</exception>
        /// <exception cref="InactiveAccountException">Thrown if the account is inactive.</exception>
        /// <exception cref="ArgumentException">Thrown if the deposit amount is not positive.</exception>
        public bool Deposit(string accNo, double amount)
        {
            if (!accounts.TryGetValue(accNo, out IAccount account))
                throw new AccountDoesNotExistException("Account does not exist");

            if (!account.Active)
                throw new InactiveAccountException("Account is inactive");

            if (amount <= 0)
                throw new ArgumentException("Deposit amount must be positive", nameof(amount));

            account.Balance += amount;
            return true;
        }

        /// <summary>
        /// Transfers funds from one account to another.
        /// </summary>
        /// <param name="transfer">The transfer details including source and destination account numbers, amount, and PIN.</param>
        /// <returns>True if the transfer was successful; otherwise, false.</returns>
        /// <exception cref="AccountDoesNotExistException">Thrown if either the source or destination account does not exist.</exception>
        /// <exception cref="InactiveAccountException">Thrown if either the source or destination account is inactive.</exception>
        /// <exception cref="InvalidPinException">Thrown if the PIN is incorrect.</exception>
        /// <exception cref="InsufficientBalanceException">Thrown if the source account does not have enough balance.</exception>
        /// <exception cref="MinBalanceNeedsToBeMaintainedException">Thrown if the transfer would breach the minimum balance requirement of the source account.</exception>
        /// <exception cref="DailyLimitExceededException">Thrown if the transfer amount exceeds the daily limit for the account.</exception>
        public bool TransferFunds(Transfer transfer)
        {
            
            if (!accounts.TryGetValue(transfer.FromAccNo, out IAccount fromAccount))
                throw new AccountDoesNotExistException("From account does not exist");

            if (!accounts.TryGetValue(transfer.ToAccNo, out IAccount toAccount))
                throw new AccountDoesNotExistException("To account does not exist");

            if (!fromAccount.Active || !toAccount.Active)
                throw new InactiveAccountException("One or both accounts are inactive");

            if (fromAccount.Pin != transfer.Pin)
                throw new InvalidPinException("Invalid PIN");

            if (fromAccount.Balance < transfer.Amount)
                throw new InsufficientBalanceException("Insufficient balance");

            IPolicy policy = PolicyFactory.GetInstance().CreatePolicy(fromAccount.GetAccType(), fromAccount.PrivilegeType.ToString());

            if (fromAccount.Balance - transfer.Amount < policy.GetMinBalance())
                throw new MinBalanceNeedsToBeMaintainedException($"Transfer would breach minimum balance of {policy.GetMinBalance()}");

            double dailyLimit = AccountPrivilegeManager.GetDailyLimit(fromAccount.PrivilegeType);
            if (transfer.Amount > dailyLimit)
                throw new DailyLimitExceededException($"Transfer amount exceeds daily limit of {dailyLimit}");

            fromAccount.Balance -= transfer.Amount;
            toAccount.Balance += transfer.Amount;

            // Here you would also log the transaction
            Transaction transaction = new Transaction
            {
                TransID = IDGenerator.GenerateID(),
                FromAccountNo = transfer.FromAccNo,
                TransDate = DateTime.Now,
                Amount = transfer.Amount,
                Status = TransactionStatus.CLOSE
            };
            TransactionLog.LogTransaction(transfer.FromAccNo, TransactionType.TRANSFER, transaction);
            return true;
      
        }

        /// <summary>
        /// Initiates an external transfer to another bank.
        /// </summary>
        /// <param name="transfer">The external transfer details including the source account number, destination details, amount, and PIN.</param>
        /// <returns>True if the external transfer was successful; otherwise, false.</returns>
        /// <exception cref="AccountDoesNotExistException">Thrown if the source account does not exist.</exception>
        /// <exception cref="InactiveAccountException">Thrown if the source account is inactive.</exception>
        /// <exception cref="InvalidPinException">Thrown if the PIN is incorrect.</exception>
        /// <exception cref="InsufficientBalanceException">Thrown if the source account does not have enough balance.</exception>
        /// <exception cref="MinBalanceNeedsToBeMaintainedException">Thrown if the external transfer would breach the minimum balance requirement of the source account.</exception>
        /// <exception cref="DailyLimitExceededException">Thrown if the external transfer amount exceeds the daily limit for the account.</exception>
        public bool ExternalTransfer(ExternalTransfer transfer)
        {
            if (!accounts.TryGetValue(transfer.FromAccountNo, out IAccount fromAccount))
                throw new AccountDoesNotExistException("From account does not exist");

            if (!fromAccount.Active)
                throw new InactiveAccountException("From account is inactive");

            if (fromAccount.Pin != transfer.FromAccPin)
                throw new InvalidPinException("Invalid PIN");

            if (fromAccount.Balance < transfer.Amount)
                throw new InsufficientBalanceException("Insufficient balance");

            IPolicy policy = PolicyFactory.GetInstance().CreatePolicy(fromAccount.GetAccType(), fromAccount.PrivilegeType.ToString());
            if (fromAccount.Balance - transfer.Amount < policy.GetMinBalance())
                throw new MinBalanceNeedsToBeMaintainedException($"Transfer would breach minimum balance of {policy.GetMinBalance()}");

            double dailyLimit = AccountPrivilegeManager.GetDailyLimit(fromAccount.PrivilegeType);
            if (transfer.Amount > dailyLimit)
                throw new DailyLimitExceededException($"Transfer amount exceeds daily limit of {dailyLimit}");

            // In a real-world scenario, here we would initiate the transfer to the external bank
            // For this example, we'll just deduct the amount from the account

            fromAccount.Balance -= transfer.Amount;

            // Log the transaction
            transfer.TransID = IDGenerator.GenerateID();
            transfer.TransDate = DateTime.Now;
            transfer.Status = TransactionStatus.OPEN;
            TransactionLog.LogTransaction(transfer.FromAccountNo, TransactionType.EXTERNALTRANSFER, transfer);

            return true;
        }

        /// <summary>
        /// Gets the balance of an account.
        /// </summary>
        /// <param name="accNo">The account number.</param>
        /// <param name="pin">The account PIN.</param>
        /// <returns>The account balance.</returns>
        /// <exception cref="AccountDoesNotExistException">Thrown when the account does not exist.</exception>
        /// <exception cref="InvalidPinException">Thrown when the PIN is invalid.</exception>
        public double GetBalance(string accNo, string pin)
        {
            if (!accounts.TryGetValue(accNo, out IAccount account))
                throw new AccountDoesNotExistException("Account does not exist");

            if (account.Pin != pin)
                throw new InvalidPinException("Invalid PIN");

            return account.Balance;
        }
    }
}