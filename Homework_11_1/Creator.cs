using System.Collections;

namespace Dz10.Homework_11_1.Models
{
    public partial class Creator
    {
        private static Hashtable buildings = new Hashtable();

        public static int Count
        {
            get { return buildings.Count; }
        }
    }
}
