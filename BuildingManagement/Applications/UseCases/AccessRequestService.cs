using BuildingManagement.Applications.Utilities;
using BuildingManagement.Domain.Models;
using BuildingManagement.Domain.Models.Enums;
using BuildingManagement.Domain.RepositoryInterfaces;
using BuildingManagement.WPF.DTOs;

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

    public void Delete(Guid id)
    {
        _repository.Delete(id);
    }

    public void Withdraw(Guid id)
    {
        AccessRequest request = FindById(id)
            ?? throw new InvalidOperationException("Access request does not exist.");
        if (!request.IsPending())
        {
            throw new InvalidOperationException("Only a pending request can be withdrawn.");
        }
        Delete(id);
    }

    public List<AccessRequest> GetByResidentJmbg(string residentJmbg, RequestStatus? status)
    {
        return GetAll()
            .Where(request => request.ResidentJmbg == residentJmbg && MatchesStatus(request, status))
            .ToList();
    }

    public List<AccessRequestDTO> GetByResidentJmbgDTO(string residentJmbg, RequestStatus? status)
    {
        return ToDTOs(GetByResidentJmbg(residentJmbg, status));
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

    private AccessRequest? FindById(Guid id)
    {
        return GetAll().FirstOrDefault(request => request.Id == id);
    }

    private static bool MatchesStatus(AccessRequest request, RequestStatus? status)
    {
        return status == null || request.Status == status;
    }

    private static List<AccessRequestDTO> ToDTOs(List<AccessRequest> requests)
    {
        return requests.Select(request => new AccessRequestDTO(request)).ToList();
    }
}
