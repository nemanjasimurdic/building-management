using System.Windows.Controls;
using BuildingManagement.Applications.UseCases;
using BuildingManagement.Applications.Utilities;
using BuildingManagement.WPF.DTOs;

namespace BuildingManagement.WPF.ViewModel;

public class ResidentRegistrationViewModel : NotifyPropertyChangedImplemented
{
    private readonly UserService _userService = new();
    private string _errorMessage = string.Empty;

    public event Action? RegistrationSucceeded;

    public ResidentRegistrationViewModel()
    {
        RegisterCommand = new RelayCommand(parameter => Register((PasswordBox)parameter!));
    }

    public RelayCommand RegisterCommand { get; }

    public UserDTO NewUser { get; } = new();

    public string ErrorMessage
    {
        get => _errorMessage;
        set
        {
            _errorMessage = value;
            OnPropertyChanged(nameof(ErrorMessage));
        }
    }

    private void Register(PasswordBox passwordBox)
    {
        ErrorMessage = string.Empty;
        NewUser.Password = passwordBox.Password;
        string? inputError = NewUser.GetInputError();
        if (inputError != null)
        {
            ErrorMessage = inputError;
            return;
        }

        try
        {
            _userService.RegisterResident(NewUser.ToUser());
        }
        catch (InvalidOperationException exception)
        {
            ErrorMessage = exception.Message;
            return;
        }
        RegistrationSucceeded?.Invoke();
    }
}
