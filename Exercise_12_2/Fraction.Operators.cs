using System;

namespace Dz10.Exercise_12_2.Models
{
    public partial class Fraction
    {
        public static Fraction operator +(Fraction a, Fraction b)
        {
            return new Fraction(a.numerator * b.denominator + b.numerator * a.denominator, a.denominator * b.denominator);
        }

        public static Fraction operator -(Fraction a, Fraction b)
        {
            return new Fraction(a.numerator * b.denominator - b.numerator * a.denominator, a.denominator * b.denominator);
        }

        public static Fraction operator *(Fraction a, Fraction b)
        {
            return new Fraction(a.numerator * b.numerator, a.denominator * b.denominator);
        }

        public static Fraction operator /(Fraction a, Fraction b)
        {
            if (b.numerator == 0)
                throw new DivideByZeroException("Деление на ноль");
            return new Fraction(a.numerator * b.denominator, a.denominator * b.numerator);
        }

        public static Fraction operator %(Fraction a, Fraction b)
        {
            Fraction quotient = a / b; // rez delenia
            int whole = quotient.numerator / quotient.denominator; //целая часть от рез деления
            return a - b * whole; // первое числ - произ второго числ на целую часть
        }

        public static Fraction operator ++(Fraction a)
        {
            return a + new Fraction(1, 1);
        }

        public static Fraction operator --(Fraction a)
        {
            return a - new Fraction(1, 1);
        }

        public static bool operator ==(Fraction a, Fraction b)
        {
            return a.numerator == b.numerator && a.denominator == b.denominator;
        }

        public static bool operator !=(Fraction a, Fraction b)
        {
            return !(a == b);
        }

        public static bool operator <(Fraction a, Fraction b) // крест на крес
        {
            return a.numerator * b.denominator < b.numerator * a.denominator;
        }

        public static bool operator >(Fraction a, Fraction b)
        {
            return a.numerator * b.denominator > b.numerator * a.denominator;
        }

        public static bool operator <=(Fraction a, Fraction b)
        {
            return a.numerator * b.denominator <= b.numerator * a.denominator;
        }

        public static bool operator >=(Fraction a, Fraction b)
        {
            return a.numerator * b.denominator >= b.numerator * a.denominator;
        }

        public static implicit operator float(Fraction a) // без implicit пришлось бы писать (float)f в например float x = f.(при explicit)
        {
            return (float)a.numerator / a.denominator;
        }

        public static implicit operator int(Fraction a)
        {
            return a.numerator / a.denominator;
        }

        public static implicit operator Fraction(int value)
        {
            return new Fraction(value, 1);
        }

        public static implicit operator Fraction(float value)
        {
            return new Fraction((int)(value * 1000), 1000);
        }
    }
}
