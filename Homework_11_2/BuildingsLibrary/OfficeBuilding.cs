using System;

namespace BuildingsLibrary
{
    public partial class OfficeBuilding : BuildingBase
    {
        private int offices;
        private string company;

        internal OfficeBuilding() : base()
        {
            Height = 10;
            Floors = 3;
            Apartments = 0;
            Entrances = 2;
            offices = 0;
            company = "Не указано";
        }

        internal OfficeBuilding(double height, int floors, int apartments, int entrances,
                                int offices, string company)
            : base(height, floors, apartments, entrances)
        {
            Offices = offices;
            Company = company;
        }

        public int Offices
        {
            get { return offices; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Количество офисов не может быть отрицательным.");
                offices = value;
            }
        }

        public string Company
        {
            get { return company; }
            set { company = value ?? "Не указано"; }
        }
    }
}
