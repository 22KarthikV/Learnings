namespace BankOfPratianAppln
{
    /// <summary>
    /// Generates various reports and statistics for the bank.
    /// </summary>
    public static class ResultGenerator
    {

       
        /// <summary>
        /// Prints all logged transactions.
        /// </summary>
        public static void PrintAllLogTransactions()
        {
            var allTransactions = TransactionLog.GetTransactions();
            foreach (var accountTransactions in allTransactions)
            {
                Console.WriteLine($"Account: {accountTransactions.Key}");
                foreach (var transactionType in accountTransactions.Value)
                {
                    Console.WriteLine($"  Transaction Type: {transactionType.Key}");
                    foreach (var transaction in transactionType.Value)
                    {
                        Console.WriteLine($"    TransID: {transaction.TransID}, Date: {transaction.TransDate}, Amount: {transaction.Amount}, Status: {transaction.Status}");
                    }
                }
            }
        }

        /// <summary>
        /// Prints all logged transactions for a specific account.
        /// </summary>
        public static void PrintAllLogTransactions(string accountId)
        {
            var accountTransactions = TransactionLog.GetTransactions(accountId);
            Console.WriteLine($"Account: {accountId}");
            foreach (var transactionType in accountTransactions)
            {
                Console.WriteLine($"  Transaction Type: {transactionType.Key}");
                foreach (var transaction in transactionType.Value)
                {
                    Console.WriteLine($"    TransID: {transaction.TransID}, Date: {transaction.TransDate}, Amount: {transaction.Amount}, Status: {transaction.Status}");
                }
            }
        }

        /// <summary>
        /// Prints all logged transactions of a specific type.
        /// </summary>
        public static void PrintAllLogTransactions(TransactionType transactionType)
        {
            var allTransactions = TransactionLog.GetTransactions();
            foreach (var accountTransactions in allTransactions)
            {
                if (accountTransactions.Value.TryGetValue(transactionType, out var transactions))
                {
                    Console.WriteLine($"Account: {accountTransactions.Key}");
                    Console.WriteLine($"  Transaction Type: {transactionType}");
                    foreach (var transaction in transactions)
                    {
                        Console.WriteLine($"    TransID: {transaction.TransID}, Date: {transaction.TransDate}, Amount: {transaction.Amount}, Status: {transaction.Status}");
                    }
                }
            }
        }

        /// <summary>
        /// Gets the total number of accounts in the bank.
        /// </summary>
        public static int GetTotalNoOfAccounts()
        {
            // In a real-world scenario, this would query the database
            // For this example, we'll return a dummy value
            return 100;
        }

        /// <summary>
        /// Displays the number of accounts by account type.
        /// </summary>
        public static void DisplayNoOfAccTypeWise()
        {
            // In a real-world scenario, this would query the database
            // For this example, we'll use dummy values
            Console.WriteLine("Account Type | No Of Accounts");
            Console.WriteLine("-------------|----------------");
            Console.WriteLine("Savings      | 75");
            Console.WriteLine("Current      | 25");
        }

        /// <summary>
        /// Displays the total worth of the bank.
        /// </summary>
        public static void DisplayTotalWorthOfBank()
        {
            // In a real-world scenario, this would sum up all account balances
            // For this example, we'll use a dummy value
            Console.WriteLine($"Total balance available: Rs {12_23_23_344.00:N2}");
        }

        /// <summary>
        /// Displays policy information for all account types and privileges.
        /// </summary>
        public static void DisplayPolicyInfo()
        {
            Console.WriteLine("Policy Type      | Minimum Balance | Rate Of Interest");
            Console.WriteLine("-----------------|-----------------|------------------");
            foreach (AccountType accType in Enum.GetValues(typeof(AccountType)))
            {
                foreach (PrivilegeType privType in Enum.GetValues(typeof(PrivilegeType)))
                {
                    try
                    {
                        IPolicy policy = PolicyFactory.GetInstance().CreatePolicy(accType.ToString(), privType.ToString());
                        Console.WriteLine($"{accType}-{privType,-14}| {policy.GetMinBalance(),-15:N2} | {policy.GetRateOfInterest(),-16:N2}");
                    }
                    catch (InvalidPolicyTypeException)
                    {
                        // Skip invalid policy types
                    }
                }
            }
        }
    }
}