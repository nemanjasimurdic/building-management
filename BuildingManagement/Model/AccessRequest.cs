using BuildingManagement.Model.Enums;

namespace BuildingManagement.Model;

public class AccessRequest
{
    public Guid Id { get; set; }
    public string ResidentJmbg { get; set; }
    public string BuildingCode { get; set; }
    public int ApartmentNumber { get; set; }
    public DateTime CreatedAt { get; set; }
    public RequestStatus Status { get; set; }
    public string RejectionReason { get; set; }

    public AccessRequest(Guid id, string residentJmbg, string buildingCode, int apartmentNumber, DateTime createdAt, RequestStatus status, string rejectionReason)
    {
        Id = id;
        ResidentJmbg = residentJmbg;
        BuildingCode = buildingCode;
        ApartmentNumber = apartmentNumber;
        CreatedAt = createdAt;
        Status = status;
        RejectionReason = rejectionReason;
    }
}
