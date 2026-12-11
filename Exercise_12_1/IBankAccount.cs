using Dz10.Exercise_12_1.Models;

namespace Dz10.Exercise_12_1.Interfaces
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
