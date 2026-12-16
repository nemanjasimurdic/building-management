using BuildingManagement.Applications.Utilities;
using BuildingManagement.Domain.Models;
using BuildingManagement.Domain.RepositoryInterfaces;

namespace BuildingManagement.Repositories;

public class BuildingRepository : IBuildingRepository
{
    private const string FilePath = "../../../Resources/Data/buildings.csv";

    private readonly List<Building> _buildings;

    public BuildingRepository()
    {
        Serializer<Building> serializer = new Serializer<Building>();
        _buildings = serializer.FromCSV(FilePath);
    }

    public List<Building> GetAll()
    {
        return _buildings;
    }
}
