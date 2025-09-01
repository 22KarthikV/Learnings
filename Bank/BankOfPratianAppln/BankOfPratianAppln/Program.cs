using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Transactions;
using NLog;

namespace BankOfPratianAppln
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create a new bank instance
            Bank bank = new Bank();

            // Display main menu
            DisplayMenu(bank);

            Console.ReadLine();
        }

        static void DisplayMenu(Bank bank)
        {
            Console.WriteLine("Bank of Pratian Application");
            Console.WriteLine("----------------------------");
            Console.WriteLine("1. Create Account");
            Console.WriteLine("2. Deposit");
            Console.WriteLine("3. Withdraw");
            Console.WriteLine("4. Transfer Funds");
            Console.WriteLine("5. Check Account Balance");
            Console.WriteLine("6. Exit");
            Console.Write("Enter your choice: ");

            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    CreateAccount(bank);
                    break;
                case 2:
                    Deposit(bank);
                    break;
                case 3:
                    Withdraw(bank);
                    break;
                case 4:
                    TransferFunds(bank);
                    break;
                case 5:
                    CheckAccountBalance(bank);
                    break;
                case 6:
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    DisplayMenu(bank);
                    break;
            }
        }

        static void CreateAccount(Bank bank)
        {
            Console.Write("Enter account type (Savings/Current): ");
            string accountType = Console.ReadLine();

            Console.Write("Enter account holder name: ");
            string accountHolderName = Console.ReadLine();

            Console.Write("Enter initial balance: ");
            double initialBalance = Convert.ToDouble(Console.ReadLine());

            try
            {
                bank.CreateAccount(accountType, accountHolderName, initialBalance);
                Console.WriteLine("Account created successfully.");
            }
            catch (InvalidAccountTypeException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            catch (InsufficientBalanceException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            DisplayMenu(bank);
        }

        static void Deposit(Bank bank)
        {
            Console.Write("Enter account number: ");
            string accountNumber = Console.ReadLine();

            Console.Write("Enter deposit amount: ");
            double depositAmount = Convert.ToDouble(Console.ReadLine());

            try
            {
                bank.Deposit(accountNumber, depositAmount);
                Console.WriteLine("Deposit successful.");
            }
            catch (AccountNotFoundException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            catch (InsufficientBalanceException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            DisplayMenu(bank);
        }

        static void Withdraw(Bank bank)
        {
            Console.Write("Enter account number: ");
            string accountNumber = Console.ReadLine();

            Console.Write("Enter withdrawal amount: ");
            double withdrawalAmount = Convert.ToDouble(Console.ReadLine());

            try
            {
                bank.Withdraw(accountNumber, withdrawalAmount);
                Console.WriteLine("Withdrawal successful.");
            }
            catch (AccountNotFoundException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            catch (InsufficientBalanceException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            DisplayMenu(bank);
        }

        static void TransferFunds(Bank bank)
        {
            Console.Write("Enter from account number: ");
            string fromAccountNumber = Console.ReadLine();

            Console.Write("Enter to account number: ");
            string toAccountNumber = Console.ReadLine();

            Console.Write("Enter transfer amount: ");
            double transferAmount = Convert.ToDouble(Console.ReadLine());

            try
            {
                bank.TransferFunds(fromAccountNumber, toAccountNumber, transferAmount);
                Console.WriteLine("Transfer successful.");
            }
            catch (AccountNotFoundException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            catch (InsufficientBalanceException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            DisplayMenu(bank);
        }

        static void CheckAccountBalance(Bank bank)
        {
            Console.Write("Enter account number: ");
            string accountNumber = Console.ReadLine();

            try
            {
                double balance = bank.GetAccountBalance(accountNumber);
                Console.WriteLine("Account balance: " + balance);
            }
            catch (AccountNotFoundException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            DisplayMenu(bank);
        }
    }
}


public class Bank
{
    private Dictionary<string, Account> accounts;
    private AccountManager accountManager;
    private TransactionLog transactionLog;
    private ExternalBankServiceFactory externalBankServiceFactory;

    public Bank()
    {
        accounts = new Dictionary<string, Account>();
        accountManager = new AccountManager();
        transactionLog = new TransactionLog();
        externalBankServiceFactory = new ExternalBankServiceFactory();
    }

    public void CreateAccount(string accountType, string accountHolderName, double initialBalance)
    {
        Account account = accountManager.CreateAccount(accountType, accountHolderName, initialBalance);
        accounts.Add(account.AccountNumber, account);
    }

    public void Deposit(string accountNumber, double amount)
    {
        Account account = GetAccount(accountNumber);
        account.Deposit(amount);
        transactionLog.LogTransaction(new Transaction(account, amount, TransactionType.Deposit));
    }

    public void Withdraw(string accountNumber, double amount)
    {
        Account account = GetAccount(accountNumber);
        account.Withdraw(amount);
        transactionLog.LogTransaction(new Transaction(account, amount, TransactionType.Withdrawal));
    }

    public void TransferFunds(string fromAccountNumber, string toAccountNumber, double amount)
    {
        Account fromAccount = GetAccount(fromAccountNumber);
        Account toAccount = GetAccount(toAccountNumber);
        fromAccount.TransferFunds(toAccount, amount);
        transactionLog.LogTransaction(new Transaction(fromAccount, amount, TransactionType.Transfer));
    }

    public double GetAccountBalance(string accountNumber)
    {
        Account account = GetAccount(accountNumber);
        return account.Balance;
    }

    private Account GetAccount(string accountNumber)
    {
        if (accounts.TryGetValue(accountNumber, out Account account))
        {
            return account;
        }
        throw new AccountNotFoundException("Account not found");
    }

    public class AccountManager
    {
        private PolicyFactory policyFactory;

        public AccountManager()
        {
            policyFactory = new PolicyFactory();
        }

        public Account CreateAccount(string accountType, string accountHolderName, double initialBalance)
        {
            Policy policy = policyFactory.CreatePolicy(accountType);
            Account account = new Account(accountType, accountHolderName, initialBalance, policy);
            return account;
        }
    }



    public class Account
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();

        public string AccountNumber { get; private set; }
        public string Name { get; private set; }
        public string Pin { get; private set; }
        public bool Active { get; private set; }
        public DateTime DateOfOpening { get; private set; }
        public double Balance { get; private set; }
        public PrivilegeType PrivilegeType { get; private set; }
        public Policy Policy { get; private set; }

        public Account(string accountNumber, string name, string pin, PrivilegeType privilegeType, Policy policy)
        {
            AccountNumber = accountNumber;
            Name = name;
            Pin = pin;
            Active = true;
            DateOfOpening = DateTime.Now;
            Balance = 0.0;
            PrivilegeType = privilegeType;
            Policy = policy;
        }

        public void Deposit(double amount)
        {
            logger.Info($"Depositing {amount} into account {AccountNumber}");
            Balance += amount;
        }

        public void Withdraw(double amount)
        {
            if (amount > Balance)
            {
                throw new InsufficientBalanceException("Insufficient balance");
            }
            logger.Info($"Withdrawing {amount} from account {AccountNumber}");
            Balance -= amount;
        }

        public void Transfer(Account toAccount, double amount)
        {
            if (amount > Balance)
            {
                throw new InsufficientBalanceException("Insufficient balance");
            }
            logger.Info($"Transferring {amount} from account {AccountNumber} to account {toAccount.AccountNumber}");
            Balance -= amount;
            toAccount.Deposit(amount);
        }
    }



    public interface IPolicy
    {
        double GetMinBalance();
        double GetRateOfInterest();
    }

    public class Policy : IPolicy
    {
        private double minBalance;
        private double rateOfInterest;

        public Policy(double minBalance, double rateOfInterest)
        {
            this.minBalance = minBalance;
            this.rateOfInterest = rateOfInterest;
        }

        public double GetMinBalance()
        {
            return minBalance;
        }

        public double GetRateOfInterest()
        {
            return rateOfInterest;
        }
    }

    public class PolicyFactory
    {
        private Dictionary<string, Policy> policies;

        public PolicyFactory()
        {
            policies = new Dictionary<string, Policy>();
            policies.Add("SAVINGS-REGULAR", new Policy(5000.0, 4.0));
            policies.Add("SAVINGS-GOLD", new Policy(25000.0, 4.25));
            policies.Add("SAVINGS-PREMIUM", new Policy(100000.0, 4.75));
            policies.Add("CURRENT-REGULAR", new Policy(25000.0, 2.0));
            policies.Add("CURRENT-GOLD", new Policy(100000.0, 2.25));
            policies.Add("CURRENT-PREMIUM", new Policy(300000.0, 2.75));
        }

        public Policy CreatePolicy(string accountType)
        {
            if (policies.TryGetValue(accountType, out Policy policy))
            {
                return policy;
            }
            throw new InvalidPolicyTypeException("Invalid policy type");
        }
    }

    public class Transaction
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();

        public string TransactionId { get; private set; }
        public Account FromAccount { get; private set; }
        public double Amount { get; private set; }
        public TransactionType TransactionType { get; private set; }
        public DateTime TransactionDate { get; private set; }
        public TransactionStatus TransactionStatus { get; private set; }

        public Transaction(Account fromAccount, double amount, TransactionType transactionType)
        {
            TransactionId = Guid.NewGuid().ToString("N").Substring(0, 12);
            FromAccount = fromAccount;
            Amount = amount;
            TransactionType = transactionType;
            TransactionDate = DateTime.Now;
            TransactionStatus = TransactionStatus.Open;
            logger.Info($"Transaction {TransactionId} created for account {FromAccount.AccountNumber}");
        }
    }

    public class TransactionLog
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private Dictionary<string, List<Transaction>> transactions;

        public TransactionLog()
        {
            transactions = new Dictionary<string, List<Transaction>>();
        }

        public void LogTransaction(Transaction transaction)
        {
            logger.Info($"Logging transaction {transaction.TransactionId} for account {transaction.FromAccount.AccountNumber}");
            if (!transactions.TryGetValue(transaction.FromAccount.AccountNumber, out List<Transaction> accountTransactions))
            {
                accountTransactions = new List<Transaction>();
                transactions.Add(transaction.FromAccount.AccountNumber, accountTransactions);
            }
            accountTransactions.Add(transaction);
        }

        public List<Transaction> GetTransactions(string accountNumber)
        {
            if (transactions.TryGetValue(accountNumber, out List<Transaction> accountTransactions))
            {
                return accountTransactions;
            }
            return new List<Transaction>();
        }

        public void UpdateTransactionStatus(string transactionId, TransactionStatus transactionStatus)
        {
            logger.Info($"Updating transaction {transactionId} status to {transactionStatus}");
            foreach (List<Transaction> accountTransactions in transactions.Values)
            {
                foreach (Transaction transaction in accountTransactions)
                {
                    if (transaction.TransactionId == transactionId)
                    {
                        transaction.TransactionStatus = transactionStatus;
                        return;
                    }
                }
            }
        }
    }

    public class ExternalBankServiceFactory
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private Dictionary<string, IExternalBankService> services;

        public ExternalBankServiceFactory()
        {
            services = new Dictionary<string, IExternalBankService>();
            services.Add("ICICI", new ICICIBankService());
            services.Add("CITI", new CITIBankService());
        }

        public IExternalBankService CreateService(string bankCode)
        {
            logger.Info($"Creating external bank service for {bankCode}");
            if (services.TryGetValue(bankCode, out IExternalBankService service))
            {
                return service;
            }
            throw new InvalidBankCodeException("Invalid bank code");
        }
    }

    public interface IExternalBankService
    {
        bool Deposit(string accId, double amt);
    }

    public class ICICIBankService : IExternalBankService
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();

        public bool Deposit(string accountNumber, double amount)
        {
            logger.Info($"Depositing {amount} into ICICI bank account {accountNumber}");
            // Simulate depositing into ICICI bank account
            return true;
        }
    }

    public class CITIBankService : IExternalBankService
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();

        public bool Deposit(string accountNumber, double amount)
        {
            logger.Info($"Depositing {amount} into CITI bank account {accountNumber}");
            // Simulate depositing into CITI bank account
            return true;
        }
    }

    public class AccountNotFoundException : Exception
    {
        public AccountNotFoundException(string message) : base(message) { }
    }

    public class InsufficientBalanceException : Exception
    {
        public InsufficientBalanceException(string message) : base(message) { }
    }

    public class InvalidPolicyTypeException : Exception
    {
        public InvalidPolicyTypeException(string message) : base(message) { }
    }

    public class InvalidBankCodeException : Exception
    {
        public InvalidBankCodeException(string message) : base(message) { }
    }

    public class AccountDoesNotExistException : Exception
    {
        public AccountDoesNotExistException(string message) : base(message) { }
    }

    public class ExternalTransferService : Thread
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private TransactionLog transactionLog;
        private ExternalBankServiceFactory externalBankServiceFactory;

        public ExternalTransferService(TransactionLog transactionLog, ExternalBankServiceFactory externalBankServiceFactory)
        {
            this.transactionLog = transactionLog;
            this.externalBankServiceFactory = externalBankServiceFactory;
        }

        public override void Run()
        {
            while (true)
            {
                // Get all open external transfers
                List<Transaction> openTransfers = transactionLog.GetTransactions(TransactionType.ExternalTransfer);

                foreach (Transaction transfer in openTransfers)
                {
                    // Get the external bank service
                    IExternalBankService service = externalBankServiceFactory.CreateService(transfer.FromAccount.AccountNumber);

                    // Deposit the amount in the external bank
                    service.Deposit(transfer.FromAccount.AccountNumber, transfer.Amount);

                    // Update the transaction status
                    transactionLog.UpdateTransactionStatus(transfer.TransactionId, TransactionStatus.Closed);
                }

                // Sleep for a while before checking again
                Thread.Sleep(1000);
            }
        }
    }

    public class ResultGenerator
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();
        private TransactionLog transactionLog;

        public ResultGenerator(TransactionLog transactionLog)
        {
            this.transactionLog = transactionLog;
        }

        public void PrintAllLogTransactions()
        {
            logger.Info("Printing all log transactions");
            foreach (List<Transaction> accountTransactions in transactionLog.transactions.Values)
            {
                foreach (Transaction transaction in accountTransactions)
                {
                    logger.Info($"Transaction {transaction.TransactionId} - {transaction.FromAccount.AccountNumber} - {transaction.Amount} - {transaction.TransactionType}");
                }
            }
        }

        public void PrintAllLogTransactions(string accountId)
        {
            logger.Info($"Printing all log transactions for account {accountId}");
            if (transactionLog.transactions.TryGetValue(accountId, out List<Transaction> accountTransactions))
            {
                foreach (Transaction transaction in accountTransactions)
                {
                    logger.Info($"Transaction {transaction.TransactionId} - {transaction.FromAccount.AccountNumber} - {transaction.Amount} - {transaction.TransactionType}");
                }
            }
        }

        public void PrintAllLogTransactions(TransactionType transactionType)
        {
            logger.Info($"Printing all log transactions of type {transactionType}");
            foreach (List<Transaction> accountTransactions in transactionLog.transactions.Values)
            {
                foreach (Transaction transaction in accountTransactions)
                {
                    if (transaction.TransactionType == transactionType)
                    {
                        logger.Info($"Transaction {transaction.TransactionId} - {transaction.FromAccount.AccountNumber} - {transaction.Amount} - {transaction.TransactionType}");
                    }
                }
            }
        }

        public void DisplayNoOfAccTypeWise()
        {
            logger.Info("Displaying number of accounts type wise");
            Dictionary<string, int> accountTypeCount = new Dictionary<string, int>();
            foreach (List<Transaction> accountTransactions in transactionLog.transactions.Values)
            {
                foreach (Transaction transaction in accountTransactions)
                {
                    if (accountTypeCount.TryGetValue(transaction.FromAccount.AccountType, out int count))
                    {
                        accountTypeCount[transaction.FromAccount.AccountType] = count + 1;
                    }
                    else
                    {
                        accountTypeCount.Add(transaction.FromAccount.AccountType, 1);
                    }
                }
            }
            foreach (KeyValuePair<string, int> entry in accountTypeCount)
            {
                logger.Info($"Account Type: {entry.Key}, Count: {entry.Value}");
            }
        }

        public void DispTotalWorthOfBank()
        {
            logger.Info("Displaying total worth of bank");
            double totalBalance = 0.0;
            foreach (List<Transaction> accountTransactions in transactionLog.transactions.Values)
            {
                foreach (Transaction transaction in accountTransactions)
                {
                    totalBalance += transaction.Amount;
                }
            }
            logger.Info($"Total balance: {totalBalance}");
        }

        public void DispPolicyInfo()
        {
            logger.Info("Displaying policy information");
            foreach (Policy policy in PolicyFactory.GetPolicies())
            {
                logger.Info($"Policy Type: {policy.PolicyType}, Minimum Balance: {policy.MinimumBalance}, Rate of Interest: {policy.RateOfInterest}");
            }
        }
    }


    public class IDGenerator
    {
        private static int id = 1000;

        public static int GenerateID()
        {
            return id++;
        }
    }

    public interface IAccount
    {
        string AccNo { get; set; }
        string Name { get; set; }
        string Pin { get; set; }
        bool Active { get; set; }
        DateTime DateOfOpening { get; set; }
        double Balance { get; set; }
        PrivilegeType PrivilegeType { get; set; }
        string GetAccType();
        void Open();
        void Close();
    }

    public class Account : IAccount
    {
        public string AccNo { get; set; }
        public string Name { get; set; }
        public string Pin { get; set; }
        public bool Active { get; set; }
        public DateTime DateOfOpening { get; set; }
        public double Balance { get; set; }
        public PrivilegeType PrivilegeType { get; set; }

        public Account(string accNo, string name, string pin, bool active, DateTime dateOfOpening, double balance, PrivilegeType privilegeType)
        {
            AccNo = accNo;
            Name = name;
            Pin = pin;
            Active = active;
            DateOfOpening = dateOfOpening;
            Balance = balance;
            PrivilegeType = privilegeType;
        }

        public string GetAccType()
        {
            return this.GetType().Name.Substring(0, 6);
        }

        public void Open()
        {
            this.Active = true;
        }

        public void Close()
        {
            this.Active = false;
            this.Balance = 0;
        }
    }





}

