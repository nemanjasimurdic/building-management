using System.Windows.Controls;
using BuildingManagement.Applications.UseCases;
using BuildingManagement.Applications.Utilities;
using BuildingManagement.WPF.DTOs;

namespace BuildingManagement.WPF.ViewModel;

public class ManagerRegistrationViewModel : NotifyPropertyChangedImplemented
{
    private readonly UserService _userService = new();
    private string _errorMessage = string.Empty;
    private string _successMessage = string.Empty;

    public ManagerRegistrationViewModel()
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

    public string SuccessMessage
    {
        get => _successMessage;
        set
        {
            _successMessage = value;
            OnPropertyChanged(nameof(SuccessMessage));
        }
    }

    private void Register(PasswordBox passwordBox)
    {
        ErrorMessage = string.Empty;
        SuccessMessage = string.Empty;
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
            _userService.RegisterManager(NewUser.ToUser());
        }
        catch (InvalidOperationException exception)
        {
            ErrorMessage = exception.Message;
            return;
        }
        ClearFields(passwordBox);
        SuccessMessage = "Manager registered.";
    }

    private void ClearFields(PasswordBox passwordBox)
    {
        NewUser.Jmbg = string.Empty;
        NewUser.Email = string.Empty;
        NewUser.Password = string.Empty;
        NewUser.FirstName = string.Empty;
        NewUser.LastName = string.Empty;
        NewUser.PhoneNumber = string.Empty;
        passwordBox.Clear();
    }
}
