
namespace BankAppExceptionLab
{
    /// <summary>
    /// Implements the Account opearations while adhering to the business rules
    /// </summary>
    public class Account : IAccount
    {
        public int AccNo { get; set; }
        public int CurrentBalance { get; set; }
        public int MinimumBalance { get; set; }
        public int Pin { get; set; }
        public bool IsActive { get; set; }

        private const int DefaultMinBalance = 1000;

        public Account(int accNo , int initialbalance , int pin, int minimumBalance = DefaultMinBalance)
        {
            AccNo = accNo;
            CurrentBalance = initialbalance;
            MinimumBalance = minimumBalance;
            Pin = pin;
            IsActive = true;
        }

        /// <summary>
        /// Method to verify the deposit rules
        /// </summary>
        /// <param name="accNo"></param>
        /// <param name="amount"></param>
        /// <exception cref="InvalidAccountNumberException"></exception>
        public void Deposit(int accNo, int amount)
        {
            // valid accNo 
            ValidateAccountNumber(accNo);


            // valid amount (amount > 0)
            ValidateAmount(amount);
            // should be active acc
            ValidateActiveAccount();

            CurrentBalance += amount;
           
        }
        private void ValidateAccountNumber(int accNo)
        {
            if (this.AccNo != accNo)
            {
                throw new InvalidAccountNumberException("Account number not found");
            }
        }

        private void ValidateAmount(int amount)
        {
            if (amount <= 0)
            {
                throw new InvalidAmountException("Amount must be greater than zero");
            }
        }

        private void ValidateActiveAccount()
        {
            if (!IsActive)
            {
                throw new InactiveAccountException("This account is not active");
            }
        }

        public void Withdraw(int accNo, int amount, int pin)
        {
            // valid accno
            ValidateAccountNumber(accNo);
            // valid amount (> 0)
            ValidateAmount (amount);
            // sufficcient balance
            // must maintain min balance 5000-1000 <= 1000
            ValidateSufficientbalance(amount);
            // must be active account
            ValidateActiveAccount();
            // valid pin
            ValidatePin(pin);

            CurrentBalance -= amount;

        }

        private void ValidateSufficientbalance( int amount)
        {
            if ( CurrentBalance - amount < MinimumBalance)
            {
                throw new InsufficientBalanceException("Insufficient balance or minimum balance requirement not met");
            }

        }

        private void ValidatePin(int pin)
        {
            if(this.Pin  != pin)
            {
                throw new InvalidPinException("Invalid PIN");
            }
        }

        public void Transfer(int fromAccNo, int toAccNo, int amount, int fromAccPin)
        {
            // all deposit business rules

            ValidateAccountNumber(fromAccNo);
            ValidatePin(fromAccPin);
            // all withdrawal business rules


            Withdraw(fromAccNo, amount, fromAccPin); 

        }


        public void Close(int accNo, int pin)
        {
            // valid accno
            ValidateAccountNumber (accNo);
            // valid pin
            ValidatePin (pin);

            // balance must be zero

            if (CurrentBalance  != 0)
            {
                throw new AccountOperationException("Account balance must be zero to close the account.");
            }
            IsActive = false;

            // should be active account
            ValidateActiveAccount ();

        }

    }
}