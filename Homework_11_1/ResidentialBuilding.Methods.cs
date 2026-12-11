using System;

namespace Dz10.Homework_11_1.Models
{
    public partial class ResidentialBuilding
    {
        public double GetResidentsPerApartment()
        {
            if (Apartments == 0) return 0;
            return (double)residents / Apartments;
        }

        public double GetResidentsPerEntrance()
        {
            if (Entrances == 0) return 0;
            return (double)residents / Entrances;
        }

        public override string GetBuildingType()
        {
            return "Жилой дом";
        }

        public override double CalculateMaintenanceCost()
        {
            double baseCost = Apartments * 1500;
            if (hasElevator) baseCost += Floors * 5000;
            return baseCost;
        }

        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine($"Тип здания           : {GetBuildingType()}");
            Console.WriteLine($"Количество жильцов   : {Residents}");
            Console.WriteLine($"Наличие лифта        : {(hasElevator ? "Да" : "Нет")}");
            Console.WriteLine($"Жильцов на квартиру  : {GetResidentsPerApartment():F2}");
            Console.WriteLine($"Жильцов на подъезд   : {GetResidentsPerEntrance():F2}");
            Console.WriteLine($"Стоимость обслуживания: {CalculateMaintenanceCost():C}");
        }
    }
}
