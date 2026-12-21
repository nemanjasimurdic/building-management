using BuildingManagement.Domain.Models;
using BuildingManagement.Domain.Models.Enums;

namespace BuildingManagement.WPF.DTOs;

public class ManagerBuildingDTO
{
    public string Code { get; set; }
    public string Street { get; set; }
    public string HouseNumber { get; set; }
    public string Neighborhood { get; set; }
    public string City { get; set; }
    public string Country { get; set; }
    public int FloorCount { get; set; }
    public BuildingStatus Status { get; set; }

    public ManagerBuildingDTO(Building building)
    {
        Code = building.Code;
        Street = building.Address.Street;
        HouseNumber = building.Address.HouseNumber;
        Neighborhood = building.Neighborhood;
        City = building.Location.City;
        Country = building.Location.Country;
        FloorCount = building.FloorCount;
        Status = building.Status;
    }
}
