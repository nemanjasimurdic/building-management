namespace BuildingManagement.Model;

public class Address
{
    public string Street { get; set; }
    public string HouseNumber { get; set; }

    public Address(string street, string houseNumber)
    {
        Street = street;
        HouseNumber = houseNumber;
    }
}
