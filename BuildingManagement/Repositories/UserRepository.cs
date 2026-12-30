using BuildingManagement.Applications.Utilities;
using BuildingManagement.Domain.Models;
using BuildingManagement.Domain.RepositoryInterfaces;

namespace BuildingManagement.Repositories;

public class UserRepository : IUserRepository
{
    private const string FilePath = "../../../Resources/Data/users.csv";

    private readonly Serializer<User> _serializer;
    private readonly List<User> _users;

    public UserRepository()
    {
        _serializer = new Serializer<User>();
        _users = _serializer.FromCSV(FilePath);
    }

    public User? GetByEmail(string email)
    {
        return _users.Find(user => string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase));
    }

    public User? GetByJmbg(string jmbg)
    {
        return _users.Find(user => user.Jmbg == jmbg);
    }

    public void Add(User user)
    {
        _users.Add(user);
        _serializer.ToCSV(FilePath, _users);
    }
}
