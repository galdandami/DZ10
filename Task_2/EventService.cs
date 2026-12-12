using System.Collections.Generic;
using Dz10.Task_2.Interfaces;

namespace Dz10.Task_2.Services
{
    public partial class EventService : IEventService
    {
        private List<string> events = new List<string>
        {
            "футбол",
            "шахматы",
            "рыбалка",
            "чтение",
            "музыка"
        };
    }
}
