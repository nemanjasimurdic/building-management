using BuildingManagement.Applications.UseCases;
using BuildingManagement.Applications.Utilities;
using BuildingManagement.Domain.Models;
using BuildingManagement.WPF.DTOs;

namespace BuildingManagement.WPF.ViewModel;

public class CreateAccessRequestViewModel : NotifyPropertyChangedImplemented
{
    private readonly BuildingService _buildingService = new BuildingService();
    private readonly AccessRequestService _accessRequestService = new AccessRequestService();
    private readonly string _residentJmbg;
    private List<BuildingDTO> _buildings;
    private BuildingDTO? _selectedBuilding;
    private string _apartmentNumber = string.Empty;
    private string _warningMessage = string.Empty;
    private string _errorMessage = string.Empty;
    private string _successMessage = string.Empty;

    public CreateAccessRequestViewModel(User user)
    {
        _residentJmbg = user.Jmbg;
        _buildings = _buildingService.GetAllApproved(false)
            .Select(building => new BuildingDTO(building))
            .ToList();
        ConfirmCommand = new RelayCommand(_ => Confirm());
        CancelCommand = new RelayCommand(_ => Cancel());
    }

    public RelayCommand ConfirmCommand { get; }
    public RelayCommand CancelCommand { get; }

    public List<BuildingDTO> Buildings
    {
        get => _buildings;
        set
        {
            _buildings = value;
            OnPropertyChanged(nameof(Buildings));
        }
    }

    public BuildingDTO? SelectedBuilding
    {
        get => _selectedBuilding;
        set
        {
            _selectedBuilding = value;
            OnPropertyChanged(nameof(SelectedBuilding));
            RefreshMessages();
        }
    }

    public string ApartmentNumber
    {
        get => _apartmentNumber;
        set
        {
            _apartmentNumber = value;
            OnPropertyChanged(nameof(ApartmentNumber));
            RefreshMessages();
        }
    }

    public string WarningMessage
    {
        get => _warningMessage;
        set
        {
            _warningMessage = value;
            OnPropertyChanged(nameof(WarningMessage));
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

    private void RefreshMessages()
    {
        ErrorMessage = string.Empty;
        SuccessMessage = string.Empty;
        WarningMessage = IsSelectedApartmentOccupied()
            ? "A resident is already registered for this apartment."
            : string.Empty;
    }

    private bool IsSelectedApartmentOccupied()
    {
        return SelectedBuilding != null
            && int.TryParse(ApartmentNumber, out int number)
            && _accessRequestService.IsApartmentOccupied(SelectedBuilding.Code, number);
    }

    private void Confirm()
    {
        ClearMessages();
        if (SelectedBuilding == null)
        {
            ErrorMessage = "Select a building.";
            return;
        }
        if (!int.TryParse(ApartmentNumber, out int number))
        {
            ErrorMessage = "Apartment number must be a whole number.";
            return;
        }
        CreateRequest(SelectedBuilding.Code, number);
    }

    private void CreateRequest(string buildingCode, int number)
    {
        try
        {
            _accessRequestService.Create(_residentJmbg, buildingCode, number);
        }
        catch (InvalidOperationException exception)
        {
            ErrorMessage = exception.Message;
            return;
        }
        ApartmentNumber = string.Empty;
        SuccessMessage = "Request created.";
    }

    private void Cancel()
    {
        SelectedBuilding = null;
        ApartmentNumber = string.Empty;
        ClearMessages();
    }

    private void ClearMessages()
    {
        WarningMessage = string.Empty;
        ErrorMessage = string.Empty;
        SuccessMessage = string.Empty;
    }
}
