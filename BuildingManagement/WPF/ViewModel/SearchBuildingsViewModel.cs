using BuildingManagement.Applications.UseCases;
using BuildingManagement.Applications.Utilities;
using BuildingManagement.Domain.Models;
using BuildingManagement.Domain.Models.Enums;
using BuildingManagement.WPF.DTOs;

namespace BuildingManagement.WPF.ViewModel;

public class SearchBuildingsViewModel : NotifyPropertyChangedImplemented
{
    private readonly BuildingService _buildingService = new();
    private SearchParameter _selectedParameter = SearchParameter.Address;
    private string _searchValue = string.Empty;
    private ApartmentSearchMode _selectedApartmentMode = ApartmentSearchMode.RoomCount;
    private string _roomCountValue = string.Empty;
    private string _residentCountValue = string.Empty;
    private LogicalOperator _selectedOperator = LogicalOperator.And;
    private List<BuildingDTO> _buildings = new();
    private string _message = string.Empty;

    public SearchBuildingsViewModel()
    {
        SearchCommand = new RelayCommand(_ => Search());
    }

    public RelayCommand SearchCommand { get; }

    public SearchParameter[] SearchParameters { get; } = Enum.GetValues<SearchParameter>();
    public ApartmentSearchMode[] ApartmentSearchModes { get; } = Enum.GetValues<ApartmentSearchMode>();
    public LogicalOperator[] LogicalOperators { get; } = Enum.GetValues<LogicalOperator>();

    public bool IsSearchValueVisible => !IsApartmentSearch;
    public bool IsApartmentSearch => SelectedParameter == SearchParameter.Apartments;
    public bool IsRoomCountVisible => SelectedApartmentMode != ApartmentSearchMode.ResidentCount;
    public bool IsResidentCountVisible => SelectedApartmentMode != ApartmentSearchMode.RoomCount;
    public bool IsOperatorVisible => SelectedApartmentMode == ApartmentSearchMode.RoomAndResidentCount;

    public SearchParameter SelectedParameter
    {
        get => _selectedParameter;
        set
        {
            _selectedParameter = value;
            OnPropertyChanged(nameof(SelectedParameter));
            OnPropertyChanged(nameof(IsSearchValueVisible));
            OnPropertyChanged(nameof(IsApartmentSearch));
        }
    }

    public string SearchValue
    {
        get => _searchValue;
        set
        {
            _searchValue = value;
            OnPropertyChanged(nameof(SearchValue));
        }
    }

    public ApartmentSearchMode SelectedApartmentMode
    {
        get => _selectedApartmentMode;
        set
        {
            _selectedApartmentMode = value;
            OnPropertyChanged(nameof(SelectedApartmentMode));
            OnPropertyChanged(nameof(IsRoomCountVisible));
            OnPropertyChanged(nameof(IsResidentCountVisible));
            OnPropertyChanged(nameof(IsOperatorVisible));
        }
    }

    public string RoomCountValue
    {
        get => _roomCountValue;
        set
        {
            _roomCountValue = value;
            OnPropertyChanged(nameof(RoomCountValue));
        }
    }

    public string ResidentCountValue
    {
        get => _residentCountValue;
        set
        {
            _residentCountValue = value;
            OnPropertyChanged(nameof(ResidentCountValue));
        }
    }

    public LogicalOperator SelectedOperator
    {
        get => _selectedOperator;
        set
        {
            _selectedOperator = value;
            OnPropertyChanged(nameof(SelectedOperator));
        }
    }

    public List<BuildingDTO> Buildings
    {
        get => _buildings;
        set
        {
            _buildings = value;
            OnPropertyChanged(nameof(Buildings));
        }
    }

    public string Message
    {
        get => _message;
        set
        {
            _message = value;
            OnPropertyChanged(nameof(Message));
        }
    }

    private void Search()
    {
        if (IsApartmentSearch)
        {
            SearchByApartments();
        }
        else
        {
            SearchBySearchValue();
        }
    }

    private void SearchBySearchValue()
    {
        if (string.IsNullOrWhiteSpace(SearchValue))
        {
            ShowError("Enter a search value.");
            return;
        }

        switch (SelectedParameter)
        {
            case SearchParameter.Address:
                SearchByAddress();
                break;
            case SearchParameter.Neighborhood:
                SearchByNeighborhood();
                break;
            case SearchParameter.FloorCount:
                SearchByFloorCount();
                break;
        }
    }

    private void SearchByAddress()
    {
        ShowResults(_buildingService.SearchByAddress(SearchValue));
    }

    private void SearchByNeighborhood()
    {
        ShowResults(_buildingService.SearchByNeighborhood(SearchValue));
    }

    private void SearchByFloorCount()
    {
        if (TryParseCount(SearchValue, "Floor count", out int floorCount))
        {
            ShowResults(_buildingService.SearchByFloorCount(floorCount));
        }
    }

    private void SearchByApartments()
    {
        switch (SelectedApartmentMode)
        {
            case ApartmentSearchMode.RoomCount:
                SearchByRoomCount();
                break;
            case ApartmentSearchMode.ResidentCount:
                SearchByResidentCount();
                break;
            case ApartmentSearchMode.RoomAndResidentCount:
                SearchByRoomAndResidentCount();
                break;
        }
    }

    private void SearchByRoomCount()
    {
        if (TryParseRoomCount(out int roomCount))
        {
            ShowResults(_buildingService.SearchByRoomCount(roomCount));
        }
    }

    private void SearchByResidentCount()
    {
        if (TryParseResidentCount(out int residentCount))
        {
            ShowResults(_buildingService.SearchByMaxResidentCount(residentCount));
        }
    }

    private void SearchByRoomAndResidentCount()
    {
        if (TryParseRoomCount(out int roomCount) && TryParseResidentCount(out int residentCount))
        {
            ShowResults(_buildingService.SearchByRoomAndResidentCount(roomCount, residentCount, SelectedOperator));
        }
    }

    private bool TryParseRoomCount(out int roomCount)
    {
        return TryParseCount(RoomCountValue, "Room count", out roomCount);
    }

    private bool TryParseResidentCount(out int residentCount)
    {
        return TryParseCount(ResidentCountValue, "Resident count", out residentCount);
    }

    private bool TryParseCount(string value, string countName, out int count)
    {
        bool isWholeNumber = int.TryParse(value, out count);
        if (!isWholeNumber)
        {
            ShowError($"{countName} must be a whole number.");
        }
        return isWholeNumber;
    }

    private void ShowResults(List<Building> buildings)
    {
        Buildings = buildings.Select(building => new BuildingDTO(building)).ToList();
        Message = buildings.Count == 0 ? "No buildings found." : string.Empty;
    }

    private void ShowError(string message)
    {
        Buildings = new List<BuildingDTO>();
        Message = message;
    }
}
