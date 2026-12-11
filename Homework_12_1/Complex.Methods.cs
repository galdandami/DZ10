namespace Dz10.Homework_12_1.Models
{
    public partial class Complex
    {
        public override bool Equals(object obj)
        {
            Complex other = (Complex)obj;
            return this == other;
        }

        public override int GetHashCode()
        {
            return real.GetHashCode() ^ imaginary.GetHashCode();
        }

        public override string ToString()
        {
            if (imaginary == 0)
                return real.ToString();
            if (real == 0)
                return imaginary + "i";
            if (imaginary < 0)
                return real + " - " + (-imaginary) + "i";
            return real + " + " + imaginary + "i";
        }
    }
}
