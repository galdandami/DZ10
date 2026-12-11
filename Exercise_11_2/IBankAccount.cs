using BankLibrary.Models;

namespace BankLibrary.Interfaces
{
    public interface IBankAccount
    {
        string AccountNumber { get; }
        decimal Balance { get; }
        AccountType Type { get; }
        void Deposit(decimal amount);
        bool Withdraw(decimal amount);
    }
}
