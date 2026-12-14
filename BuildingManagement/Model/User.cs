using BuildingManagement.Model.Enums;

namespace BuildingManagement.Model;

public class User
{
    public string Jmbg { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string PhoneNumber { get; set; }
    public UserRole Role { get; set; }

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
}
