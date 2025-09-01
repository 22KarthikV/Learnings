
namespace BankAppExceptionLab
{
    interface IAccount
    {
        void Deposit(int accno, int amount);
        void Withdraw(int accNo, int amount, int pin);
        void Transfer(int fromAccNo, int toAccNo, int amount, int fromAccPin);
        void Close(int accNo, int pin);


    }
}