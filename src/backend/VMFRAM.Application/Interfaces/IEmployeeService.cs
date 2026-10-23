using VMFRAM.Application.Common;
using VMFRAM.Application.DTOs;
using VMFRAM.IntegrationContracts.Contracts;

namespace VMFRAM.Application.Interfaces;

public interface IEmployeeService
{
    Task<PagedResult<EmployeeDto>> GetEmployeesAsync(string? search, string? department, string? status, int page, int pageSize);
    Task<EmployeeDto?> GetEmployeeByIdAsync(Guid id);
    Task<EmployeeDto?> GetEmployeeByArmyNumberAsync(string armyNumber);
    Task<EmployeeDto> RegisterEmployeeAsync(CreateEmployeeDto dto, string username);
    Task<EmployeeDto> UpdateEmployeeAsync(Guid id, UpdateEmployeeDto dto, string username);
    Task<bool> DeleteEmployeeAsync(Guid id, string username);
    Task<bool> ActivateEmployeeAsync(Guid id, string username);
    Task<bool> DeactivateEmployeeAsync(Guid id, string reason, string username);
    Task<PagedResult<AttendanceEventDto>> GetEmployeeAttendanceHistoryAsync(Guid employeeId, int page, int pageSize);
}

public interface IAttendanceService
{
    Task<PagedResult<AttendanceSessionDto>> GetAttendanceSessionsAsync(
        DateTime? date = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        string? search = null,
        string? department = null,
        int page = 1,
        int pageSize = 15);
    Task<AttendanceEventDto> ProcessAttendanceEventAsync(AttendanceIngestionContract contract);
    Task<bool> CorrectAttendanceAsync(AttendanceCorrectionRequestDto dto, string username);
    Task<List<AttendanceSessionDto>> GetTodayAttendanceSummaryAsync();
}
