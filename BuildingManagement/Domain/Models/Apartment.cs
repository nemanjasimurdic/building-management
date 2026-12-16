using BuildingManagement.Applications.UtilityInterfaces;

namespace BuildingManagement.Domain.Models;

public class Apartment : ISerializable
{
    public int Number { get; set; }
    public string Description { get; set; }
    public int RoomCount { get; set; }
    public int MaxResidentCount { get; set; }
    public string BuildingCode { get; set; }

    public Apartment()
    {
        Description = string.Empty;
        BuildingCode = string.Empty;
    }

    public Apartment(int number, string description, int roomCount, int maxResidentCount, string buildingCode)
    {
        Number = number;
        Description = description;
        RoomCount = roomCount;
        MaxResidentCount = maxResidentCount;
        BuildingCode = buildingCode;
    }

    public string[] ToCSV()
    {
        return
        [
            Number.ToString(),
            Description ?? string.Empty,
            RoomCount.ToString(),
            MaxResidentCount.ToString(),
            BuildingCode ?? string.Empty
        ];
    }

    public void FromCSV(string[] values)
    {
        Number = int.Parse(values[0]);
        Description = values[1];
        RoomCount = int.Parse(values[2]);
        MaxResidentCount = int.Parse(values[3]);
        BuildingCode = values[4];
    }
}
