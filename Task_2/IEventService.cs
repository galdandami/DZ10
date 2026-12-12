using System.Collections.Generic;
using Dz10.Task_2.Models;

namespace Dz10.Task_2.Interfaces
{
    public interface IEventService
    {
        List<string> GetEvents();
        List<Person> FindPeople(string eventName, List<Person> people);
    }
}
