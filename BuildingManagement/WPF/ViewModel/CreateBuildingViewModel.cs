using BuildingManagement.Applications.UseCases;
using BuildingManagement.Applications.Utilities;

namespace BuildingManagement.WPF.ViewModel;

public class CreateBuildingViewModel : NotifyPropertyChangedImplemented
{
    private readonly BuildingService _buildingService = new();
    private string _code = string.Empty;
    private string _street = string.Empty;
    private string _houseNumber = string.Empty;
    private string _neighborhood = string.Empty;
    private string _city = string.Empty;
    private string _country = string.Empty;
    private string _floorCount = string.Empty;
    private string _managerJmbg = string.Empty;
    private string _errorMessage = string.Empty;
    private string _successMessage = string.Empty;

    public CreateBuildingViewModel()
    {
        CreateCommand = new RelayCommand(_ => Create());
    }

    public RelayCommand CreateCommand { get; }

    public string Code
    {
        get => _code;
        set
        {
            _code = value;
            OnPropertyChanged(nameof(Code));
        }
    }

    public string Street
    {
        get => _street;
        set
        {
            _street = value;
            OnPropertyChanged(nameof(Street));
        }
    }

    public string HouseNumber
    {
        get => _houseNumber;
        set
        {
            _houseNumber = value;
            OnPropertyChanged(nameof(HouseNumber));
        }
    }

    public string Neighborhood
    {
        get => _neighborhood;
        set
        {
            _neighborhood = value;
            OnPropertyChanged(nameof(Neighborhood));
        }
    }

    public string City
    {
        get => _city;
        set
        {
            _city = value;
            OnPropertyChanged(nameof(City));
        }
    }

    public string Country
    {
        get => _country;
        set
        {
            _country = value;
            OnPropertyChanged(nameof(Country));
        }
    }

    public string FloorCount
    {
        get => _floorCount;
        set
        {
            _floorCount = value;
            OnPropertyChanged(nameof(FloorCount));
        }
    }

    public string ManagerJmbg
    {
        get => _managerJmbg;
        set
        {
            _managerJmbg = value;
            OnPropertyChanged(nameof(ManagerJmbg));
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
        string[] values = GetFieldValues();
        if (values.Any(string.IsNullOrWhiteSpace))
        {
            ErrorMessage = "All fields are required.";
            return;
        }
        if (values.Any(FieldValidator.HasForbiddenCharacter))
        {
            ErrorMessage = "Fields must not contain the '|' character.";
            return;
        }
        if (!int.TryParse(FloorCount, out int floorCount) || floorCount <= 0)
        {
            ErrorMessage = "Floor count must be a whole number greater than zero.";
            return;
        }
        CreateBuilding(floorCount);
    }

    private void CreateBuilding(int floorCount)
    {
        try
        {
            _buildingService.Create(Code.Trim(), Street.Trim(), HouseNumber.Trim(), Neighborhood.Trim(),
                City.Trim(), Country.Trim(), floorCount, ManagerJmbg.Trim());
        }
        catch (InvalidOperationException exception)
        {
            ErrorMessage = exception.Message;
            return;
        }
        ClearFields();
        SuccessMessage = "Building added.";
    }

    private string[] GetFieldValues()
    {
        return
        [
            Code,
            Street,
            HouseNumber,
            Neighborhood,
            City,
            Country,
            FloorCount,
            ManagerJmbg
        ];
    }

    private void ClearFields()
    {
        Code = string.Empty;
        Street = string.Empty;
        HouseNumber = string.Empty;
        Neighborhood = string.Empty;
        City = string.Empty;
        Country = string.Empty;
        FloorCount = string.Empty;
        ManagerJmbg = string.Empty;
    }

    private void ClearMessages()
    {
        ErrorMessage = string.Empty;
        SuccessMessage = string.Empty;
    }
}
