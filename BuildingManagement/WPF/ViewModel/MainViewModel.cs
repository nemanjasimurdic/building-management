using BuildingManagement.Applications.Utilities;
using BuildingManagement.Domain.Models;
using BuildingManagement.Domain.Models.Enums;

namespace BuildingManagement.WPF.ViewModel;

public class MainViewModel : NotifyPropertyChangedImplemented
{
    private readonly User _user;
    private object? _currentViewModel;

    public MainViewModel(User user)
    {
        _user = user;
        ShowAllBuildingsCommand = new RelayCommand(_ => CurrentViewModel = new AllBuildingsViewModel());
        ShowSearchBuildingsCommand = new RelayCommand(_ => CurrentViewModel = new SearchBuildingsViewModel());
        ShowCreateAccessRequestCommand = new RelayCommand(_ => CurrentViewModel = new CreateAccessRequestViewModel(_user));
        ShowResidentAccessRequestsCommand = new RelayCommand(_ => CurrentViewModel = new ResidentAccessRequestsViewModel(_user));
        ShowManagerAccessRequestsCommand = new RelayCommand(_ => CurrentViewModel = new ManagerAccessRequestsViewModel(_user));
        ShowManagerBuildingsCommand = new RelayCommand(_ => CurrentViewModel = new ManagerBuildingsViewModel(_user));
        ShowCreateApartmentCommand = new RelayCommand(_ => CurrentViewModel = new CreateApartmentViewModel(_user));
        ShowManagerRegistrationCommand = new RelayCommand(_ => CurrentViewModel = new ManagerRegistrationViewModel());
        ShowCreateBuildingCommand = new RelayCommand(_ => CurrentViewModel = new CreateBuildingViewModel());
    }

    public RelayCommand ShowAllBuildingsCommand { get; }
    public RelayCommand ShowSearchBuildingsCommand { get; }
    public RelayCommand ShowCreateAccessRequestCommand { get; }
    public RelayCommand ShowResidentAccessRequestsCommand { get; }
    public RelayCommand ShowManagerAccessRequestsCommand { get; }
    public RelayCommand ShowManagerBuildingsCommand { get; }
    public RelayCommand ShowCreateApartmentCommand { get; }
    public RelayCommand ShowManagerRegistrationCommand { get; }
    public RelayCommand ShowCreateBuildingCommand { get; }

    public string Title => $"{_user.FirstName} {_user.LastName} - {_user.Role}";
    public bool IsResident => _user.Role == UserRole.Resident;
    public bool IsManager => _user.Role == UserRole.Manager;
    public bool IsAdministrator => _user.Role == UserRole.Administrator;

    public object? CurrentViewModel
    {
        get => _currentViewModel;
        set
        {
            _currentViewModel = value;
            OnPropertyChanged(nameof(CurrentViewModel));
        }
    }
}
