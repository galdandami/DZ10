using System;
using Dz10.Exercise_11_1.Interfaces;
using Dz10.Exercise_11_1.Models;

namespace Dz10.Exercise_11_1
{
    class Program
    {
        static void Main()
        {
            IBankAccountFactory factory = new BankAccountFactory();

            string number1 = factory.CreateAccount();
            string number2 = factory.CreateAccount(1500m);
            string number3 = factory.CreateAccount(AccountType.Savings);
            string number4 = factory.CreateAccount(2500m, AccountType.Savings);

            Console.WriteLine(factory.GetAccount(number1));
            Console.WriteLine(factory.GetAccount(number2));
            Console.WriteLine(factory.GetAccount(number3));
            Console.WriteLine(factory.GetAccount(number4));

            factory.CloseAccount(number2);

            if (factory.GetAccount(number2) == null)
                Console.WriteLine("Счет " + number2 + " закрыт");
       
        // & "C:\Program Files (x86)\Microsoft SDKs\Windows\v10.0A\bin\NETFX 4.8 Tools\ildasm.exe" "C:\Users\Danis\Documents\TehhProg\dz10\Exercise_11_1\bin\Debug\net10.0\Exercise_11_1.dll"
        // для ILDASM 

        // dotnet run --project C:\Users\Danis\Documents\TehhProg\dz10\Exercise_11_1  
        // для запуска
        }
    }
}
