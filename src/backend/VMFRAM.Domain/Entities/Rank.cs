using VMFRAM.Domain.Common;

namespace VMFRAM.Domain.Entities;

public class Rank : BaseEntity
{
    public string RankCode { get; set; } = string.Empty;
    public string RankName { get; set; } = string.Empty;
    public string Category { get; set; } = "Officers"; // Officers, JCO, OR, Civilian
    public int SeniorityOrder { get; set; } = 1;
    public bool IsActive { get; set; } = true;
    public string? Description { get; set; }
}
