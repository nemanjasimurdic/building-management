using BuildingManagement.Domain.Models;

namespace BuildingManagement.Domain.RepositoryInterfaces;

public interface IBuildingRepository
{
    List<Building> GetAll();
    void Add(Building building);
    void Update(Building building);
}
