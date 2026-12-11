namespace Dz10.Exercise_12_1.Models
{
    public partial class BankAccount
    {
        public static bool operator ==(BankAccount a, BankAccount b)
        {
            if ((object)a == null && (object)b == null){

                return true;
            }
            if ((object)a == null || (object)b == null){

                
                return false;
            }
            return a.accountNumber == b.accountNumber && a.balance == b.balance && a.accountType == b.accountType;
        }

        public static bool operator !=(BankAccount a, BankAccount b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            BankAccount other = obj as BankAccount;
            return this == other;
        }

        public override int GetHashCode() // => HashCode.Combine(accountNumber, balance, accountType);
        {
            return accountNumber.GetHashCode() ^ balance.GetHashCode() ^ accountType.GetHashCode();
        }

    }
}
