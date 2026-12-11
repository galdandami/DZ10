using System;
using Dz10.Exercise_12_1.Interfaces;
using Dz10.Exercise_12_1.Models;

namespace Dz10.Exercise_12_1
{
    class Program
    {
        static void Main()
        {
            IBankAccountFactory factory = new BankAccountFactory();

            string number1 = factory.CreateAccount(1000m, AccountType.Savings);
            string number2 = factory.CreateAccount(1000m, AccountType.Savings);

            BankAccount account1 = (BankAccount)factory.GetAccount(number1);
            BankAccount account2 = (BankAccount)factory.GetAccount(number2);
            BankAccount account3 = account1;


            Console.WriteLine();
            Console.WriteLine(account1);
            Console.WriteLine(account2);
            Console.WriteLine();
            Console.WriteLine("account1 == account2: " + (account1 == account2)); // Должен быть тру, выводит фолз, баг
            Console.WriteLine("account1 != account2: " + (account1 != account2)); // Должен быть фолз, выводит тру, баг
            Console.WriteLine("account1 == account3: " + (account1 == account3));
            Console.WriteLine("account1.Equals(account2): " + account1.Equals(account2));
            Console.WriteLine("account1.Equals(account3): " + account1.Equals(account3));
            Console.WriteLine("Хеш-код account1: " + account1.GetHashCode());
            Console.WriteLine("Хеш-код account2: " + account2.GetHashCode());
            Console.WriteLine("Хеш-код account3: " + account3.GetHashCode());
        }
    }
}
