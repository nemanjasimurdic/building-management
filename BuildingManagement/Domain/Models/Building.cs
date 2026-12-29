using BuildingManagement.Applications.UtilityInterfaces;
using BuildingManagement.Domain.Models.Enums;

namespace BuildingManagement.Domain.Models;

public class Building : ISerializable
{
    public string Code { get; set; }
    public Address Address { get; set; }
    public string Neighborhood { get; set; }
    public Location Location { get; set; }
    public int FloorCount { get; set; }
    public string ManagerJmbg { get; set; }
    public BuildingStatus Status { get; set; }

    public Building()
    {
        Code = string.Empty;
        Address = new Address();
        Neighborhood = string.Empty;
        Location = new Location();
        ManagerJmbg = string.Empty;
    }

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

    public bool IsPending()
    {
        return Status == BuildingStatus.Pending;
    }

    public bool IsApproved()
    {
        return Status == BuildingStatus.Approved;
    }

    public void Approve()
    {
        if (!IsPending())
        {
            throw new InvalidOperationException("Only a pending building can be approved.");
        }
        Status = BuildingStatus.Approved;
    }

    public void Reject()
    {
        if (!IsPending())
        {
            throw new InvalidOperationException("Only a pending building can be rejected.");
        }
        Status = BuildingStatus.Rejected;
    }

    public bool MatchesAddress(string query)
    {
        return Address.Matches(query);
    }

    public bool MatchesNeighborhood(string query)
    {
        return Neighborhood.Contains(query, StringComparison.OrdinalIgnoreCase);
    }

    public bool HasFloorCount(int floorCount)
    {
        return FloorCount == floorCount;
    }

    public string[] ToCSV()
    {
        return
        [
            Code ?? string.Empty,
            Address.Street ?? string.Empty,
            Address.HouseNumber ?? string.Empty,
            Neighborhood ?? string.Empty,
            Location.City ?? string.Empty,
            Location.Country ?? string.Empty,
            FloorCount.ToString(),
            ManagerJmbg ?? string.Empty,
            Status.ToString()
        ];
    }

    public void FromCSV(string[] values)
    {
        Code = values[0];
        Address = new Address(values[1], values[2]);
        Neighborhood = values[3];
        Location = new Location(values[4], values[5]);
        FloorCount = int.Parse(values[6]);
        ManagerJmbg = values[7];
        Status = Enum.Parse<BuildingStatus>(values[8]);
    }
}
