using Dz10.Task_2.Interfaces;

namespace Dz10.Task_2.Models
{
    public partial class Person : IPerson
    {
        private string name;
        private string hobby;
        private string reaction;

        public Person(string name, string hobby, string reaction)
        {
            this.name = name;
            this.hobby = hobby;
            this.reaction = reaction;
        }

        public string Name
        {
            get { return name; }
        }

        public string Hobby
        {
            get { return hobby; }
        }

        public string Reaction
        {
            get { return reaction; }
        }
    }
}
