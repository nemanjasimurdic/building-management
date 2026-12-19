using BuildingManagement.Applications.UseCases;
using BuildingManagement.Applications.Utilities;
using BuildingManagement.Domain.Models;
using BuildingManagement.WPF.DTOs;

namespace BuildingManagement.WPF.ViewModel;

public class ManagerAccessRequestsViewModel : NotifyPropertyChangedImplemented
{
    private readonly AccessRequestService _accessRequestService = new();
    private readonly string _managerJmbg;
    private List<ManagerAccessRequestDTO> _requests;
    private RequestStatusFilter _selectedStatusFilter = RequestStatusFilter.All;

    public ManagerAccessRequestsViewModel(User user)
    {
        _managerJmbg = user.Jmbg;
        _requests = LoadRequests();
    }

    public RequestStatusFilter[] StatusFilters { get; } =
    [
        RequestStatusFilter.All,
        RequestStatusFilter.Pending,
        RequestStatusFilter.Approved
    ];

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

    private List<ManagerAccessRequestDTO> LoadRequests()
    {
        return _accessRequestService.GetByManagerJmbgDTO(_managerJmbg, SelectedStatusFilter.ToRequestStatus());
    }
}
