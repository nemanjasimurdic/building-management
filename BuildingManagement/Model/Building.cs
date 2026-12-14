using BuildingManagement.Model.Enums;

namespace BuildingManagement.Model;

public class Building
{
    public string Code { get; set; }
    public Address Address { get; set; }
    public string Neighborhood { get; set; }
    public Location Location { get; set; }
    public int FloorCount { get; set; }
    public string ManagerJmbg { get; set; }
    public BuildingStatus Status { get; set; }

    public Building(string code, Address address, string neighborhood, Location location, int floorCount, string managerJmbg, BuildingStatus status)
    {
        Code = code;
        Address = address;
        Neighborhood = neighborhood;
        Location = location;
        FloorCount = floorCount;
        ManagerJmbg = managerJmbg;
        Status = status;
    }
}
