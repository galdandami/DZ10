namespace Dz10.Homework_11_1.Interfaces
{
    public interface IBuilding
    {
        long BuildingNumber { get; }
        double Height { get; }
        int Floors { get; }
        int Apartments { get; }
        int Entrances { get; }

        double GetFloorHeight();
        string GetBuildingType();
        double CalculateMaintenanceCost();
        void PrintInfo();
    }
}
