namespace Dz10.Exercise_11_1.Models
{
    public partial class BankAccount
    {
        public void Deposit(decimal amount)
        {
            if (amount > 0)
                balance += amount;
        }

        public bool Withdraw(decimal amount)
        {
            if (amount > 0 && amount <= balance)
            {
                balance -= amount;
                return true;
            }
            return false;
        }

        public override string ToString()
        {
            string type = accountType == AccountType.Savings ? "сберегательный" : "текущий";
            return "Счет " + accountNumber + ", баланс: " + balance + ", тип: " + type;
        }
    }
}
