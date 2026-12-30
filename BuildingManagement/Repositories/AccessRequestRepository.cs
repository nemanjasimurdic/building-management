using BuildingManagement.Applications.Utilities;
using BuildingManagement.Domain.Models;
using BuildingManagement.Domain.RepositoryInterfaces;

namespace BuildingManagement.Repositories;

public class AccessRequestRepository : IAccessRequestRepository
{
    private const string FilePath = "../../../Resources/Data/accessRequests.csv";

    private readonly Serializer<AccessRequest> _serializer;
    private readonly List<AccessRequest> _requests;

    public AccessRequestRepository()
    {
        _serializer = new Serializer<AccessRequest>();
        _requests = _serializer.FromCSV(FilePath);
    }

    public List<AccessRequest> GetAll()
    {
        return _requests;
    }

    public void Add(AccessRequest request)
    {
        _requests.Add(request);
        _serializer.ToCSV(FilePath, _requests);
    }

    public void Delete(Guid id)
    {
        _requests.RemoveAll(request => request.Id == id);
        _serializer.ToCSV(FilePath, _requests);
    }

    public void Update(AccessRequest request)
    {
        int index = _requests.FindIndex(stored => stored.Id == request.Id);
        if (index >= 0)
        {
            _requests[index] = request;
        }
        _serializer.ToCSV(FilePath, _requests);
    }
}
