using System.Globalization;
using BuildingManagement.Applications.UtilityInterfaces;
using BuildingManagement.Domain.Models.Enums;

namespace BuildingManagement.Domain.Models;

public class AccessRequest : ISerializable
{
    public Guid Id { get; set; }
    public string ResidentJmbg { get; set; }
    public string BuildingCode { get; set; }
    public int ApartmentNumber { get; set; }
    public DateTime CreatedAt { get; set; }
    public RequestStatus Status { get; set; }
    public string RejectionReason { get; set; }

    public AccessRequest()
    {
        ResidentJmbg = string.Empty;
        BuildingCode = string.Empty;
        RejectionReason = string.Empty;
    }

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

    public bool IsPending()
    {
        return Status == RequestStatus.Pending;
    }

    public bool IsApproved()
    {
        return Status == RequestStatus.Approved;
    }

    public void Approve()
    {
        if (!IsPending())
        {
            throw new InvalidOperationException("Only a pending request can be approved.");
        }
        Status = RequestStatus.Approved;
    }

    public void Reject(string rejectionReason)
    {
        if (!IsPending())
        {
            throw new InvalidOperationException("Only a pending request can be rejected.");
        }
        if (string.IsNullOrWhiteSpace(rejectionReason))
        {
            throw new InvalidOperationException("Rejection reason is required.");
        }
        Status = RequestStatus.Rejected;
        RejectionReason = rejectionReason.Trim();
    }

    public string[] ToCSV()
    {
        return
        [
            Id.ToString(),
            ResidentJmbg ?? string.Empty,
            BuildingCode ?? string.Empty,
            ApartmentNumber.ToString(),
            CreatedAt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
            Status.ToString(),
            RejectionReason ?? string.Empty
        ];
    }

    public void FromCSV(string[] values)
    {
        Id = Guid.Parse(values[0]);
        ResidentJmbg = values[1];
        BuildingCode = values[2];
        ApartmentNumber = int.Parse(values[3]);
        CreatedAt = DateTime.Parse(values[4]);
        Status = Enum.Parse<RequestStatus>(values[5]);
        RejectionReason = values[6];
    }
}
