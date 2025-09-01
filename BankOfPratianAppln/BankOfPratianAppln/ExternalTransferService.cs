namespace BankOfPratianAppln
{
    /// <summary>
    /// Service for handling external transfers.
    /// </summary>
    public class ExternalTransferService
    {
        private AccountManager accountManager;

        public ExternalTransferService(AccountManager accountManager)
        {
            this.accountManager = accountManager;
        }

        public void ProcessPendingTransfers()
        {
            var allTransactions = TransactionLog.GetTransactions();
            foreach (var accountTransactions in allTransactions)
            {
                if (accountTransactions.Value.TryGetValue(TransactionType.EXTERNALTRANSFER, out var transactions))
                {
                    foreach (var transaction in transactions)
                    {
                        if (transaction.Status == TransactionStatus.OPEN)
                        {
                            ProcessExternalTransfer((ExternalTransfer)transaction);
                        }
                    }
                }
            }
        }

        private void ProcessExternalTransfer(ExternalTransfer transfer)
        {
            try
            {
                IExternalBankService bankService = ExternalBankServiceFactory.GetInstance()
                    .CreateExternalBankService(transfer.ToExternalAccount.BankCode);

                bool success = bankService.Deposit(transfer.ToExternalAccount.AccNo, transfer.Amount);

                if (success)
                {
                    transfer.Status = TransactionStatus.CLOSE;
                    Console.WriteLine($"External transfer {transfer.TransID} completed successfully.");
                }
                else
                {
                    Console.WriteLine($"External transfer {transfer.TransID} failed. Please try again later.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing external transfer {transfer.TransID}: {ex.Message}");
            }
        }
    }
}