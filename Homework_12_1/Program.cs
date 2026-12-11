using System;
using Dz10.Homework_12_1.Interfaces;
using Dz10.Homework_12_1.Models;

namespace Dz10.Homework_12_1
{
    class Program
    {
        static void Main()
        {
            Complex a = new Complex(2, 3);
            Complex b = new Complex(1, -4);

            IComplex complex = a;
            Console.WriteLine("Действительная часть: " + complex.Real + ", мнимая часть: " + complex.Imaginary);

            Console.WriteLine("a = " + a);
            Console.WriteLine("b = " + b);
            Console.WriteLine("a + b = " + (a + b));
            Console.WriteLine("a - b = " + (a - b));
            Console.WriteLine("a * b = " + (a * b));
            Console.WriteLine("a == b: " + (a == b));
            Console.WriteLine("a != b: " + (a != b));
            Console.WriteLine("a == a: " + (a == a));
        }
    }
}
