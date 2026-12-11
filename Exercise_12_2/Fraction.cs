using System;
using Dz10.Exercise_12_2.Interfaces;

namespace Dz10.Exercise_12_2.Models
{
    public partial class Fraction : IFraction
    {
        private int numerator;
        private int denominator;

        public Fraction(int numerator, int denominator)
        {
            if (denominator == 0)
                throw new ArgumentException("Знаменатель не может быть равен нулю");
            if (denominator < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }
            this.numerator = numerator;
            this.denominator = denominator;
            Reduce();
        }

        public int Numerator
        {
            get { return numerator; }
        }

        public int Denominator
        {
            get { return denominator; }
        }
    }
}
