namespace Dz10.Homework_12_1.Models
{
    public partial class Complex
    {
        public static Complex operator +(Complex a, Complex b)
        {
            return new Complex(a.real + b.real, a.imaginary + b.imaginary);
        }

        public static Complex operator -(Complex a, Complex b)
        {
            return new Complex(a.real - b.real, a.imaginary - b.imaginary);
        }

        public static Complex operator *(Complex a, Complex b)
        {
            return new Complex(a.real * b.real - a.imaginary * b.imaginary, a.real * b.imaginary + a.imaginary * b.real);
        }

        public static bool operator ==(Complex a, Complex b)
        {
            return a.real == b.real && a.imaginary == b.imaginary;
        }

        public static bool operator !=(Complex a, Complex b)
        {
            return !(a == b);
        }
    }
}
