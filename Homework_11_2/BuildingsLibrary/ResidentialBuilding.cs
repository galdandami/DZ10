using System;

namespace BuildingsLibrary
{
    public partial class ResidentialBuilding : BuildingBase
    {
        private int residents;
        private bool hasElevator;

        internal ResidentialBuilding() : base()
        {
            Height = 10;
            Floors = 3;
            Apartments = 30;
            Entrances = 2;
            residents = 0;
            hasElevator = false;
        }

        internal ResidentialBuilding(double height, int floors, int apartments, int entrances,
                                     int residents, bool hasElevator)
            : base(height, floors, apartments, entrances)
        {
            Residents = residents;
            HasElevator = hasElevator;
        }

        public int Residents
        {
            get { return residents; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Количество жильцов не может быть отрицательным.");
                residents = value;
            }
        }

        public bool HasElevator
        {
            get { return hasElevator; }
            set { hasElevator = value; }
        }
    }
}
