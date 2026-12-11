using System;
using Dz10.Homework_11_1.Interfaces;

namespace Dz10.Homework_11_1.Models
{
    public abstract partial class BuildingBase : IBuilding
    {
        private static long lastBuildingNumber = 0;

        private long buildingNumber;
        private double height;
        private int floors;
        private int apartments;
        private int entrances;

        protected BuildingBase()
        {
            buildingNumber = GenerateBuildingNumber();
        }

        protected BuildingBase(double height, int floors, int apartments, int entrances)
        {
            buildingNumber = GenerateBuildingNumber();
            Height = height;
            Floors = floors;
            Apartments = apartments;
            Entrances = entrances;
        }

        private static long GenerateBuildingNumber()
        {
            lastBuildingNumber++;
            return lastBuildingNumber;
        }

        public long BuildingNumber
        {
            get { return buildingNumber; }
        }

        public double Height
        {
            get { return height; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Высота должна быть положительной");
                height = value;
            }
        }

        public int Floors
        {
            get { return floors; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Этажность должна быть положительной");
                floors = value;
            }
        }

        public int Apartments
        {
            get { return apartments; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Количество квартир не может быть отрицательным");
                apartments = value;
            }
        }

        public int Entrances
        {
            get { return entrances; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Количество подъездов должно быть положительным.");
                entrances = value;
            }
        }
    }
}
