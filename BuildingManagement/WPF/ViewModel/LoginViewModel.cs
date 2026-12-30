using System.Windows.Controls;
using BuildingManagement.Applications.UseCases;
using BuildingManagement.Applications.Utilities;
using BuildingManagement.Domain.Models;

namespace BuildingManagement.WPF.ViewModel;

public class LoginViewModel : NotifyPropertyChangedImplemented
{
    private readonly UserService _userService = new();
    private string _email = string.Empty;
    private string _errorMessage = string.Empty;
    private string _successMessage = string.Empty;

    public event Action<User>? LoginSucceeded;

    public LoginViewModel()
    {
        LoginCommand = new RelayCommand(parameter => Login((PasswordBox)parameter!));
    }

    public RelayCommand LoginCommand { get; }

    public string Email
    {
        get => _email;
        set
        {
            _email = value;
            OnPropertyChanged(nameof(Email));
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

    public void ShowRegistrationSuccess()
    {
        SuccessMessage = "Registration successful.";
        ErrorMessage = string.Empty;
    }

    private void Login(PasswordBox passwordBox)
    {
        ErrorMessage = string.Empty;
        SuccessMessage = string.Empty;
        User user;
        try
        {
            user = _userService.Login(Email, passwordBox.Password);
        }
        catch (InvalidOperationException exception)
        {
            ErrorMessage = exception.Message;
            return;
        }
        LoginSucceeded?.Invoke(user);
    }
}
