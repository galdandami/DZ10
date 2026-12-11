using Dz10.Homework_12_2.Interfaces;

namespace Dz10.Homework_12_2.Models
{
    public partial class BookContainer : IBookContainer
    {
        private Book[] books;

        public BookContainer(Book[] books)
        {
            this.books = books;
        }
    }
}
