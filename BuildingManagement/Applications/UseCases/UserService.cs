using BuildingManagement.Applications.Utilities;
using BuildingManagement.Domain.Models;
using BuildingManagement.Domain.Models.Enums;
using BuildingManagement.Domain.RepositoryInterfaces;

namespace BuildingManagement.Applications.UseCases;

public class UserService : IUserRepository
{
    private readonly IUserRepository _repository;

    public UserService()
    {
        _repository = Injector.CreateInstance<IUserRepository>();
    }

    public User? GetByEmail(string email)
    {
        return _repository.GetByEmail(email);
    }

    public User? GetByJmbg(string jmbg)
    {
        return _repository.GetByJmbg(jmbg);
    }

    public void Add(User user)
    {
        _repository.Add(user);
    }

    public User Login(string email, string password)
    {
        User? user = GetByEmail(email);
        if (user == null || !user.IsPasswordCorrect(password))
        {
            throw new InvalidOperationException("Invalid email or password.");
        }
        return user;
    }

    public void RegisterResident(User user)
    {
        Register(user, UserRole.Resident);
    }

    public void RegisterManager(User user)
    {
        Register(user, UserRole.Manager);
    }

    private void Register(User user, UserRole role)
    {
        EnsureUserIsUnique(user);
        user.Role = role;
        Add(user);
    }

    private void EnsureUserIsUnique(User user)
    {
        if (GetByJmbg(user.Jmbg) != null)
        {
            throw new InvalidOperationException("A user with this JMBG already exists.");
        }
        if (GetByEmail(user.Email) != null)
        {
            throw new InvalidOperationException("A user with this email already exists.");
        }
    }
}
