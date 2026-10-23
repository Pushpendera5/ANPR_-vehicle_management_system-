using VMFRAM.Domain.Common;
using VMFRAM.Domain.Enums;

namespace VMFRAM.Domain.Entities;

public class VisitorVisit : BaseEntity
{
    public Guid VisitorId { get; set; }
    public Visitor? Visitor { get; set; }

    public string VisitNumber { get; set; } = string.Empty;
    public string PassNumber { get; set; } = string.Empty;

    public Guid? GateId { get; set; }
    public Gate? Gate { get; set; }
    public string GateName { get; set; } = string.Empty;

    public string HostName { get; set; } = string.Empty;
    public string Purpose { get; set; } = string.Empty;

    public DateTimeOffset InTime { get; set; } = IstClock.Now;
    public DateTimeOffset? OutTime { get; set; }

    public VisitorVisitStatus Status { get; set; } = VisitorVisitStatus.Inside;
    public string EnteredBy { get; set; } = "Gate Operator";
    public string? ExitedBy { get; set; }

    public string? VehicleNumber { get; set; }
    public string? Remarks { get; set; }
}
