using Dz10.Homework_12_1.Interfaces;

namespace Dz10.Homework_12_1.Models
{
    public partial class Complex : IComplex
    {
        private double real;
        private double imaginary;

        public Complex(double real, double imaginary)
        {
            this.real = real;
            this.imaginary = imaginary;
        }

        public double Real
        {
            get { return real; }
        }

        public double Imaginary
        {
            get { return imaginary; }
        }
    }
}
