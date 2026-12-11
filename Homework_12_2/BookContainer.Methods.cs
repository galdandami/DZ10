using System;
using Dz10.Homework_12_2.Delegates;

namespace Dz10.Homework_12_2.Models
{
    public partial class BookContainer
    {
        public void Sort(BookComparison comparison)
        {
            for (int i = 0; i < books.Length - 1; i++)
            {
                for (int j = 0; j < books.Length - 1 - i; j++)
                {
                    if (comparison(books[j], books[j + 1]) > 0)
                    {
                        Book temp = books[j];
                        books[j] = books[j + 1];
                        books[j + 1] = temp;
                    }
                }
            }
        }

        public void Print()
        {
            foreach (Book book in books)
                Console.WriteLine(book);
        }
    }
}
