namespace BuildingManagement.Model;

public class Apartment
{
    public int Number { get; set; }
    public string Description { get; set; }
    public int RoomCount { get; set; }
    public int MaxResidentCount { get; set; }
    public string BuildingCode { get; set; }

    public Apartment(int number, string description, int roomCount, int maxResidentCount, string buildingCode)
    {
        Number = number;
        Description = description;
        RoomCount = roomCount;
        MaxResidentCount = maxResidentCount;
        BuildingCode = buildingCode;
    }
}
