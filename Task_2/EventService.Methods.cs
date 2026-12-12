using System;
using System.Collections.Generic;
using Dz10.Task_2.Models;

namespace Dz10.Task_2.Services
{
    public partial class EventService
    {
        public List<string> GetEvents()
        {
            return events;
        }

        public List<Person> FindPeople(string eventName, List<Person> people)
        {
            List<Person> result = new List<Person>();

            foreach (Person person in people)
            {
                if (string.Compare(person.Hobby, eventName, true) == 0)
                    result.Add(person);
            }

            return result;
        }
    }
}
