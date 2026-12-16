using BuildingManagement.Applications.Utilities;
using BuildingManagement.Domain.Models;
using BuildingManagement.Domain.RepositoryInterfaces;
using BuildingManagement.WPF.DTOs;

namespace BuildingManagement.Applications.UseCases;

public class BuildingService : IBuildingRepository
{
    private readonly IBuildingRepository _repository;

    public BuildingService()
    {
        _repository = Injector.CreateInstance<IBuildingRepository>();
    }

    public List<Building> GetAll()
    {
        return _repository.GetAll();
    }

    public List<Building> GetAllApproved(bool sortByFloorCount)
    {
        IEnumerable<Building> approvedBuildings = GetAll().Where(building => building.IsApproved());
        if (sortByFloorCount)
        {
            approvedBuildings = approvedBuildings.OrderBy(building => building.FloorCount);
        }
        return approvedBuildings.ToList();
    }

    public List<BuildingDTO> GetAllApprovedDTO(bool sortByFloorCount)
    {
        return GetAllApproved(sortByFloorCount).Select(building => new BuildingDTO(building)).ToList();
    }
}
