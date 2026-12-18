using BuildingManagement.Domain.Models;
using BuildingManagement.Domain.Models.Enums;

namespace BuildingManagement.WPF.DTOs;

public class AccessRequestDTO
{
    public string BuildingCode { get; set; }
    public int ApartmentNumber { get; set; }
    public DateTime CreatedAt { get; set; }
    public RequestStatus Status { get; set; }
    public string RejectionReason { get; set; }

    public AccessRequestDTO(AccessRequest request)
    {
        BuildingCode = request.BuildingCode;
        ApartmentNumber = request.ApartmentNumber;
        CreatedAt = request.CreatedAt;
        Status = request.Status;
        RejectionReason = request.RejectionReason;
    }
}
