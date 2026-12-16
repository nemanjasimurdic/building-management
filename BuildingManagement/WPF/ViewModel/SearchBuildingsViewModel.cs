using BuildingManagement.Applications.UseCases;
using BuildingManagement.Applications.Utilities;
using BuildingManagement.WPF.DTOs;

namespace BuildingManagement.WPF.ViewModel;

public class SearchBuildingsViewModel : NotifyPropertyChangedImplemented
{
    private readonly BuildingService _buildingService = new();
    private SearchParameter _selectedParameter = SearchParameter.Address;
    private string _searchValue = string.Empty;
    private List<BuildingDTO> _buildings = new();
    private string _message = string.Empty;

    public SearchBuildingsViewModel()
    {
        SearchCommand = new RelayCommand(_ => Search());
    }

    public RelayCommand SearchCommand { get; }

    public SearchParameter[] SearchParameters { get; } = Enum.GetValues<SearchParameter>();

    public SearchParameter SelectedParameter
    {
        get => _selectedParameter;
        set
        {
            _selectedParameter = value;
            OnPropertyChanged(nameof(SelectedParameter));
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
        ShowResults(_buildingService.SearchByAddressDTO(SearchValue));
    }

    private void SearchByNeighborhood()
    {
        ShowResults(_buildingService.SearchByNeighborhoodDTO(SearchValue));
    }

    private void SearchByFloorCount()
    {
        if (!int.TryParse(SearchValue, out int floorCount))
        {
            ShowError("Floor count must be a whole number.");
            return;
        }
        ShowResults(_buildingService.SearchByFloorCountDTO(floorCount));
    }

    private void ShowResults(List<BuildingDTO> buildings)
    {
        Buildings = buildings;
        Message = buildings.Count == 0 ? "No buildings found." : string.Empty;
    }

    private void ShowError(string message)
    {
        Buildings = new List<BuildingDTO>();
        Message = message;
    }
}
