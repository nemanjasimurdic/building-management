using BuildingManagement.Domain.Models.Enums;

namespace BuildingManagement.WPF.ViewModel;

public static class RequestStatusFilterExtensions
{
    public static RequestStatus? ToRequestStatus(this RequestStatusFilter filter)
    {
        return filter switch
        {
            RequestStatusFilter.Pending => RequestStatus.Pending,
            RequestStatusFilter.Approved => RequestStatus.Approved,
            RequestStatusFilter.Rejected => RequestStatus.Rejected,
            _ => null
        };
    }
}
