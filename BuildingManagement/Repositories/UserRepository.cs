using BuildingManagement.Applications.Utilities;
using BuildingManagement.Domain.Models;
using BuildingManagement.Domain.RepositoryInterfaces;

namespace BuildingManagement.Repositories;

public class UserRepository : IUserRepository
{
    private const string FilePath = "../../../Resources/Data/users.csv";

    private readonly List<User> _users;

    public UserRepository()
    {
        Serializer<User> serializer = new Serializer<User>();
        _users = serializer.FromCSV(FilePath);
    }

    public User? GetByEmail(string email)
    {
        return _users.Find(user => string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase));
    }
}
