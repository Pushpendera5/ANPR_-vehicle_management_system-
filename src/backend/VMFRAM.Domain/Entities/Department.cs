using VMFRAM.Domain.Common;

namespace VMFRAM.Domain.Entities;

public class Department : BaseEntity
{
    public string UnitCode { get; set; } = string.Empty;
    public string UnitName { get; set; } = string.Empty;
    public string? HeadOfUnit { get; set; }
    public string? ContactNumber { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
