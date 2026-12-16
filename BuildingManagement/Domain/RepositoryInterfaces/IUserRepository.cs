using BuildingManagement.Domain.Models;

namespace BuildingManagement.Domain.RepositoryInterfaces;

public interface IUserRepository
{
    User? GetByEmail(string email);
}
