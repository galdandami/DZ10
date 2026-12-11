namespace Dz10.Homework_12_2.Models
{
    public partial class Book
    {
        public override string ToString()
        {
            return title + " | " + author + " | " + publisher;
        }
    }
}
