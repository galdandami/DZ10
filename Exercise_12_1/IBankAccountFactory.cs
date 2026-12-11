using Dz10.Exercise_12_1.Models;

namespace Dz10.Exercise_12_1.Interfaces
{
    public interface IBankAccountFactory
    {
        string CreateAccount();
        string CreateAccount(decimal balance);
        string CreateAccount(AccountType accountType);
        string CreateAccount(decimal balance, AccountType accountType);
        IBankAccount GetAccount(string accountNumber);
        bool CloseAccount(string accountNumber);
    }
}
