using BuildingManagement.Applications.Utilities;
using BuildingManagement.Domain.Models;
using BuildingManagement.Domain.RepositoryInterfaces;

namespace BuildingManagement.Repositories;

public class ApartmentRepository : IApartmentRepository
{
    private const string FilePath = "../../../Resources/Data/apartments.csv";

    private readonly Serializer<Apartment> _serializer;
    private readonly List<Apartment> _apartments;

    public ApartmentRepository()
    {
        _serializer = new Serializer<Apartment>();
        _apartments = _serializer.FromCSV(FilePath);
    }

    public List<Apartment> GetAll()
    {
        return _apartments;
    }

    public void Add(Apartment apartment)
    {
        _apartments.Add(apartment);
        _serializer.ToCSV(FilePath, _apartments);
    }
}
