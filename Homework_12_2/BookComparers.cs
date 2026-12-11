using Dz10.Homework_12_2.Models;

namespace Dz10.Homework_12_2.Services
{
    public static class BookComparers
    {
        public static int CompareByTitle(Book a, Book b)
        {
            return a.Title.CompareTo(b.Title);
        }

        public static int CompareByAuthor(Book a, Book b)
        {
            return a.Author.CompareTo(b.Author);
        }

        public static int CompareByPublisher(Book a, Book b)
        {
            return a.Publisher.CompareTo(b.Publisher);
        }
    }
}
