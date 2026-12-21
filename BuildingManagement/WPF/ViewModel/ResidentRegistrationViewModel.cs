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
        if (HasEmptyField())
        {
            ErrorMessage = "All fields are required.";
            return;
        }
        if (HasForbiddenCharacter())
        {
            ErrorMessage = "Fields must not contain the '|' character.";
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

    private bool HasEmptyField()
    {
        return GetFieldValues().Any(string.IsNullOrWhiteSpace);
    }

    private bool HasForbiddenCharacter()
    {
        return GetFieldValues().Any(FieldValidator.HasForbiddenCharacter);
    }

    private string[] GetFieldValues()
    {
        return
        [
            NewUser.Jmbg,
            NewUser.Email,
            NewUser.Password,
            NewUser.FirstName,
            NewUser.LastName,
            NewUser.PhoneNumber
        ];
    }
}
