namespace BuildingManagement.Domain.Models;

public class Location
{
    public string City { get; set; }
    public string Country { get; set; }

    public Location()
    {
        City = string.Empty;
        Country = string.Empty;
    }

    public Location(string city, string country)
    {
        City = city;
        Country = country;
    }
}
