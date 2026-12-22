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
        if (NewUser.HasEmptyField())
        {
            ErrorMessage = "All fields are required.";
            return;
        }
        if (NewUser.HasForbiddenCharacter())
        {
            ErrorMessage = "Fields must not contain the '|' character.";
            return;
        }
        if (NewUser.HasInvalidJmbg())
        {
            ErrorMessage = "JMBG must have exactly 13 digits.";
            return;
        }
        if (NewUser.HasInvalidPhoneNumber())
        {
            ErrorMessage = "Phone number must contain only digits.";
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
