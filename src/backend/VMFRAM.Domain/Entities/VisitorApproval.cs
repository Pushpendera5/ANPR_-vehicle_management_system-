using VMFRAM.Domain.Common;
using VMFRAM.Domain.Enums;

namespace VMFRAM.Domain.Entities;

public class VisitorApproval : BaseEntity
{
    public Guid VisitorId { get; set; }
    public Visitor? Visitor { get; set; }

    public string ApproverName { get; set; } = string.Empty;
    public string ApproverRole { get; set; } = "Security Supervisor";
    public ApprovalStatus Status { get; set; } = ApprovalStatus.Pending;
    public string ApprovalType { get; set; } = "Security Clearance";
    public DateTimeOffset DecisionTime { get; set; } = IstClock.Now;
    public string? Comments { get; set; }
}
