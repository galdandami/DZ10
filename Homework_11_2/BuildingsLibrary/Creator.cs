using System.Collections;

namespace BuildingsLibrary
{
    public partial class Creator
    {
        private static readonly Hashtable buildings = new Hashtable();

        private Creator()
        {
        }

        public static int Count
        {
            get { return buildings.Count; }
        }
    }
}
