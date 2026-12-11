using System;

namespace Dz10.Homework_11_1.Models
{
    public partial class OfficeBuilding
    {
        public double GetOfficesPerFloor()
        {
            if (Floors == 0) return 0;
            return (double)offices / Floors;
        }

        public double GetOfficesPerEntrance()
        {
            if (Entrances == 0) return 0;
            return (double)offices / Entrances;
        }

        public override string GetBuildingType()
        {
            return "Офисное здание";
        }

        public override double CalculateMaintenanceCost()
        {
            return offices * 3000 + Floors * 2000;
        }

        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine($"Тип здания           : {GetBuildingType()}");
            Console.WriteLine($"Компания             : {company}");
            Console.WriteLine($"Количество офисов    : {Offices}");
            Console.WriteLine($"Офисов на этаже      : {GetOfficesPerFloor():F2}");
            Console.WriteLine($"Офисов на подъезд    : {GetOfficesPerEntrance():F2}");
            Console.WriteLine($"Стоимость обслуживания: {CalculateMaintenanceCost():C}");
        }
    }
}
