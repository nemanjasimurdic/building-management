using BuildingManagement.Applications.Utilities;
using BuildingManagement.Domain.Models;
using BuildingManagement.Domain.RepositoryInterfaces;

namespace BuildingManagement.Repositories;

public class ApartmentRepository : IApartmentRepository
{
    private const string FilePath = "../../../Resources/Data/apartments.csv";

    private readonly List<Apartment> _apartments;

    public ApartmentRepository()
    {
        Serializer<Apartment> serializer = new Serializer<Apartment>();
        _apartments = serializer.FromCSV(FilePath);
    }

    public List<Apartment> GetAll()
    {
        return _apartments;
    }
}
