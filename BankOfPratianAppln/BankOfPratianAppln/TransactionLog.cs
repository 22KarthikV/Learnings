namespace BankOfPratianAppln
{
    /// <summary>
    /// Manages and logs all transactions in the bank.
    /// </summary>
    public static class TransactionLog
    {
        private static Dictionary<string, Dictionary<TransactionType, List<Transaction>>> transactionLog = new Dictionary<string, Dictionary<TransactionType, List<Transaction>>>();

        /// <summary>
        /// Logs a new transaction.
        /// </summary>
        public static void LogTransaction(string accNo, TransactionType type, Transaction transaction)
        {
            if (!transactionLog.ContainsKey(accNo))
            {
                transactionLog[accNo] = new Dictionary<TransactionType, List<Transaction>>();
            }

            if (!transactionLog[accNo].ContainsKey(type))
            {
                transactionLog[accNo][type] = new List<Transaction>();
            }

            transactionLog[accNo][type].Add(transaction);
        }

        /// <summary>
        /// Gets all transactions for a specific account and transaction type.
        /// </summary>
        public static List<Transaction> GetTransactions(string accNo, TransactionType type)
        {
            if (transactionLog.TryGetValue(accNo, out var accountTransactions))
            {
                if (accountTransactions.TryGetValue(type, out var transactions))
                {
                    return transactions;
                }
            }
            return new List<Transaction>();
        }

        /// <summary>
        /// Gets all transactions for a specific account.
        /// </summary>
        public static Dictionary<TransactionType, List<Transaction>> GetTransactions(string accNo)
        {
            if (transactionLog.TryGetValue(accNo, out var accountTransactions))
            {
                return accountTransactions;
            }
            return new Dictionary<TransactionType, List<Transaction>>();
        }

        /// <summary>
        /// Gets all transactions in the bank.
        /// </summary>
        public static Dictionary<string, Dictionary<TransactionType, List<Transaction>>> GetTransactions()
        {
            return transactionLog;
        }
    }
}