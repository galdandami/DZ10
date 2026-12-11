using System;
using Dz10.Exercise_12_2.Interfaces;
using Dz10.Exercise_12_2.Models;

namespace Dz10.Exercise_12_2
{
    class Program
    {
        static void Main()
        {
            Fraction a = new Fraction(1, 2);
            Fraction b = new Fraction(1, 3);

            Console.WriteLine("Числитель: " + a.Numerator + ", знаменатель: " + a.Denominator);
            Console.WriteLine("Числитель: " + b.Numerator + ", знаменатель: " + b.Denominator);       

            Console.WriteLine("a = " + a);
            Console.WriteLine("b = " + b);
            Console.WriteLine("a + b = " + (a + b));
            Console.WriteLine("a - b = " + (a - b));
            Console.WriteLine("a * b = " + (a * b));
            Console.WriteLine("a / b = " + (a / b));
            Console.WriteLine("a % b = " + (a % b));
            Console.WriteLine("a == b: " + (a == b));
            Console.WriteLine("a != b: " + (a != b));
            Console.WriteLine("a < b: " + (a < b));
            Console.WriteLine("a > b: " + (a > b));
            Console.WriteLine("a <= b: " + (a <= b));
            Console.WriteLine("a >= b: " + (a >= b));

            Fraction c = new Fraction(1, 2);
            Console.WriteLine("c = " + c);
            Console.WriteLine("a == c: " + (a == c));

            c++;
            Console.WriteLine("c ++: " + c);
            c--;
            Console.WriteLine("c --: " + c);

            float f = a;
            int i = b;
            Fraction e = 0.25f;
            Console.WriteLine("a как float: " + f);
            Console.WriteLine("b как int: " + i);
            Console.WriteLine("0.25 дробь: " + e);
        }
    }
}
