using BuildingManagement.Applications.Utilities;
using BuildingManagement.Domain.Models;
using BuildingManagement.Domain.Models.Enums;

namespace BuildingManagement.WPF.ViewModel;

public class MainViewModel : NotifyPropertyChangedImplemented
{
    private readonly User _user;

    public MainViewModel(User user)
    {
        _user = user;
    }

    public string Title => $"{_user.FirstName} {_user.LastName} - {_user.Role}";
    public bool IsResident => _user.Role == UserRole.Resident;
    public bool IsManager => _user.Role == UserRole.Manager;
    public bool IsAdministrator => _user.Role == UserRole.Administrator;
}
