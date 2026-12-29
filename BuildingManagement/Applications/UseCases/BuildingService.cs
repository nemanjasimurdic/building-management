using BuildingManagement.Applications.Utilities;
using BuildingManagement.Domain.Models;
using BuildingManagement.Domain.Models.Enums;
using BuildingManagement.Domain.RepositoryInterfaces;
using BuildingManagement.WPF.DTOs;

namespace BuildingManagement.Applications.UseCases;

public class BuildingService : IBuildingRepository
{
    private readonly IBuildingRepository _repository;
    private readonly IApartmentRepository _apartmentRepository;
    private readonly IUserRepository _userRepository;

    public BuildingService()
    {
        _repository = Injector.CreateInstance<IBuildingRepository>();
        _apartmentRepository = Injector.CreateInstance<IApartmentRepository>();
        _userRepository = Injector.CreateInstance<IUserRepository>();
    }

    public List<Building> GetAll()
    {
        return _repository.GetAll();
    }

    public void Add(Building building)
    {
        _repository.Add(building);
    }

    public void Create(string code, string street, string houseNumber, string neighborhood, string city, string country, int floorCount, string managerJmbg)
    {
        EnsureCodeIsFree(code);
        EnsureManagerExists(managerJmbg);
        Add(new Building(code, new Address(street, houseNumber), neighborhood, new Location(city, country), floorCount, managerJmbg, BuildingStatus.Pending));
    }

    public void Update(Building building)
    {
        _repository.Update(building);
    }

    public void Approve(string buildingCode)
    {
        Building building = GetByCode(buildingCode);
        building.Approve();
        Update(building);
    }

    public void Reject(string buildingCode)
    {
        Building building = GetByCode(buildingCode);
        building.Reject();
        Update(building);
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
        return ToDTOs(GetAllApproved(sortByFloorCount));
    }

    public List<Building> GetApprovedByManagerJmbg(string managerJmbg)
    {
        return SearchApproved(building => building.ManagerJmbg == managerJmbg);
    }

    public List<Building> GetByManagerJmbg(string managerJmbg)
    {
        return GetAll()
            .Where(building => building.ManagerJmbg == managerJmbg)
            .Where(building => building.Status == BuildingStatus.Pending || building.Status == BuildingStatus.Approved)
            .ToList();
    }

    public List<ManagerBuildingDTO> GetByManagerJmbgDTO(string managerJmbg)
    {
        return ToManagerDTOs(GetByManagerJmbg(managerJmbg));
    }

    public List<Building> SearchByAddress(string query)
    {
        return SearchApproved(building => building.MatchesAddress(query));
    }

    public List<BuildingDTO> SearchByAddressDTO(string query)
    {
        return ToDTOs(SearchByAddress(query));
    }

    public List<Building> SearchByNeighborhood(string query)
    {
        return SearchApproved(building => building.MatchesNeighborhood(query));
    }

    public List<BuildingDTO> SearchByNeighborhoodDTO(string query)
    {
        return ToDTOs(SearchByNeighborhood(query));
    }

    public List<Building> SearchByFloorCount(int floorCount)
    {
        return SearchApproved(building => building.HasFloorCount(floorCount));
    }

    public List<BuildingDTO> SearchByFloorCountDTO(int floorCount)
    {
        return ToDTOs(SearchByFloorCount(floorCount));
    }

    public List<Building> SearchByRoomCount(int roomCount)
    {
        return SearchApprovedByApartment(apartment => apartment.HasRoomCount(roomCount));
    }

    public List<BuildingDTO> SearchByRoomCountDTO(int roomCount)
    {
        return ToDTOs(SearchByRoomCount(roomCount));
    }

    public List<Building> SearchByMaxResidentCount(int maxResidentCount)
    {
        return SearchApprovedByApartment(apartment => apartment.HasMaxResidentCount(maxResidentCount));
    }

    public List<BuildingDTO> SearchByMaxResidentCountDTO(int maxResidentCount)
    {
        return ToDTOs(SearchByMaxResidentCount(maxResidentCount));
    }

    public List<Building> SearchByRoomAndResidentCount(int roomCount, int maxResidentCount, LogicalOperator op)
    {
        return SearchApprovedByApartment(apartment => apartment.MatchesRoomAndResidentCount(roomCount, maxResidentCount, op));
    }

    public List<BuildingDTO> SearchByRoomAndResidentCountDTO(int roomCount, int maxResidentCount, LogicalOperator op)
    {
        return ToDTOs(SearchByRoomAndResidentCount(roomCount, maxResidentCount, op));
    }

    private Building? FindByCode(string buildingCode)
    {
        return GetAll().FirstOrDefault(building => building.Code == buildingCode);
    }

    private Building GetByCode(string buildingCode)
    {
        return FindByCode(buildingCode)
            ?? throw new InvalidOperationException("Building does not exist.");
    }

    private void EnsureCodeIsFree(string code)
    {
        if (FindByCode(code) != null)
        {
            throw new InvalidOperationException("Building code already exists.");
        }
    }

    private void EnsureManagerExists(string managerJmbg)
    {
        User? manager = _userRepository.GetByJmbg(managerJmbg);
        if (manager == null || manager.Role != UserRole.Manager)
        {
            throw new InvalidOperationException("Manager with this JMBG does not exist.");
        }
    }

    private List<Building> SearchApproved(Func<Building, bool> condition)
    {
        return GetAllApproved(sortByFloorCount: false).Where(condition).ToList();
    }

    private List<Building> SearchApprovedByApartment(Func<Apartment, bool> condition)
    {
        HashSet<string> buildingCodes = _apartmentRepository.GetAll()
            .Where(condition)
            .Select(apartment => apartment.BuildingCode)
            .ToHashSet();
        return SearchApproved(building => buildingCodes.Contains(building.Code));
    }

    private static List<BuildingDTO> ToDTOs(List<Building> buildings)
    {
        return buildings.Select(building => new BuildingDTO(building)).ToList();
    }

    private static List<ManagerBuildingDTO> ToManagerDTOs(List<Building> buildings)
    {
        return buildings.Select(building => new ManagerBuildingDTO(building)).ToList();
    }
}
