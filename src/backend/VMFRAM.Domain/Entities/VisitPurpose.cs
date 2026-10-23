using VMFRAM.Domain.Common;

namespace VMFRAM.Domain.Entities;

public class VisitPurpose : BaseEntity
{
    public string PurposeCode { get; set; } = string.Empty;
    public string PurposeName { get; set; } = string.Empty;
    public string Category { get; set; } = "Official"; // Official, Contractor, Service, Personal
    public bool RequiresEscort { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public string? Description { get; set; }
}
