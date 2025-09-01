
namespace BankAppExceptionLab
{
    class Program
    {
        static List<Account> accounts = new List<Account>();

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\nBank System");
                Console.WriteLine("1. Create New Account");
                Console.WriteLine("2. Perform Account Operation");
                Console.WriteLine("3. List All Accounts");
                Console.WriteLine("4. Exit");
                Console.Write("Enter your choice (1-4): ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Invalid input. Please enter a number between 1 and 4.");
                    continue;
                }

                try
                {
                    switch (choice)
                    {
                        case 1:
                            CreateNewAccount();
                            break;
                        case 2:
                            PerformAccountOperation();
                            break;
                        case 3:
                            ListAllAccounts();
                            break;
                        case 4:
                            Console.WriteLine("Thank you for using our banking system. Goodbye!");
                            return;
                        default:
                            Console.WriteLine("Invalid choice. Please enter a number between 1 and 4.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }

        static void CreateNewAccount()
        {
            Console.Write("Enter initial balance: ");
            if (!int.TryParse(Console.ReadLine(), out int initialBalance))
            {
                Console.WriteLine("Invalid initial balance. Account creation cancelled.");
                return;
            }

            Console.Write("Enter PIN: ");
            if (!int.TryParse(Console.ReadLine(), out int pin))
            {
                Console.WriteLine("Invalid PIN. Account creation cancelled.");
                return;
            }

            int newAccountNumber = accounts.Count + 1001; // Simple account number generation
            Account newAccount = new Account(newAccountNumber, initialBalance, pin);
            accounts.Add(newAccount);

            Console.WriteLine($"Account created successfully. Your account number is: {newAccountNumber}");
        }

        static void PerformAccountOperation()
        {
            Console.Write("Enter your account number: ");
            if (!int.TryParse(Console.ReadLine(), out int accountNumber))
            {
                Console.WriteLine("Invalid account number.");
                return;
            }

            Account account = accounts.FirstOrDefault(a => a.AccNo == accountNumber);
            if (account == null)
            {
                Console.WriteLine("Account not found.");
                return;
            }

            Console.WriteLine("\nAccount Operations");
            Console.WriteLine("1. Deposit");
            Console.WriteLine("2. Withdraw");
            Console.WriteLine("3. Check Balance");
            Console.WriteLine("4. Close Account");
            Console.Write("Enter your choice (1-4): ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Invalid input. Operation cancelled.");
                return;
            }

            switch (choice)
            {
                case 1:
                    PerformDeposit(account);
                    break;
                case 2:
                    PerformWithdrawal(account);
                    break;
                case 3:
                    CheckBalance(account);
                    break;
                case 4:
                    CloseAccount(account);
                    break;
                default:
                    Console.WriteLine("Invalid choice. Operation cancelled.");
                    break;
            }
        }

        static void ListAllAccounts()
        {
            if (accounts.Count == 0)
            {
                Console.WriteLine("No accounts found.");
                return;
            }

            Console.WriteLine("\nAll Accounts:");
            foreach (var account in accounts)
            {
                Console.WriteLine($"Account Number: {account.AccNo}, Balance: {account.CurrentBalance}, Active: {account.IsActive}");
            }
        }

        static void PerformDeposit(Account account)
        {
            Console.Write("Enter amount to deposit: ");
            if (int.TryParse(Console.ReadLine(), out int amount))
            {
                account.Deposit(account.AccNo, amount);
                Console.WriteLine($"Successfully deposited {amount}. New balance: {account.CurrentBalance}");
            }
            else
            {
                Console.WriteLine("Invalid amount entered.");
            }
        }

        static void PerformWithdrawal(Account account)
        {
            Console.Write("Enter amount to withdraw: ");
            if (int.TryParse(Console.ReadLine(), out int amount))
            {
                Console.Write("Enter PIN: ");
                if (int.TryParse(Console.ReadLine(), out int pin))
                {
                    account.Withdraw(account.AccNo, amount, pin);
                    Console.WriteLine($"Successfully withdrawn {amount}. New balance: {account.CurrentBalance}");
                }
                else
                {
                    Console.WriteLine("Invalid PIN entered.");
                }
            }
            else
            {
                Console.WriteLine("Invalid amount entered.");
            }
        }

        static void CheckBalance(Account account)
        {
            Console.WriteLine($"Current balance: {account.CurrentBalance}");
        }

        static void CloseAccount(Account account)
        {
            Console.Write("Enter PIN to close account: ");
            if (int.TryParse(Console.ReadLine(), out int pin))
            {
                account.Close(account.AccNo, pin);
                Console.WriteLine("Account closed successfully.");
            }
            else
            {
                Console.WriteLine("Invalid PIN entered.");
            }
        }
    }
}