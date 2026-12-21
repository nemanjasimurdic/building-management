using BuildingManagement.Domain.Models;
using BuildingManagement.Domain.Models.Enums;

namespace BuildingManagement.WPF.DTOs;

public class ManagerAccessRequestDTO
{
    public Guid Id { get; set; }
    public string BuildingCode { get; set; }
    public string ResidentName { get; set; }
    public string ResidentJmbg { get; set; }
    public int ApartmentNumber { get; set; }
    public DateTime CreatedAt { get; set; }
    public RequestStatus Status { get; set; }

    public ManagerAccessRequestDTO(AccessRequest request, User resident)
    {
        Id = request.Id;
        BuildingCode = request.BuildingCode;
        ResidentName = $"{resident.FirstName} {resident.LastName}";
        ResidentJmbg = request.ResidentJmbg;
        ApartmentNumber = request.ApartmentNumber;
        CreatedAt = request.CreatedAt;
        Status = request.Status;
    }
}
