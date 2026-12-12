using System;
using System.Collections.Generic;
using Dz10.Task_2.Interfaces;
using Dz10.Task_2.Models;
using Dz10.Task_2.Services;

namespace Dz10.Task_2
{
    class Program
    {
        static void Main()
        {
            List<Person> people = new List<Person>
            {
                new Person("Иван", "футбол", "Ура, футбол!"),
                new Person("Мария", "шахматы", "Сыграем партию?"),
                new Person("Олег", "рыбалка", "Наловим рыбы!"),
                new Person("Анна", "чтение", "Возьму с собой книгу."),
                new Person("Сергей", "музыка", "Споем.")
            };

            IEventService eventService = new EventService();
            List<string> events = eventService.GetEvents();

            Console.WriteLine("Доступные мероприятия:");
            for (int i = 0; i < events.Count; i++)
                Console.WriteLine((i + 1) + ". " + events[i]);

            Console.Write("Введите мероприятие: ");
            string eventName = Console.ReadLine();

            // int number;
            // if (int.TryParse(eventName, out number))
            // {
            //     if (number >= 1 && number <= events.Count)
            //         eventName = events[number - 1];
            // }

            List<Person> found = eventService.FindPeople(eventName, people);

            if (found.Count == 0)
            {
                Console.WriteLine("Никто не увлекается этим событием.");
                return;
            }

            foreach (Person person in found)
                Console.WriteLine(person.Name + ": " + person.Reaction);
        }
    }
}
