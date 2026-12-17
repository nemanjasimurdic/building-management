using BuildingManagement.Applications.Utilities;
using BuildingManagement.Domain.Models;
using BuildingManagement.Domain.Models.Enums;
using BuildingManagement.Domain.RepositoryInterfaces;

namespace BuildingManagement.Applications.UseCases;

public class AccessRequestService : IAccessRequestRepository
{
    private readonly IAccessRequestRepository _repository;
    private readonly IApartmentRepository _apartmentRepository;

    public AccessRequestService()
    {
        _repository = Injector.CreateInstance<IAccessRequestRepository>();
        _apartmentRepository = Injector.CreateInstance<IApartmentRepository>();
    }

    public List<AccessRequest> GetAll()
    {
        return _repository.GetAll();
    }

    public void Add(AccessRequest request)
    {
        _repository.Add(request);
    }

    public bool IsApartmentOccupied(string buildingCode, int apartmentNumber)
    {
        return GetApartmentRequests(buildingCode, apartmentNumber).Any(request => request.IsApproved());
    }

    public void Create(string residentJmbg, string buildingCode, int apartmentNumber)
    {
        EnsureApartmentExists(buildingCode, apartmentNumber);
        EnsureNoActiveRequest(residentJmbg, buildingCode, apartmentNumber);
        Add(new AccessRequest(Guid.NewGuid(), residentJmbg, buildingCode, apartmentNumber, DateTime.Now, RequestStatus.Pending, string.Empty));
    }

    private void EnsureApartmentExists(string buildingCode, int apartmentNumber)
    {
        bool exists = _apartmentRepository.GetAll()
            .Any(apartment => apartment.BuildingCode == buildingCode && apartment.Number == apartmentNumber);
        if (!exists)
        {
            throw new InvalidOperationException("Apartment does not exist in this building.");
        }
    }

    private void EnsureNoActiveRequest(string residentJmbg, string buildingCode, int apartmentNumber)
    {
        bool hasActiveRequest = GetApartmentRequests(buildingCode, apartmentNumber)
            .Any(request => request.ResidentJmbg == residentJmbg && (request.IsPending() || request.IsApproved()));
        if (hasActiveRequest)
        {
            throw new InvalidOperationException("You have already submitted a request for this apartment.");
        }
    }

    private IEnumerable<AccessRequest> GetApartmentRequests(string buildingCode, int apartmentNumber)
    {
        return GetAll().Where(request => request.BuildingCode == buildingCode && request.ApartmentNumber == apartmentNumber);
    }
}
