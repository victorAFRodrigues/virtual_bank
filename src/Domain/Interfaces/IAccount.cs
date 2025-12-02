namespace VirtualBank.Interfaces
{    
    public interface IAccount
    {
        void Deposit(decimal amount);
        void Withdraw(decimal amount);
        void Transfer(decimal amount, IAccount toAccount);
    }
}