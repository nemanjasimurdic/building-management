using BuildingManagement.Applications.UseCases;
using BuildingManagement.Applications.Utilities;
using BuildingManagement.Domain.Models;
using BuildingManagement.Domain.Models.Enums;
using BuildingManagement.WPF.DTOs;

namespace BuildingManagement.WPF.ViewModel;

public class ManagerAccessRequestsViewModel : NotifyPropertyChangedImplemented
{
    private const string AllBuildingsFilter = "All buildings";

    private readonly AccessRequestService _accessRequestService = new();
    private readonly BuildingService _buildingService = new();
    private readonly string _managerJmbg;
    private List<ManagerAccessRequestDTO> _requests;
    private RequestStatusFilter _selectedStatusFilter = RequestStatusFilter.All;
    private string _selectedBuildingFilter = AllBuildingsFilter;
    private ManagerAccessRequestDTO? _selectedRequest;
    private string _rejectionReason = string.Empty;
    private string _errorMessage = string.Empty;
    private string _successMessage = string.Empty;

    public ManagerAccessRequestsViewModel(User user)
    {
        _managerJmbg = user.Jmbg;
        BuildingFilters = [AllBuildingsFilter, .. _buildingService.GetApprovedByManagerJmbg(_managerJmbg).Select(building => building.Code)];
        _requests = LoadRequests();
        ApproveCommand = new RelayCommand(_ => Approve(), _ => CanDecide());
        RejectCommand = new RelayCommand(_ => Reject(), _ => CanDecide());
    }

    public RelayCommand ApproveCommand { get; }
    public RelayCommand RejectCommand { get; }

    public RequestStatusFilter[] StatusFilters { get; } =
    [
        RequestStatusFilter.All,
        RequestStatusFilter.Pending,
        RequestStatusFilter.Approved
    ];

    public List<string> BuildingFilters { get; }

    public List<ManagerAccessRequestDTO> Requests
    {
        get => _requests;
        set
        {
            _requests = value;
            OnPropertyChanged(nameof(Requests));
        }
    }

    public RequestStatusFilter SelectedStatusFilter
    {
        get => _selectedStatusFilter;
        set
        {
            _selectedStatusFilter = value;
            OnPropertyChanged(nameof(SelectedStatusFilter));
            Requests = LoadRequests();
        }
    }

    public string SelectedBuildingFilter
    {
        get => _selectedBuildingFilter;
        set
        {
            _selectedBuildingFilter = value;
            OnPropertyChanged(nameof(SelectedBuildingFilter));
            Requests = LoadRequests();
        }
    }

    public ManagerAccessRequestDTO? SelectedRequest
    {
        get => _selectedRequest;
        set
        {
            _selectedRequest = value;
            OnPropertyChanged(nameof(SelectedRequest));
        }
    }

    public string RejectionReason
    {
        get => _rejectionReason;
        set
        {
            _rejectionReason = value;
            OnPropertyChanged(nameof(RejectionReason));
        }
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set
        {
            _errorMessage = value;
            OnPropertyChanged(nameof(ErrorMessage));
        }
    }

    public string SuccessMessage
    {
        get => _successMessage;
        set
        {
            _successMessage = value;
            OnPropertyChanged(nameof(SuccessMessage));
        }
    }

    private bool CanDecide()
    {
        return SelectedRequest != null && SelectedRequest.Status == RequestStatus.Pending;
    }

    private void Approve()
    {
        ClearMessages();
        if (SelectedRequest == null)
        {
            return;
        }
        Guid id = SelectedRequest.Id;
        Decide(() => _accessRequestService.Approve(id), "Request approved.");
    }

    private void Reject()
    {
        ClearMessages();
        if (SelectedRequest == null)
        {
            return;
        }
        if (FieldValidator.HasForbiddenCharacter(RejectionReason))
        {
            ErrorMessage = "Rejection reason must not contain the '|' character.";
            return;
        }
        Guid id = SelectedRequest.Id;
        string reason = RejectionReason;
        Decide(() => _accessRequestService.Reject(id, reason), "Request rejected.");
    }

    private void Decide(Action decision, string successMessage)
    {
        try
        {
            decision();
        }
        catch (InvalidOperationException exception)
        {
            ErrorMessage = exception.Message;
            return;
        }
        RejectionReason = string.Empty;
        Requests = LoadRequests();
        SuccessMessage = successMessage;
    }

    private void ClearMessages()
    {
        ErrorMessage = string.Empty;
        SuccessMessage = string.Empty;
    }

    private List<ManagerAccessRequestDTO> LoadRequests()
    {
        RequestStatus? status = SelectedStatusFilter.ToRequestStatus();
        return SelectedBuildingFilter == AllBuildingsFilter
            ? _accessRequestService.GetByManagerJmbgDTO(_managerJmbg, status)
            : _accessRequestService.GetByBuildingCodeDTO(SelectedBuildingFilter, status);
    }
}
