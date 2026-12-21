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

    public ManagerAccessRequestsViewModel(User user)
    {
        _managerJmbg = user.Jmbg;
        BuildingFilters = [AllBuildingsFilter, .. _buildingService.GetApprovedByManagerJmbg(_managerJmbg).Select(building => building.Code)];
        _requests = LoadRequests();
    }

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

    private List<ManagerAccessRequestDTO> LoadRequests()
    {
        RequestStatus? status = SelectedStatusFilter.ToRequestStatus();
        return SelectedBuildingFilter == AllBuildingsFilter
            ? _accessRequestService.GetByManagerJmbgDTO(_managerJmbg, status)
            : _accessRequestService.GetByBuildingCodeDTO(SelectedBuildingFilter, status);
    }
}
