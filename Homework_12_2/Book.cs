using Dz10.Homework_12_2.Interfaces;

namespace Dz10.Homework_12_2.Models
{
    public partial class Book : IBook
    {
        private string title;
        private string author;
        private string publisher;

        public Book(string title, string author, string publisher)
        {
            this.title = title;
            this.author = author;
            this.publisher = publisher;
        }

        public string Title
        {
            get { return title; }
        }

        public string Author
        {
            get { return author; }
        }

        public string Publisher
        {
            get { return publisher; }
        }
    }
}
