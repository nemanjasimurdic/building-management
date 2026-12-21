using BuildingManagement.Applications.Utilities;
using BuildingManagement.Domain.Models;
using BuildingManagement.Domain.RepositoryInterfaces;

namespace BuildingManagement.Applications.UseCases;

public class ApartmentService : IApartmentRepository
{
    private readonly IApartmentRepository _repository;
    private readonly IBuildingRepository _buildingRepository;

    public ApartmentService()
    {
        _repository = Injector.CreateInstance<IApartmentRepository>();
        _buildingRepository = Injector.CreateInstance<IBuildingRepository>();
    }

    public List<Apartment> GetAll()
    {
        return _repository.GetAll();
    }

    public void Add(Apartment apartment)
    {
        _repository.Add(apartment);
    }

    public void Create(string buildingCode, int number, string description, int roomCount, int maxResidentCount)
    {
        EnsureBuildingExists(buildingCode);
        EnsureNumberIsFree(buildingCode, number);
        Add(new Apartment(number, description, roomCount, maxResidentCount, buildingCode));
    }

    private void EnsureBuildingExists(string buildingCode)
    {
        bool exists = _buildingRepository.GetAll().Any(building => building.Code == buildingCode);
        if (!exists)
        {
            throw new InvalidOperationException("Building does not exist.");
        }
    }

    private void EnsureNumberIsFree(string buildingCode, int number)
    {
        bool taken = GetAll().Any(apartment => apartment.BuildingCode == buildingCode && apartment.Number == number);
        if (taken)
        {
            throw new InvalidOperationException("Apartment number already exists in this building.");
        }
    }
}
