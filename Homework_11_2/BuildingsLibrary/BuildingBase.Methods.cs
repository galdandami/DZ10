using System;

namespace BuildingsLibrary
{
    public abstract partial class BuildingBase
    {
        public double GetFloorHeight()
        {
            if (floors == 0) return 0;
            return height / floors;
        }

        public double GetApartmentsPerEntrance()
        {
            if (entrances == 0) return 0;
            return (double)apartments / entrances;
        }

        public double GetApartmentsPerFloor()
        {
            if (floors == 0) return 0;
            return (double)apartments / floors;
        }

        public double GetApartmentsPerFloorPerEntrance()
        {
            if (floors == 0 || entrances == 0) return 0;
            return (double)apartments / (floors * entrances);
        }

        public virtual void PrintInfo()
        {
            Console.WriteLine("=== Информация о здании ===");
            Console.WriteLine($"Уникальный номер     : {BuildingNumber}");
            Console.WriteLine($"Высота               : {Height:F2} м");
            Console.WriteLine($"Этажность            : {Floors}");
            Console.WriteLine($"Количество квартир   : {Apartments}");
            Console.WriteLine($"Количество подъездов : {Entrances}");
            Console.WriteLine($"Высота этажа         : {GetFloorHeight():F2} м");
            Console.WriteLine($"Квартир в подъезде   : {GetApartmentsPerEntrance():F1}");
            Console.WriteLine($"Квартир на этаже     : {GetApartmentsPerFloor():F1}");
            Console.WriteLine($"Квартир на этаже в подъезде: {GetApartmentsPerFloorPerEntrance():F2}");
        }

        public abstract string GetBuildingType();

        public abstract double CalculateMaintenanceCost();
    }
}
