using BuildingManagement.Domain.Models;

namespace BuildingManagement.Domain.RepositoryInterfaces;

public interface IBuildingRepository
{
    List<Building> GetAll();
    void Update(Building building);
}
