using System;

namespace Dz10.Exercise_12_2.Models
{
    public partial class Fraction
    {
        private void Reduce() // сокращение через нод
        {
            int a = Math.Abs(numerator);
            int b = denominator;
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            int gcd = a;
            if (gcd > 1)
            {
                numerator /= gcd;
                denominator /= gcd;
            }
        }

        public override bool Equals(object obj)
        {
            if (obj is Fraction)
            {
                Fraction other = (Fraction)obj;
                return this == other;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return numerator.GetHashCode() ^ denominator.GetHashCode();
        }

        public override string ToString()
        {
            if (denominator == 1)
                return numerator.ToString();
            return numerator + "/" + denominator;
        }
    }
}
