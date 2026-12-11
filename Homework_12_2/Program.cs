using System;
using Dz10.Homework_12_2.Delegates;
using Dz10.Homework_12_2.Interfaces;
using Dz10.Homework_12_2.Models;
using Dz10.Homework_12_2.Services;

namespace Dz10.Homework_12_2
{
    class Program
    {
        static void Main()
        {
            Book[] books = new Book[]
            {
                new Book("Пар ат", "Тукай", "Татарское книжное издательство"),
                new Book("1984", "Оруэл", "Издательство АСТ"),
                new Book("Преступление и наказание", "Достоевский", "Издательство КФУ")
            };

            IBookContainer container = new BookContainer(books);
            
            Console.WriteLine();
            Console.WriteLine("Сортировка по названию:");
            container.Sort(new BookComparison(BookComparers.CompareByTitle));
            container.Print();

            Console.WriteLine();
            Console.WriteLine("Сортировка по автору:");
            container.Sort(new BookComparison(BookComparers.CompareByAuthor));
            container.Print();

            Console.WriteLine();
            Console.WriteLine("Сортировка по издательству:");
            container.Sort(new BookComparison(BookComparers.CompareByPublisher));
            container.Print();

            Console.WriteLine();
        }
    }
}
