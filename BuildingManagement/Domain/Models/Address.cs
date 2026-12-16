namespace BuildingManagement.Domain.Models;

public class Address
{
    public string Street { get; set; }
    public string HouseNumber { get; set; }

    public Address()
    {
        Street = string.Empty;
        HouseNumber = string.Empty;
    }

    public Address(string street, string houseNumber)
    {
        Street = street;
        HouseNumber = houseNumber;
    }

    public bool Matches(string query)
    {
        return $"{Street} {HouseNumber}".Contains(query, StringComparison.OrdinalIgnoreCase);
    }
}
