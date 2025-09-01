// File: Enums.cs
using NLog;
using System;
using System.Configuration;
using System.Security.Principal;
using System.Transactions;

namespace BankOfPratianAppln
{
    public enum PrivilegeType
    {
        REGULAR,
        GOLD,
        PREMIUM
    }

    public enum AccountType
    {
        SAVINGS,
        CURRENT
    }

    public enum TransactionTypes
    {
        DEPOSIT,
        WITHDRAW,
        TRANSFER,
        EXTERNALTRANSFER
    }

    public enum TransactionStatus
    {
        OPEN,
        CLOSE
    }
}

// File: IAccount.cs


namespace BankOfPratianAppln
{
    public interface IAccount
    {
        string AccNo { get; }
        string Name { get; set; }
        string Pin { get; set; }
        bool Active { get; set; }
        DateTime DateOfOpening { get; set; }
        double Balance { get; set; }
        PrivilegeType PrivilegeType { get; set; }
        IPolicy Policy { get; set; }

        string GetAccType();
        bool Open();
        bool Close();
    }
}

// File: Account.cs


namespace BankOfPratianAppln
{
    public abstract class Account : IAccount
    {
        public string AccNo { get; protected set; }
        public string Name { get; set; }
        public string Pin { get; set; }
        public bool Active { get; set; }
        public DateTime DateOfOpening { get; set; }
        public double Balance { get; set; }
        public PrivilegeType PrivilegeType { get; set; }
        public IPolicy Policy { get; set; }

        protected Account(string name, string pin, double balance, PrivilegeType privilegeType)
        {
            Name = name;
            Pin = pin;
            Balance = balance;
            PrivilegeType = privilegeType;
            DateOfOpening = DateTime.Now;
            Active = false;
        }

        public abstract string GetAccType();
        public abstract bool Open();
        public abstract bool Close();
    }
}

// File: Savings.cs
namespace BankOfPratianAppln
{
    public class Savings : Account
    {
        public Savings(string name, string pin, double balance, PrivilegeType privilegeType)
            : base(name, pin, balance, privilegeType)
        {
            AccNo = "SAV" + IDGenerator.GenerateID();
        }

        public override string GetAccType() => "Savings";

        public override bool Open()
        {
            Active = true;
            return true;
        }

        public override bool Close()
        {
            Active = false;
            Balance = 0;
            return true;
        }
    }
}

// File: Current.cs
namespace BankOfPratianAppln
{
    public class Current : Account
    {
        public Current(string name, string pin, double balance, PrivilegeType privilegeType)
            : base(name, pin, balance, privilegeType)
        {
            AccNo = "CUR" + IDGenerator.GenerateID();
        }

        public override string GetAccType() => "Current";

        public override bool Open()
        {
            Active = true;
            return true;
        }

        public override bool Close()
        {
            Active = false;
            Balance = 0;
            return true;
        }
    }
}

// File: IDGenerator.cs
namespace BankOfPratianAppln
{
    public static class IDGenerator
    {
        private static int ID = 1000;

        public static int GenerateID()
        {
            return ID++;
        }
    }
}

// File: AccountFactory.cs

namespace BankOfPratianAppln
{
    public class AccountFactory
    {
        public static IAccount CreateAccount(AccountType accountType, string name, string pin, double balance, PrivilegeType privilegeType)
        {
            switch (accountType)
            {
                case AccountType.SAVINGS:
                    return new Savings(name, pin, balance, privilegeType);
                case AccountType.CURRENT:
                    return new Current(name, pin, balance, privilegeType);
                default:
                    throw new InvalidAccountTypeException($"Invalid account type: {accountType}");
            }
        }
    }
}

// File: AccountManager.cs
namespace BankOfPratianAppln
{
    public class AccountManager
    {
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();
        private readonly Dictionary<string, IAccount> accounts = new Dictionary<string, IAccount>();
        private readonly AccountPrivilegeManager privilegeManager = new AccountPrivilegeManager();

        public IAccount CreateAccount(string name, string pin, double balance, PrivilegeType privilegeType, AccountType accType)
        {
            try
            {
                IAccount account = AccountFactory.CreateAccount(accType, name, pin, balance, privilegeType);
                IPolicy policy = PolicyFactory.Instance.CreatePolicy(account.GetAccType(), privilegeType.ToString());
                account.Policy = policy;

                if (balance < policy.GetMinBalance())
                {
                    throw new MinBalanceNeedsToBeMaintainedException($"Minimum balance of {policy.GetMinBalance()} is required to open the account.");
                }

                if (account.Open())
                {
                    accounts[account.AccNo] = account;
                    Logger.Info($"Account created: {account.AccNo}");
                    return account;
                }

                throw new UnableToOpenAccountException("Unable to open the account.");
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "Error creating account");
                throw;
            }
        }

        public bool Withdraw(IAccount fromAccount, double amount, string pin)
        {
            try
            {
                ValidateAccount(fromAccount);
                ValidatePin(fromAccount, pin);
                ValidateBalance(fromAccount, amount);
                ValidateMinBalance(fromAccount, amount);

                fromAccount.Balance -= amount;
                Logger.Info($"Withdrawal: {amount} from {fromAccount.AccNo}");
                LogTransaction(fromAccount.AccNo, TransactionTypes.WITHDRAW, amount);
                return true;
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "Error during withdrawal");
                throw;
            }
        }

        public bool Deposit(IAccount toAccount, double amount)
        {
            try
            {
                ValidateAccount(toAccount);

                toAccount.Balance += amount;
                Logger.Info($"Deposit: {amount} to {toAccount.AccNo}");
                LogTransaction(toAccount.AccNo, TransactionTypes.DEPOSIT, amount);
                return true;
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "Error during deposit");
                throw;
            }
        }

        public bool TransferFunds(Transfer transfer)
        {
            try
            {
                ValidateAccount(transfer.FromAccount);
                ValidateAccount(transfer.ToAccount);
                ValidatePin(transfer.FromAccount, transfer.Pin);
                ValidateBalance(transfer.FromAccount, transfer.Amount);
                ValidateMinBalance(transfer.FromAccount, transfer.Amount);
                ValidateDailyLimit(transfer.FromAccount, transfer.Amount);

                transfer.FromAccount.Balance -= transfer.Amount;
                transfer.ToAccount.Balance += transfer.Amount;

                Logger.Info($"Transfer: {transfer.Amount} from {transfer.FromAccount.AccNo} to {transfer.ToAccount.AccNo}");
                LogTransaction(transfer.FromAccount.AccNo, TransactionTypes.TRANSFER, transfer.Amount);
                return true;
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "Error during fund transfer");
                throw;
            }
        }

        private void ValidateAccount(IAccount account)
        {
            if (account == null || !accounts.ContainsKey(account.AccNo))
            {
                throw new AccountDoesNotExistsException("Account does not exist.");
            }

            if (!account.Active)
            {
                throw new InactiveAccountException("Account is inactive.");
            }
        }

        private void ValidatePin(IAccount account, string pin)
        {
            if (account.Pin != pin)
            {
                throw new InvalidPinException("Invalid PIN provided.");
            }
        }

        private void ValidateBalance(IAccount account, double amount)
        {
            if (account.Balance < amount)
            {
                throw new InsufficientBalanceException("Insufficient balance in the account.");
            }
        }

        private void ValidateMinBalance(IAccount account, double amount)
        {
            if (account.Balance - amount < account.Policy.GetMinBalance())
            {
                throw new MinBalanceNeedsToBeMaintainedException("Transaction would result in balance below minimum required.");
            }
        }

        private void ValidateDailyLimit(IAccount account, double amount)
        {
            double dailyLimit = privilegeManager.GetDailyLimit(account.PrivilegeType);
            double totalTransactions = GetTotalDailyTransactions(account.AccNo);

            if (totalTransactions + amount > dailyLimit)
            {
                throw new DailyLimitExceededException("Daily transaction limit exceeded.");
            }
        }

        private double GetTotalDailyTransactions(string accNo)
        {
            // Implement logic to get total transactions for the day
            // This should use the TransactionLog class
            return 0; // Placeholder
        }

        private void LogTransaction(string accNo, TransactionTypes type, double amount)
        {
            Transaction transaction = new Transaction
            {
                TransID = IDGenerator.GenerateID(),
                FromAccount = accounts[accNo],
                TranDate = DateTime.Now,
                Amount = amount
            };

            TransactionLog.LogTransaction(accNo, type, transaction);
        }
    }
}

// File: AccountPrivilegeManager.cs


namespace BankOfPratianAppln
{
    public class AccountPrivilegeManager
    {
        private static readonly Dictionary<PrivilegeType, double> dailyLimits = new Dictionary<PrivilegeType, double>();

        static AccountPrivilegeManager()
        {
            LoadDailyLimits();
        }

        private static void LoadDailyLimits()
        {
            var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            var settings = config.AppSettings.Settings;

            foreach (string key in settings.AllKeys)
            {
                if (Enum.TryParse(key, out PrivilegeType privilegeType))
                {
                    if (double.TryParse(settings[key].Value, out double limit))
                    {
                        dailyLimits[privilegeType] = limit;
                    }
                }
            }
        }

        public double GetDailyLimit(PrivilegeType privilegeType)
        {
            if (dailyLimits.TryGetValue(privilegeType, out double limit))
            {
                return limit;
            }
            throw new InvalidPrivilegeTypeException($"Invalid privilege type: {privilegeType}");
        }
    }
}

// File: Transaction.cs


namespace BankOfPratianAppln
{
    public class Transaction
    {
        public int TransID { get; set; }
        public IAccount FromAccount { get; set; }
        public DateTime TranDate { get; set; }
        public double Amount { get; set; }
        public TransactionStatus Status { get; set; } = TransactionStatus.OPEN;
    }
}

// File: TransactionLog.cs


namespace BankOfPratianAppln
{
    public static class TransactionLog
    {
        private static readonly Dictionary<string, Dictionary<TransactionTypes, List<Transaction>>> transactionLog = new Dictionary<string, Dictionary<TransactionTypes, List<Transaction>>>();

        public static Dictionary<string, Dictionary<TransactionTypes, List<Transaction>>> GetTransactions()
        {
            return transactionLog;
        }

        public static Dictionary<TransactionTypes, List<Transaction>> GetTransactions(string accNo)
        {
            if (transactionLog.TryGetValue(accNo, out var transactions))
            {
                return transactions;
            }
            throw new TransactionNotFoundException($"No transactions found for account: {accNo}");
        }

        public static List<Transaction> GetTransactions(string accNo, TransactionTypes type)
        {
            var transactions = GetTransactions(accNo);
            if (transactions.TryGetValue(type, out var typeTransactions))
            {
                return typeTransactions;
            }
            throw new InvalidTransactionTypeException($"Invalid transaction type: {type}");
        }

        public static void LogTransaction(string accNo, TransactionTypes type, Transaction transaction)
        {
            if (!transactionLog.ContainsKey(accNo))
            {
                transactionLog[accNo] = new Dictionary<TransactionTypes, List<Transaction>>();
            }

            if (!transactionLog[accNo].ContainsKey(type))
            {
                transactionLog[accNo][type] = new List<Transaction>();
            }

            transactionLog[accNo][type].Add(transaction);
        }
    }
}


// File: IPolicy.cs
namespace BankOfPratianAppln
{
    public interface IPolicy
    {
        double GetMinBalance();
        double GetRateOfInterest();
    }
}

// File: Policy.cs
namespace BankOfPratianAppln
{
    public class Policy : IPolicy
    {
        private readonly double minBalance;
        private readonly double rateOfInterest;

        public Policy(double minBalance, double rateOfInterest)
        {
            this.minBalance = minBalance;
            this.rateOfInterest = rateOfInterest;
        }

        public double GetMinBalance() => minBalance;
        public double GetRateOfInterest() => rateOfInterest;
    }
}

// File: PolicyFactory.cs

namespace BankOfPratianAppln
{
    public class PolicyFactory
    {
        private static PolicyFactory instance;
        private readonly Dictionary<string, IPolicy> policies = new Dictionary<string, IPolicy>();

        private PolicyFactory()
        {
            LoadPolicies();
        }

        public static PolicyFactory Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new PolicyFactory();
                }
                return instance;
            }
        }

        private void LoadPolicies()
        {
            var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            var settings = config.AppSettings.Settings;

            foreach (string key in settings.AllKeys)
            {
                string[] parts = key.Split('-');
                if (parts.Length == 2)
                {
                    string[] values = settings[key].Value.Split(',');
                    if (values.Length == 2 && double.TryParse(values[0], out double minBalance) && double.TryParse(values[1], out double rateOfInterest))
                    {
                        policies[key] = new Policy(minBalance, rateOfInterest);
                    }
                }
            }
        }

        public IPolicy CreatePolicy(string accType, string privilege)
        {
            string key = $"{accType}-{privilege}";
            if (policies.TryGetValue(key, out IPolicy policy))
            {
                return policy;
            }
            throw new InvalidPolicyTypeException($"Invalid policy type: {key}");
        }
    }
}

// File: ExternalAccount.cs
namespace BankOfPratianAppln
{
    public class ExternalAccount
    {
        public string AccNo { get; set; }
        public string BankCode { get; set; }
        public string BankName { get; set; }
    }
}

// File: ExternalTransfer.cs
namespace BankOfPratianAppln
{
    public class ExternalTransfer : Transaction
    {
        public ExternalAccount ToExternalAccount { get; set; }
        public string FromAccPin { get; set; }
    }
}

// File: IExternalBankService.cs
namespace BankOfPratianAppln
{
    public interface IExternalBankService
    {
        bool Deposit(string accId, double amt);
    }
}

// File: ExternalBankServiceFactory.cs


namespace BankOfPratianAppln
{
    public class ExternalBankServiceFactory
    {
        private static ExternalBankServiceFactory instance;
        private readonly Dictionary<string, IExternalBankService> serviceBankPool = new Dictionary<string, IExternalBankService>();

        private ExternalBankServiceFactory()
        {
            LoadExternalBankServices();
        }

        public static ExternalBankServiceFactory Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new ExternalBankServiceFactory();
                }
                return instance;
            }
        }

        private void LoadExternalBankServices()
        {
            var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            var settings = config.AppSettings.Settings;

            foreach (string key in settings.AllKeys)
            {
                if (key.StartsWith("ExternalBank_"))
                {
                    string bankCode = key.Substring(13);
                    string className = settings[key].Value;
                    Type type = Type.GetType(className);
                    if (type != null)
                    {
                        IExternalBankService bankObj = (IExternalBankService)Activator.CreateInstance(type);
                        serviceBankPool[bankCode] = bankObj;
                    }
                }
            }
        }

        public IExternalBankService GetExternalBankService(string bankCode)
        {
            if (serviceBankPool.TryGetValue(bankCode, out IExternalBankService service))
            {
                return service;
            }
            throw new InvalidExternalBankException($"Invalid external bank code: {bankCode}");
        }
    }
}

// File: ICICIBankService.cs
namespace BankOfPratianAppln
{
    public class ICICIBankService : IExternalBankService
    {
        public bool Deposit(string accId, double amt)
        {
            // Simulate deposit to ICICI Bank
            Console.WriteLine($"Depositing {amt} to ICICI Bank account {accId}");
            return true;
        }
    }
}

// File: CITIBankService.cs
namespace BankOfPratianAppln
{
    public class CITIBankService : IExternalBankService
    {
        public bool Deposit(string accId, double amt)
        {
            // Simulate deposit to CITI Bank
            Console.WriteLine($"Depositing {amt} to CITI Bank account {accId}");
            return true;
        }
    }
}

// File: ExternalTransferService.cs

namespace BankOfPratianAppln
{
    public class ExternalTransferService
    {
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();
        private readonly AccountManager accountManager;
        private readonly Thread workerThread;
        private bool isRunning = true;

        public ExternalTransferService(AccountManager accountManager)
        {
            this.accountManager = accountManager;
            workerThread = new Thread(Run);
            workerThread.Start();
        }

        private void Run()
        {
            while (isRunning)
            {
                try
                {
                    ProcessOpenExternalTransfers();
                    Thread.Sleep(60000); // Sleep for 1 minute
                }
                catch (Exception ex)
                {
                    Logger.Error(ex, "Error processing external transfers");
                }
            }
        }

        private void ProcessOpenExternalTransfers()
        {
            var transactions = TransactionLog.GetTransactions();
            foreach (var accountTransactions in transactions.Values)
            {
                if (accountTransactions.TryGetValue(TransactionTypes.EXTERNALTRANSFER, out var externalTransfers))
                {
                    foreach (var transaction in externalTransfers.Where(t => t.Status == TransactionStatus.OPEN))
                    {
                        ProcessExternalTransfer((ExternalTransfer)transaction);
                    }
                }
            }
        }

        private void ProcessExternalTransfer(ExternalTransfer transfer)
        {
            try
            {
                var externalBankService = ExternalBankServiceFactory.Instance.GetExternalBankService(transfer.ToExternalAccount.BankCode);
                bool success = externalBankService.Deposit(transfer.ToExternalAccount.AccNo, transfer.Amount);

                if (success)
                {
                    transfer.Status = TransactionStatus.CLOSE;
                    accountManager.Withdraw(transfer.FromAccount, transfer.Amount, transfer.FromAccPin);
                    Logger.Info($"External transfer completed: {transfer.TransID}");
                }
                else
                {
                    Logger.Warn($"External transfer failed: {transfer.TransID}");
                }
            }
            catch (Exception ex)
            {
                Logger.Error(ex, $"Error processing external transfer: {transfer.TransID}");
            }
        }

        public void Stop()
        {
            isRunning = false;
            workerThread.Join();
        }
    }
}

// File: Program.cs

namespace BankOfPratianAppln
{
    class Program
    {
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();
        private static AccountManager accountManager = new AccountManager();
        private static ExternalTransferService externalTransferService;

        static void Main(string[] args)
        {
            ConfigureNLog();
            externalTransferService = new ExternalTransferService(accountManager);

            try
            {
                while (true)
                {
                    DisplayMainMenu();
                    string choice = Console.ReadLine();
                    ProcessMainMenuChoice(choice);
                }
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "An unexpected error occurred");
                Console.WriteLine("An unexpected error occurred. Please check the logs for details.");
            }
            finally
            {
                externalTransferService.Stop();
            }
        }

        private static void ConfigureNLog()
        {
            var config = new NLog.Config.LoggingConfiguration();
            var logfile = new NLog.Targets.FileTarget("logfile") { FileName = "log.txt" };
            var logconsole = new NLog.Targets.ConsoleTarget("logconsole");

            config.AddRule(LogLevel.Info, LogLevel.Fatal, logconsole);
            config.AddRule(LogLevel.Debug, LogLevel.Fatal, logfile);

            NLog.LogManager.Configuration = config;
        }

        private static void DisplayMainMenu()
        {
            Console.WriteLine("\nBank of Pratian Application");
            Console.WriteLine("1. Account Management");
            Console.WriteLine("2. Transaction Management");
            Console.WriteLine("3. Reports");
            Console.WriteLine("4. Exit");
            Console.Write("Enter your choice: ");
        }

        private static void ProcessMainMenuChoice(string choice)
        {
            switch (choice)
            {
                case "1":
                    AccountManagementMenu();
                    break;
                case "2":
                    TransactionManagementMenu();
                    break;
                case "3":
                    ReportsMenu();
                    break;
                case "4":
                    Environment.Exit(0);
                    break;
                // Continuing from File: Program.cs

                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }

        private static void AccountManagementMenu()
        {
            while (true)
            {
                Console.WriteLine("\nAccount Management");
                Console.WriteLine("1. Create Account");
                Console.WriteLine("2. Close Account");
                Console.WriteLine("3. Back to Main Menu");
                Console.Write("Enter your choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateAccount();
                        break;
                    case "2":
                        CloseAccount();
                        break;
                    case "3":
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }

        private static void CreateAccount()
        {
            Console.Write("Enter name: ");
            string name = Console.ReadLine();
            Console.Write("Enter PIN: ");
            string pin = Console.ReadLine();
            Console.Write("Enter initial balance: ");
            double balance = double.Parse(Console.ReadLine());
            Console.Write("Enter privilege type (REGULAR/GOLD/PREMIUM): ");
            PrivilegeType privilegeType = (PrivilegeType)Enum.Parse(typeof(PrivilegeType), Console.ReadLine(), true);
            Console.Write("Enter account type (SAVINGS/CURRENT): ");
            AccountType accountType = (AccountType)Enum.Parse(typeof(AccountType), Console.ReadLine(), true);

            try
            {
                IAccount account = accountManager.CreateAccount(name, pin, balance, privilegeType, accountType);
                Console.WriteLine($"Account created successfully. Account number: {account.AccNo}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating account: {ex.Message}");
            }
        }

        private static void CloseAccount()
        {
            Console.Write("Enter account number to close: ");
            string accNo = Console.ReadLine();

            try
            {
                // Implement account closure logic in AccountManager
                bool closed = accountManager.CloseAccount(accNo);
                if (closed)
                {
                    Console.WriteLine("Account closed successfully.");
                }
                else
                {
                    Console.WriteLine("Failed to close account.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error closing account: {ex.Message}");
            }
        }

        private static void TransactionManagementMenu()
        {
            while (true)
            {
                Console.WriteLine("\nTransaction Management");
                Console.WriteLine("1. Deposit");
                Console.WriteLine("2. Withdraw");
                Console.WriteLine("3. Transfer Funds");
                Console.WriteLine("4. External Transfer");
                Console.WriteLine("5. Back to Main Menu");
                Console.Write("Enter your choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        DepositFunds();
                        break;
                    case "2":
                        WithdrawFunds();
                        break;
                    case "3":
                        TransferFunds();
                        break;
                    case "4":
                        ExternalTransfer();
                        break;
                    case "5":
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }

        private static void DepositFunds()
        {
            Console.Write("Enter account number: ");
            string accNo = Console.ReadLine();
            Console.Write("Enter amount to deposit: ");
            double amount = double.Parse(Console.ReadLine());

            try
            {
                IAccount account = accountManager.GetAccount(accNo);
                bool success = accountManager.Deposit(account, amount);
                if (success)
                {
                    Console.WriteLine($"Deposit successful. New balance: {account.Balance:C}");
                }
                else
                {
                    Console.WriteLine("Deposit failed.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during deposit: {ex.Message}");
            }
        }

        private static void WithdrawFunds()
        {
            Console.Write("Enter account number: ");
            string accNo = Console.ReadLine();
            Console.Write("Enter amount to withdraw: ");
            double amount = double.Parse(Console.ReadLine());
            Console.Write("Enter PIN: ");
            string pin = Console.ReadLine();

            try
            {
                IAccount account = accountManager.GetAccount(accNo);
                bool success = accountManager.Withdraw(account, amount, pin);
                if (success)
                {
                    Console.WriteLine($"Withdrawal successful. New balance: {account.Balance:C}");
                }
                else
                {
                    Console.WriteLine("Withdrawal failed.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during withdrawal: {ex.Message}");
            }
        }

        private static void TransferFunds()
        {
            Console.Write("Enter from account number: ");
            string fromAccNo = Console.ReadLine();
            Console.Write("Enter to account number: ");
            string toAccNo = Console.ReadLine();
            Console.Write("Enter amount to transfer: ");
            double amount = double.Parse(Console.ReadLine());
            Console.Write("Enter PIN: ");
            string pin = Console.ReadLine();

            try
            {
                IAccount fromAccount = accountManager.GetAccount(fromAccNo);
                IAccount toAccount = accountManager.GetAccount(toAccNo);
                Transfer transfer = new Transfer
                {
                    FromAccount = fromAccount,
                    ToAccount = toAccount,
                    Amount = amount,
                    Pin = pin
                };
                bool success = accountManager.TransferFunds(transfer);
                if (success)
                {
                    Console.WriteLine($"Transfer successful. New balance: {fromAccount.Balance:C}");
                }
                else
                {
                    Console.WriteLine("Transfer failed.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during transfer: {ex.Message}");
            }
        }

        private static void ExternalTransfer()
        {
            Console.Write("Enter from account number: ");
            string fromAccNo = Console.ReadLine();
            Console.Write("Enter to external account number: ");
            string toAccNo = Console.ReadLine();
            Console.Write("Enter external bank code: ");
            string bankCode = Console.ReadLine();
            Console.Write("Enter amount to transfer: ");
            double amount = double.Parse(Console.ReadLine());
            Console.Write("Enter PIN: ");
            string pin = Console.ReadLine();

            try
            {
                IAccount fromAccount = accountManager.GetAccount(fromAccNo);
                ExternalAccount toAccount = new ExternalAccount
                {
                    AccNo = toAccNo,
                    BankCode = bankCode
                };
                ExternalTransfer transfer = new ExternalTransfer
                {
                    FromAccount = fromAccount,
                    ToExternalAccount = toAccount,
                    Amount = amount,
                    FromAccPin = pin
                };
                bool success = accountManager.InitiateExternalTransfer(transfer);
                if (success)
                {
                    Console.WriteLine("External transfer initiated successfully.");
                }
                else
                {
                    Console.WriteLine("External transfer initiation failed.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during external transfer: {ex.Message}");
            }
        }

        private static void ReportsMenu()
        {
            while (true)
            {
                Console.WriteLine("\nReports");
                Console.WriteLine("1. Print All Transactions");
                Console.WriteLine("2. Print Transactions for an Account");
                Console.WriteLine("3. Print Transactions by Type");
                Console.WriteLine("4. Display Total Number of Accounts");
                Console.WriteLine("5. Display Number of Accounts by Type");
                Console.WriteLine("6. Display Total Worth of Bank");
                Console.WriteLine("7. Display Policy Information");
                Console.WriteLine("8. Display All Transfers");
                Console.WriteLine("9. Display All Withdrawals");
                Console.WriteLine("10. Display All Deposits");
                Console.WriteLine("11. Display All Transactions for Today");
                Console.WriteLine("12. Back to Main Menu");
                Console.Write("Enter your choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ResultGenerator.PrintAllLogTransactions();
                        break;
                    case "2":
                        Console.Write("Enter account number: ");
                        ResultGenerator.PrintAllLogTransactions(Console.ReadLine());
                        break;
                    case "3":
                        Console.Write("Enter transaction type (DEPOSIT/WITHDRAW/TRANSFER/EXTERNALTRANSFER): ");
                        ResultGenerator.PrintAllLogTransactions((TransactionTypes)Enum.Parse(typeof(TransactionTypes), Console.ReadLine(), true));
                        break;
                    case "4":
                        Console.WriteLine($"Total number of accounts: {ResultGenerator.GetTotalNoOfAccounts()}");
                        break;
                    case "5":
                        ResultGenerator.DisplayNoOfAccTypeWise();
                        break;
                    case "6":
                        ResultGenerator.DispTotalWorthOfBank();
                        break;
                    case "7":
                        ResultGenerator.DispPolicyInfo();
                        break;
                    case "8":
                        ResultGenerator.DisplayAllTransfers();
                        break;
                    case "9":
                        ResultGenerator.DisplayAllWithdrawals();
                        break;
                    case "10":
                        ResultGenerator.DisplayAllDeposits();
                        break;
                    case "11":
                        ResultGenerator.DisplayAllTransactionsForToday();
                        break;
                    case "12":
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }
    }
}

// File: AccountManager.cs
namespace BankOfPratianAppln
{
    public class AccountManager
    {
        private readonly IAccountRepository accountRepository;
        private readonly ITransactionRepository transactionRepository;

        public AccountManager()
        {
            accountRepository = new AccountRepository();
            transactionRepository = new TransactionRepository();
        }

        public IAccount CreateAccount(string name, string pin, double balance, PrivilegeType privilegeType, AccountType accType)
        {
            // ... (existing logic)

            // Save account to database
            accountRepository.CreateAccount(account);

            return account;
        }

        public bool CloseAccount(string accNo)
        {
            // ... (existing logic)

            // Update account in database
            return accountRepository.UpdateAccount(account);
        }

        // ... (other methods)

        private void LogTransaction(Transaction transaction)
        {
            // ... (existing logic)

            // Save transaction to database
            transactionRepository.CreateTransaction(transaction);
        }
    }
}