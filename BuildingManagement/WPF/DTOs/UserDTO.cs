using BuildingManagement.Applications.Utilities;
using BuildingManagement.Domain.Models;

namespace BuildingManagement.WPF.DTOs;

public class UserDTO : NotifyPropertyChangedImplemented
{
    private string _jmbg = string.Empty;
    private string _email = string.Empty;
    private string _password = string.Empty;
    private string _firstName = string.Empty;
    private string _lastName = string.Empty;
    private string _phoneNumber = string.Empty;

    public string Jmbg
    {
        get => _jmbg;
        set
        {
            _jmbg = value;
            OnPropertyChanged(nameof(Jmbg));
        }
    }

    public string Email
    {
        get => _email;
        set
        {
            _email = value;
            OnPropertyChanged(nameof(Email));
        }
    }

    public string Password
    {
        get => _password;
        set
        {
            _password = value;
            OnPropertyChanged(nameof(Password));
        }
    }

    public string FirstName
    {
        get => _firstName;
        set
        {
            _firstName = value;
            OnPropertyChanged(nameof(FirstName));
        }
    }

    public string LastName
    {
        get => _lastName;
        set
        {
            _lastName = value;
            OnPropertyChanged(nameof(LastName));
        }
    }

    public string PhoneNumber
    {
        get => _phoneNumber;
        set
        {
            _phoneNumber = value;
            OnPropertyChanged(nameof(PhoneNumber));
        }
    }

    public bool HasEmptyField()
    {
        return GetFieldValues().Any(string.IsNullOrWhiteSpace);
    }

    public bool HasForbiddenCharacter()
    {
        return GetFieldValues().Any(FieldValidator.HasForbiddenCharacter);
    }

    public bool HasInvalidJmbg()
    {
        return Jmbg.Length != 13 || !Jmbg.All(char.IsAsciiDigit);
    }

    public bool HasInvalidPhoneNumber()
    {
        return PhoneNumber.Length == 0 || !PhoneNumber.All(char.IsAsciiDigit);
    }

    private string[] GetFieldValues()
    {
        return
        [
            Jmbg,
            Email,
            Password,
            FirstName,
            LastName,
            PhoneNumber
        ];
    }

    public User ToUser()
    {
        return new User
        {
            Jmbg = Jmbg,
            Email = Email,
            Password = Password,
            FirstName = FirstName,
            LastName = LastName,
            PhoneNumber = PhoneNumber
        };
    }
}
