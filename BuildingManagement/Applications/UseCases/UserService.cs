using BuildingManagement.Applications.Utilities;
using BuildingManagement.Domain.Models;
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

    public User Login(string email, string password)
    {
        User? user = GetByEmail(email);
        if (user == null || !user.IsPasswordCorrect(password))
        {
            throw new InvalidOperationException("Invalid email or password.");
        }
        return user;
    }
}
