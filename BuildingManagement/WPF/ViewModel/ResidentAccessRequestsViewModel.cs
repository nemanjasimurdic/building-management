using BuildingManagement.Applications.UseCases;
using BuildingManagement.Applications.Utilities;
using BuildingManagement.Domain.Models;
using BuildingManagement.Domain.Models.Enums;
using BuildingManagement.WPF.DTOs;

namespace BuildingManagement.WPF.ViewModel;

public class ResidentAccessRequestsViewModel : NotifyPropertyChangedImplemented
{
    private readonly AccessRequestService _accessRequestService = new();
    private readonly string _residentJmbg;
    private List<AccessRequestDTO> _requests;
    private RequestStatusFilter _selectedStatusFilter = RequestStatusFilter.All;

    public ResidentAccessRequestsViewModel(User user)
    {
        _residentJmbg = user.Jmbg;
        _requests = LoadRequests();
    }

    public RequestStatusFilter[] StatusFilters { get; } = Enum.GetValues<RequestStatusFilter>();

    public List<AccessRequestDTO> Requests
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

    private List<AccessRequestDTO> LoadRequests()
    {
        return _accessRequestService.GetByResidentJmbgDTO(_residentJmbg, ToRequestStatus(SelectedStatusFilter));
    }

    private static RequestStatus? ToRequestStatus(RequestStatusFilter filter)
    {
        return filter switch
        {
            RequestStatusFilter.Pending => RequestStatus.Pending,
            RequestStatusFilter.Approved => RequestStatus.Approved,
            RequestStatusFilter.Rejected => RequestStatus.Rejected,
            _ => null
        };
    }
}
