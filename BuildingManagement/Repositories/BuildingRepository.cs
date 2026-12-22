using BuildingManagement.Applications.Utilities;
using BuildingManagement.Domain.Models;
using BuildingManagement.Domain.RepositoryInterfaces;

namespace BuildingManagement.Repositories;

public class BuildingRepository : IBuildingRepository
{
    private const string FilePath = "../../../Resources/Data/buildings.csv";

    private readonly Serializer<Building> _serializer;
    private readonly List<Building> _buildings;

    public BuildingRepository()
    {
        _serializer = new Serializer<Building>();
        _buildings = _serializer.FromCSV(FilePath);
    }

    public List<Building> GetAll()
    {
        return _buildings;
    }

    public void Add(Building building)
    {
        _buildings.Add(building);
        _serializer.ToCSV(FilePath, _buildings);
    }

    public void Update(Building building)
    {
        int index = _buildings.FindIndex(stored => stored.Code == building.Code);
        if (index >= 0)
        {
            _buildings[index] = building;
        }
        _serializer.ToCSV(FilePath, _buildings);
    }
}
