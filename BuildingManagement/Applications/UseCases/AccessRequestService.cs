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
    private readonly IBuildingRepository _buildingRepository;
    private readonly IUserRepository _userRepository;

    public AccessRequestService()
    {
        _repository = Injector.CreateInstance<IAccessRequestRepository>();
        _apartmentRepository = Injector.CreateInstance<IApartmentRepository>();
        _buildingRepository = Injector.CreateInstance<IBuildingRepository>();
        _userRepository = Injector.CreateInstance<IUserRepository>();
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

    public void Update(AccessRequest request)
    {
        _repository.Update(request);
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

    public void Approve(Guid id)
    {
        AccessRequest request = FindById(id)
            ?? throw new InvalidOperationException("Access request does not exist.");
        request.Approve();
        Update(request);
    }

    public void Reject(Guid id, string rejectionReason)
    {
        AccessRequest request = FindById(id)
            ?? throw new InvalidOperationException("Access request does not exist.");
        request.Reject(rejectionReason);
        Update(request);
    }

    public List<AccessRequest> GetByResidentJmbg(string residentJmbg, RequestStatus? status)
    {
        return GetAll()
            .Where(request => request.ResidentJmbg == residentJmbg && MatchesStatus(request, status))
            .ToList();
    }

    public List<ResidentAccessRequestDTO> GetByResidentJmbgDTO(string residentJmbg, RequestStatus? status)
    {
        return ToDTOs(GetByResidentJmbg(residentJmbg, status));
    }

    public List<AccessRequest> GetByManagerJmbg(string managerJmbg, RequestStatus? status)
    {
        HashSet<string> buildingCodes = GetApprovedBuildingCodes(managerJmbg);
        return GetAll()
            .Where(request => buildingCodes.Contains(request.BuildingCode) && MatchesManagerStatus(request, status))
            .ToList();
    }

    public List<ManagerAccessRequestDTO> GetByManagerJmbgDTO(string managerJmbg, RequestStatus? status)
    {
        return GetByManagerJmbg(managerJmbg, status).Select(ToManagerDTO).ToList();
    }

    public List<AccessRequest> GetByBuildingCode(string buildingCode, RequestStatus? status)
    {
        return GetAll()
            .Where(request => request.BuildingCode == buildingCode && MatchesManagerStatus(request, status))
            .ToList();
    }

    public List<ManagerAccessRequestDTO> GetByBuildingCodeDTO(string buildingCode, RequestStatus? status)
    {
        return GetByBuildingCode(buildingCode, status).Select(ToManagerDTO).ToList();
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

    private HashSet<string> GetApprovedBuildingCodes(string managerJmbg)
    {
        return _buildingRepository.GetAll()
            .Where(building => building.ManagerJmbg == managerJmbg && building.IsApproved())
            .Select(building => building.Code)
            .ToHashSet();
    }

    private static bool MatchesManagerStatus(AccessRequest request, RequestStatus? status)
    {
        return status == null
            ? request.IsPending() || request.IsApproved()
            : request.Status == status;
    }

    private ManagerAccessRequestDTO ToManagerDTO(AccessRequest request)
    {
        User resident = _userRepository.GetByJmbg(request.ResidentJmbg)
            ?? throw new InvalidOperationException("Resident does not exist.");
        return new ManagerAccessRequestDTO(request, resident);
    }

    private static List<ResidentAccessRequestDTO> ToDTOs(List<AccessRequest> requests)
    {
        return requests.Select(request => new ResidentAccessRequestDTO(request)).ToList();
    }
}
