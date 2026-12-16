using BuildingManagement.Domain.Models;

namespace BuildingManagement.Domain.RepositoryInterfaces;

public interface IApartmentRepository
{
    List<Apartment> GetAll();
}
