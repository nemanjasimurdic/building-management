using BuildingManagement.Domain.Models;

namespace BuildingManagement.Domain.RepositoryInterfaces;

public interface IAccessRequestRepository
{
    List<AccessRequest> GetAll();
    void Add(AccessRequest request);
}
