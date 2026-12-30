using BuildingManagement.Domain.RepositoryInterfaces;
using BuildingManagement.Repositories;

namespace BuildingManagement.Applications.Utilities;

public class Injector
{
    private static Dictionary<Type, object> _implementations = new Dictionary<Type, object>
    {
        { typeof(IUserRepository), new UserRepository() },
        { typeof(IBuildingRepository), new BuildingRepository() },
        { typeof(IApartmentRepository), new ApartmentRepository() },
        { typeof(IAccessRequestRepository), new AccessRequestRepository() }
    };

    public static T CreateInstance<T>()
    {
        Type type = typeof(T);
        if (_implementations.TryGetValue(type, out object? implementation))
        {
            return (T)implementation;
        }
        throw new ArgumentException($"No implementation found for type {type}");
    }
}
