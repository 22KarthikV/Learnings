using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Security.Principal;

namespace BankOfPratianAppln
{

    class Program
    {
        static AccountManager accountManager = new AccountManager();
        

        static void Main(string[] args)
        {
            while (true)
            {
                try
                {
                    DisplayMainMenu();
                    string choice = Console.ReadLine();
                    ProcessMainMenuChoice(choice);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An error occurred: {ex.Message}");
                }
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                Console.Clear();
            }
        }

        static void DisplayMainMenu()
        {
            Console.WriteLine("=== Bank of Pratian Main Menu ===");
            Console.WriteLine("1. Account Operations");
            Console.WriteLine("2. Transactions");
            Console.WriteLine("3. Reports");
            Console.WriteLine("0. Exit");
            Console.Write("Enter your choice: ");
        }

        static void ProcessMainMenuChoice(string choice)
        {
            switch (choice)
            {
                case "1":
                    AccountOperationsMenu();
                    break;
                case "2":
                    TransactionsMenu();
                    break;
                case "3":
                    ReportsMenu();
                    break;
                case "0":
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }

        static void AccountOperationsMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Account Operations Menu ===");
                Console.WriteLine("1. Create Account");
                Console.WriteLine("2. Check Balance");
                Console.WriteLine("3. Back to Main Menu");
                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        CreateAccount();
                        break;
                    case "2":
                        CheckBalance();
                        break;
                    case "3":
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }

                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }

        static void TransactionsMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Transactions Menu ===");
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
                        Deposit();
                        break;
                    case "2":
                        Withdraw();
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

                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }

        static void ReportsMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Reports Menu ===");
                Console.WriteLine("1. Print All Transactions");
                Console.WriteLine("2. Print Account Transactions");
                Console.WriteLine("3. Print Transactions by Type");
                Console.WriteLine("4. Display Total Accounts");
                Console.WriteLine("5. Display Accounts by Type");
                Console.WriteLine("6. Display Total Bank Worth");
                Console.WriteLine("7. Display Policy Information");
                Console.WriteLine("8. Back to Main Menu");
                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        ResultGenerator.PrintAllLogTransactions();
                        break;
                    case "2":
                        PrintAccountTransactions();
                        break;
                    case "3":
                        PrintTransactionsByType();
                        break;
                    case "4":
                        Console.WriteLine($"Total number of accounts: {ResultGenerator.GetTotalNoOfAccounts()}");
                        break;
                    case "5":
                        ResultGenerator.DisplayNoOfAccTypeWise();
                        break;
                    case "6":
                        ResultGenerator.DisplayTotalWorthOfBank();
                        break;
                    case "7":
                        ResultGenerator.DisplayPolicyInfo();
                        break;
                    case "8":
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }

                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }

        static void CreateAccount()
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

            IAccount account = accountManager.CreateAccount(name, pin, balance, privilegeType, accountType);
            Console.WriteLine($"Account created successfully. Account number: {account.AccNo}");
        }

        static void CheckBalance()
        {
            Console.Write("Enter account number: ");
            string accNo = Console.ReadLine();
            Console.Write("Enter PIN: ");
            string pin = Console.ReadLine();

            try
            {
                double balance = accountManager.GetBalance(accNo, pin);
                Console.WriteLine($"Account Balance: {balance}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        static void Deposit()
        {
            Console.Write("Enter account number: ");
            string accNo = Console.ReadLine();
            Console.Write("Enter amount to deposit: ");
            double amount = double.Parse(Console.ReadLine());

            bool success = accountManager.Deposit(accNo, amount);
            if (success)
            {
                Console.WriteLine("Deposit successful.");
            }
        }

        static void Withdraw()
        {
            Console.Write("Enter account number: ");
            string accNo = Console.ReadLine();
            Console.Write("Enter amount to withdraw: ");
            double amount = double.Parse(Console.ReadLine());
            Console.Write("Enter PIN: ");
            string pin = Console.ReadLine();

            bool success = accountManager.Withdraw(accNo, amount, pin);
            if (success)
            {
                Console.WriteLine("Withdrawal successful.");
            }
        }

        static void TransferFunds()
        {
            Transfer transfer = new Transfer();
            Console.Write("Enter from account number: ");
            transfer.FromAccNo = Console.ReadLine();
            Console.Write("Enter to account number: ");
            transfer.ToAccNo = Console.ReadLine();
            Console.Write("Enter amount to transfer: ");
            transfer.Amount = double.Parse(Console.ReadLine());
            Console.Write("Enter PIN: ");
            transfer.Pin = Console.ReadLine();

            bool success = accountManager.TransferFunds(transfer);
            if (success)
            {
                Console.WriteLine("Transfer successful.");
            }
        }

        static void ExternalTransfer()
        {
            ExternalTransfer transfer = new ExternalTransfer();
            Console.Write("Enter from account number: ");
            transfer.FromAccountNo = Console.ReadLine();
            Console.Write("Enter amount to transfer: ");
            transfer.Amount = double.Parse(Console.ReadLine());
            Console.Write("Enter PIN: ");
            transfer.FromAccPin = Console.ReadLine();

            transfer.ToExternalAccount = new ExternalAccount();
            Console.Write("Enter external account number: ");
            transfer.ToExternalAccount.AccNo = Console.ReadLine();
            Console.Write("Enter external bank code (e.g., ICICI, CITI): ");
            transfer.ToExternalAccount.BankCode = Console.ReadLine();
            Console.Write("Enter external bank name: ");
            transfer.ToExternalAccount.BankName = Console.ReadLine();

            bool success = accountManager.ExternalTransfer(transfer);
            if (success)
            {
                Console.WriteLine("External transfer initiated successfully.");
            }
        }

        static void PrintAccountTransactions()
        {
            Console.Write("Enter account number: ");
            string accNo = Console.ReadLine();
            ResultGenerator.PrintAllLogTransactions(accNo);
        }

        static void PrintTransactionsByType()
        {
            Console.Write("Enter transaction type (DEPOSIT/WITHDRAW/TRANSFER/EXTERNALTRANSFER): ");
            TransactionType type = (TransactionType)Enum.Parse(typeof(TransactionType), Console.ReadLine(), true);
            ResultGenerator.PrintAllLogTransactions(type);
        }
    }
}