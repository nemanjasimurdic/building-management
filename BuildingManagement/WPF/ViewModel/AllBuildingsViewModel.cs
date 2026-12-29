using BuildingManagement.Applications.UseCases;
using BuildingManagement.Applications.Utilities;
using BuildingManagement.WPF.DTOs;

namespace BuildingManagement.WPF.ViewModel;

public class AllBuildingsViewModel : NotifyPropertyChangedImplemented
{
    private readonly BuildingService _buildingService = new();
    private List<BuildingDTO> _buildings;
    private bool _sortByFloorCount;

    public AllBuildingsViewModel()
    {
        _buildings = LoadBuildings();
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

    public bool SortByFloorCount
    {
        get => _sortByFloorCount;
        set
        {
            _sortByFloorCount = value;
            OnPropertyChanged(nameof(SortByFloorCount));
            Buildings = LoadBuildings();
        }
    }

    private List<BuildingDTO> LoadBuildings()
    {
        return _buildingService.GetAllApproved(SortByFloorCount)
            .Select(building => new BuildingDTO(building))
            .ToList();
    }
}
