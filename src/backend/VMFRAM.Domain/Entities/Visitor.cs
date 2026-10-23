using VMFRAM.Domain.Common;
using VMFRAM.Domain.Enums;

namespace VMFRAM.Domain.Entities;

public class Visitor : BaseEntity
{
    public int SrNo { get; set; }
    public string Name { get; set; } = string.Empty;
    public string IdNumber { get; set; } = string.Empty;
    public string IdType { get; set; } = "Govt ID";
    public string MobileNumber { get; set; } = string.Empty;
    public string Purpose { get; set; } = string.Empty;
    public string MeetingWithWhom { get; set; } = string.Empty;
    public string? HostDepartment { get; set; }

    public VisitorAuthorizationStatus AuthorizationStatus { get; set; } = VisitorAuthorizationStatus.Pending;
    public DateTimeOffset PermissionValidFrom { get; set; }
    public DateTimeOffset PermissionValidUntil { get; set; }

    public string VisitorStatus { get; set; } = "Active";
    public string? PhotoUrl { get; set; }
    public string? FaceEnrollmentReference { get; set; }
    public string? Remarks { get; set; }

    public ICollection<VisitorVisit> Visits { get; set; } = new List<VisitorVisit>();
    public ICollection<VisitorApproval> Approvals { get; set; } = new List<VisitorApproval>();
}
