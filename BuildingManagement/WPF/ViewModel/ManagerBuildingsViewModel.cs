using BuildingManagement.Applications.UseCases;
using BuildingManagement.Applications.Utilities;
using BuildingManagement.Domain.Models;
using BuildingManagement.WPF.DTOs;

namespace BuildingManagement.WPF.ViewModel;

public class ManagerBuildingsViewModel : NotifyPropertyChangedImplemented
{
    private readonly BuildingService _buildingService = new();
    private List<ManagerBuildingDTO> _buildings;

    public ManagerBuildingsViewModel(User user)
    {
        _buildings = _buildingService.GetByManagerJmbgDTO(user.Jmbg);
    }

    public List<ManagerBuildingDTO> Buildings
    {
        get => _buildings;
        set
        {
            _buildings = value;
            OnPropertyChanged(nameof(Buildings));
        }
    }
}
