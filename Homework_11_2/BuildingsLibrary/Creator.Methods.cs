namespace BuildingsLibrary
{
    public partial class Creator
    {
        public static long CreateBuild()
        {
            ResidentialBuilding building = new ResidentialBuilding();
            buildings.Add(building.BuildingNumber, building);
            return building.BuildingNumber;
        }

        public static long CreateBuild(double height, int floors, int apartments, int entrances)
        {
            ResidentialBuilding building = new ResidentialBuilding(
                height, floors, apartments, entrances, 0, false);
            buildings.Add(building.BuildingNumber, building);
            return building.BuildingNumber;
        }

        public static long CreateBuild(double height, int floors, int apartments, int entrances,
                                       int residents, bool hasElevator)
        {
            ResidentialBuilding building = new ResidentialBuilding(
                height, floors, apartments, entrances, residents, hasElevator);
            buildings.Add(building.BuildingNumber, building);
            return building.BuildingNumber;
        }

        public static long CreateBuild(double height, int floors, int apartments, int entrances,
                                       int offices, string company)
        {
            OfficeBuilding building = new OfficeBuilding(
                height, floors, apartments, entrances, offices, company);
            buildings.Add(building.BuildingNumber, building);
            return building.BuildingNumber;
        }

        public static IBuilding GetBuild(long number)
        {
            return buildings[number] as IBuilding;
        }

        public static bool RemoveBuild(long number)
        {
            if (buildings.ContainsKey(number))
            {
                buildings.Remove(number);
                return true;
            }
            return false;
        }
    }
}
