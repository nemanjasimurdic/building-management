using BuildingManagement.Applications.UseCases;
using BuildingManagement.Applications.Utilities;
using BuildingManagement.Domain.Models;
using BuildingManagement.Domain.Models.Enums;
using BuildingManagement.WPF.DTOs;

namespace BuildingManagement.WPF.ViewModel;

public class ManagerBuildingsViewModel : NotifyPropertyChangedImplemented
{
    private readonly BuildingService _buildingService = new();
    private readonly string _managerJmbg;
    private List<ManagerBuildingDTO> _buildings;
    private ManagerBuildingDTO? _selectedBuilding;
    private string _errorMessage = string.Empty;
    private string _successMessage = string.Empty;

    public ManagerBuildingsViewModel(User user)
    {
        _managerJmbg = user.Jmbg;
        _buildings = LoadBuildings();
        ApproveCommand = new RelayCommand(_ => Approve(), _ => CanDecide());
        RejectCommand = new RelayCommand(_ => Reject(), _ => CanDecide());
    }

    public RelayCommand ApproveCommand { get; }
    public RelayCommand RejectCommand { get; }

    public List<ManagerBuildingDTO> Buildings
    {
        get => _buildings;
        set
        {
            _buildings = value;
            OnPropertyChanged(nameof(Buildings));
        }
    }

    public ManagerBuildingDTO? SelectedBuilding
    {
        get => _selectedBuilding;
        set
        {
            _selectedBuilding = value;
            OnPropertyChanged(nameof(SelectedBuilding));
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

    private bool CanDecide()
    {
        return SelectedBuilding != null && SelectedBuilding.Status == BuildingStatus.Pending;
    }

    private void Approve()
    {
        ClearMessages();
        if (SelectedBuilding == null)
        {
            return;
        }
        string code = SelectedBuilding.Code;
        Decide(() => _buildingService.Approve(code), "Building approved.");
    }

    private void Reject()
    {
        ClearMessages();
        if (SelectedBuilding == null)
        {
            return;
        }
        string code = SelectedBuilding.Code;
        Decide(() => _buildingService.Reject(code), "Building rejected.");
    }

    private void Decide(Action decision, string successMessage)
    {
        try
        {
            decision();
        }
        catch (InvalidOperationException exception)
        {
            ErrorMessage = exception.Message;
            return;
        }
        Buildings = LoadBuildings();
        SuccessMessage = successMessage;
    }

    private void ClearMessages()
    {
        ErrorMessage = string.Empty;
        SuccessMessage = string.Empty;
    }

    private List<ManagerBuildingDTO> LoadBuildings()
    {
        return _buildingService.GetByManagerJmbg(_managerJmbg)
            .Select(building => new ManagerBuildingDTO(building))
            .ToList();
    }
}
