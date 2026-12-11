using Dz10.Exercise_11_1.Interfaces;

namespace Dz10.Exercise_11_1.Models
{
    public partial class BankAccount : IBankAccount
    {
        private static int lastNumber = 0;
        private string accountNumber;
        private decimal balance;
        private AccountType accountType;

        internal BankAccount()
        {
            lastNumber++;
            accountNumber = lastNumber.ToString();
            balance = 0;
            accountType = AccountType.Checking;
        }

        internal BankAccount(decimal balance) : this()
        {
            this.balance = balance;
        }

        internal BankAccount(AccountType accountType) : this()
        {
            this.accountType = accountType;
        }

        internal BankAccount(decimal balance, AccountType accountType) : this()
        {
            this.balance = balance;
            this.accountType = accountType;
        }

        public string AccountNumber
        {
            get { return accountNumber; }
        }

        public decimal Balance
        {
            get { return balance; }
        }

        public AccountType Type
        {
            get { return accountType; }
        }
    }
}
