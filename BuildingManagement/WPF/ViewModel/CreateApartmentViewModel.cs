using BuildingManagement.Applications.UseCases;
using BuildingManagement.Applications.Utilities;
using BuildingManagement.Domain.Models;

namespace BuildingManagement.WPF.ViewModel;

public class CreateApartmentViewModel : NotifyPropertyChangedImplemented
{
    private readonly BuildingService _buildingService = new();
    private readonly ApartmentService _apartmentService = new();
    private List<string> _buildingCodes;
    private string? _selectedBuildingCode;
    private string _number = string.Empty;
    private string _description = string.Empty;
    private string _roomCount = string.Empty;
    private string _maxResidentCount = string.Empty;
    private string _errorMessage = string.Empty;
    private string _successMessage = string.Empty;

    public CreateApartmentViewModel(User user)
    {
        _buildingCodes = _buildingService.GetApprovedByManagerJmbg(user.Jmbg)
            .Select(building => building.Code)
            .ToList();
        CreateCommand = new RelayCommand(_ => Create());
    }

    public RelayCommand CreateCommand { get; }

    public List<string> BuildingCodes
    {
        get => _buildingCodes;
        set
        {
            _buildingCodes = value;
            OnPropertyChanged(nameof(BuildingCodes));
        }
    }

    public string? SelectedBuildingCode
    {
        get => _selectedBuildingCode;
        set
        {
            _selectedBuildingCode = value;
            OnPropertyChanged(nameof(SelectedBuildingCode));
        }
    }

    public string Number
    {
        get => _number;
        set
        {
            _number = value;
            OnPropertyChanged(nameof(Number));
        }
    }

    public string Description
    {
        get => _description;
        set
        {
            _description = value;
            OnPropertyChanged(nameof(Description));
        }
    }

    public string RoomCount
    {
        get => _roomCount;
        set
        {
            _roomCount = value;
            OnPropertyChanged(nameof(RoomCount));
        }
    }

    public string MaxResidentCount
    {
        get => _maxResidentCount;
        set
        {
            _maxResidentCount = value;
            OnPropertyChanged(nameof(MaxResidentCount));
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

    private void Create()
    {
        ClearMessages();
        if (string.IsNullOrEmpty(SelectedBuildingCode))
        {
            ErrorMessage = "Select a building.";
            return;
        }
        if (HasEmptyField())
        {
            ErrorMessage = "All fields are required.";
            return;
        }
        if (FieldValidator.HasForbiddenCharacter(Description))
        {
            ErrorMessage = "Description must not contain the '|' character.";
            return;
        }
        if (!TryParsePositive(Number, out int number)
            || !TryParsePositive(RoomCount, out int roomCount)
            || !TryParsePositive(MaxResidentCount, out int maxResidentCount))
        {
            ErrorMessage = "Apartment number, room count and max resident count must be whole numbers greater than zero.";
            return;
        }
        CreateApartment(SelectedBuildingCode, number, Description.Trim(), roomCount, maxResidentCount);
    }

    private void CreateApartment(string buildingCode, int number, string description, int roomCount, int maxResidentCount)
    {
        try
        {
            _apartmentService.Create(buildingCode, number, description, roomCount, maxResidentCount);
        }
        catch (InvalidOperationException exception)
        {
            ErrorMessage = exception.Message;
            return;
        }
        ClearFields();
        SuccessMessage = "Apartment added.";
    }

    private bool HasEmptyField()
    {
        return string.IsNullOrWhiteSpace(Number)
            || string.IsNullOrWhiteSpace(Description)
            || string.IsNullOrWhiteSpace(RoomCount)
            || string.IsNullOrWhiteSpace(MaxResidentCount);
    }

    private static bool TryParsePositive(string value, out int result)
    {
        return int.TryParse(value, out result) && result > 0;
    }

    private void ClearFields()
    {
        Number = string.Empty;
        Description = string.Empty;
        RoomCount = string.Empty;
        MaxResidentCount = string.Empty;
    }

    private void ClearMessages()
    {
        ErrorMessage = string.Empty;
        SuccessMessage = string.Empty;
    }
}
