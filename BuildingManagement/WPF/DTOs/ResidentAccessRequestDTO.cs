using BuildingManagement.Domain.Models;
using BuildingManagement.Domain.Models.Enums;

namespace BuildingManagement.WPF.DTOs;

public class ResidentAccessRequestDTO
{
    public Guid Id { get; set; }
    public string BuildingCode { get; set; }
    public int ApartmentNumber { get; set; }
    public DateTime CreatedAt { get; set; }
    public RequestStatus Status { get; set; }
    public string RejectionReason { get; set; }

    public ResidentAccessRequestDTO(AccessRequest request)
    {
        Id = request.Id;
        BuildingCode = request.BuildingCode;
        ApartmentNumber = request.ApartmentNumber;
        CreatedAt = request.CreatedAt;
        Status = request.Status;
        RejectionReason = request.RejectionReason;
    }
}
