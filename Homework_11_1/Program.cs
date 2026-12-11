using System;
using Dz10.Homework_11_1.Interfaces;
using Dz10.Homework_11_1.Models;

namespace Dz10.Homework_11_1
{
    class Program
    {
        static void Main()
        {
            long residentialNumber = Creator.CreateBuild(32.5, 10, 120, 4, 380, true);
            long officeNumber = Creator.CreateBuild(45.0, 15, 0, 3, 60, "АО Цветок");
            long defaultNumber = Creator.CreateBuild();

            PrintBuilding(residentialNumber);
            PrintBuilding(officeNumber);
            PrintBuilding(defaultNumber);

            Console.WriteLine($"Всего зданий в хеш-таблице: {Creator.Count}");

            Console.WriteLine($"Удаляем здание №{officeNumber}");
            if (Creator.RemoveBuild(officeNumber))
                Console.WriteLine("Здание успешно удалено");

            if (Creator.GetBuild(officeNumber) == null)
                Console.WriteLine($"Здание №{officeNumber} не найдено в хеш-таблице.");

            Console.WriteLine($"Всего зданий после удаления: {Creator.Count}");

            Console.ReadKey();
        }

        static void PrintBuilding(long number)
        {
            IBuilding building = Creator.GetBuild(number);
            if (building != null)
            {
                building.PrintInfo();
                Console.WriteLine();
            }
        }
    }
}
