using System.Windows;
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
    private List<ResidentAccessRequestDTO> _requests;
    private RequestStatusFilter _selectedStatusFilter = RequestStatusFilter.All;
    private ResidentAccessRequestDTO? _selectedRequest;
    private string _errorMessage = string.Empty;

    public ResidentAccessRequestsViewModel(User user)
    {
        _residentJmbg = user.Jmbg;
        _requests = LoadRequests();
        WithdrawCommand = new RelayCommand(_ => Withdraw(), _ => CanWithdraw());
    }

    public RelayCommand WithdrawCommand { get; }

    public RequestStatusFilter[] StatusFilters { get; } = Enum.GetValues<RequestStatusFilter>();

    public List<ResidentAccessRequestDTO> Requests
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

    public ResidentAccessRequestDTO? SelectedRequest
    {
        get => _selectedRequest;
        set
        {
            _selectedRequest = value;
            OnPropertyChanged(nameof(SelectedRequest));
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

    private bool CanWithdraw()
    {
        return SelectedRequest != null && SelectedRequest.Status == RequestStatus.Pending;
    }

    private void Withdraw()
    {
        ErrorMessage = string.Empty;
        if (SelectedRequest == null || !ConfirmWithdrawal())
        {
            return;
        }
        WithdrawRequest(SelectedRequest.Id);
    }

    private static bool ConfirmWithdrawal()
    {
        MessageBoxResult result = MessageBox.Show(
            "Are you sure you want to withdraw this request?",
            "Withdraw request",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);
        return result == MessageBoxResult.Yes;
    }

    private void WithdrawRequest(Guid id)
    {
        try
        {
            _accessRequestService.Withdraw(id);
            Requests = LoadRequests();
        }
        catch (InvalidOperationException exception)
        {
            ErrorMessage = exception.Message;
        }
    }

    private List<ResidentAccessRequestDTO> LoadRequests()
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
