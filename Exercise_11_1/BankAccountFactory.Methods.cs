using Dz10.Exercise_11_1.Interfaces;

namespace Dz10.Exercise_11_1.Models
{
    public partial class BankAccountFactory
    {
        public string CreateAccount()
        {
            BankAccount account = new BankAccount();
            accounts.Add(account.AccountNumber, account);
            return account.AccountNumber;
        }

        public string CreateAccount(decimal balance)
        {
            BankAccount account = new BankAccount(balance);
            accounts.Add(account.AccountNumber, account);
            return account.AccountNumber;
        }

        public string CreateAccount(AccountType accountType)
        {
            BankAccount account = new BankAccount(accountType);
            accounts.Add(account.AccountNumber, account);
            return account.AccountNumber;
        }

        public string CreateAccount(decimal balance, AccountType accountType)
        {
            BankAccount account = new BankAccount(balance, accountType);
            accounts.Add(account.AccountNumber, account);
            return account.AccountNumber;
        }

        public IBankAccount GetAccount(string accountNumber)
        {
            return (BankAccount)accounts[accountNumber];
        }

        public bool CloseAccount(string accountNumber)
        {
            if (accounts.ContainsKey(accountNumber))
            {
                accounts.Remove(accountNumber);
                return true;
            }
            return false;
        }
    }
}
