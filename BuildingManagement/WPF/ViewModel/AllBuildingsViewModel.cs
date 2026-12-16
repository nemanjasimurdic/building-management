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
        _buildings = _buildingService.GetAllApprovedDTO(SortByFloorCount);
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
            Buildings = _buildingService.GetAllApprovedDTO(SortByFloorCount);
        }
    }
}
