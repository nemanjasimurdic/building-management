using BuildingManagement.Applications.UtilityInterfaces;
using BuildingManagement.Domain.Models.Enums;

namespace BuildingManagement.Domain.Models;

public class User : ISerializable
{
    public string Jmbg { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string PhoneNumber { get; set; }
    public UserRole Role { get; set; }

    public User()
    {
        Jmbg = string.Empty;
        Email = string.Empty;
        Password = string.Empty;
        FirstName = string.Empty;
        LastName = string.Empty;
        PhoneNumber = string.Empty;
    }

    public User(string jmbg, string email, string password, string firstName, string lastName, string phoneNumber, UserRole role)
    {
        Jmbg = jmbg;
        Email = email;
        Password = password;
        FirstName = firstName;
        LastName = lastName;
        PhoneNumber = phoneNumber;
        Role = role;
    }

    public bool IsPasswordCorrect(string password)
    {
        return Password == password;
    }

    public string[] ToCSV()
    {
        return
        [
            Jmbg ?? string.Empty,
            Email ?? string.Empty,
            Password ?? string.Empty,
            FirstName ?? string.Empty,
            LastName ?? string.Empty,
            PhoneNumber ?? string.Empty,
            Role.ToString()
        ];
    }

    public void FromCSV(string[] values)
    {
        Jmbg = values[0];
        Email = values[1];
        Password = values[2];
        FirstName = values[3];
        LastName = values[4];
        PhoneNumber = values[5];
        Role = Enum.Parse<UserRole>(values[6]);
    }
}
