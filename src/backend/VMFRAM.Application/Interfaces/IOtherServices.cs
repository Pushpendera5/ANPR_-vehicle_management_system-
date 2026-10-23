using VMFRAM.Application.DTOs;
using VMFRAM.IntegrationContracts.Contracts;

namespace VMFRAM.Application.Interfaces;

public interface IMasterService
{
    Task<List<GateDto>> GetGatesAsync();
    Task<GateDto> CreateGateAsync(CreateGateDto dto);
    Task<GateDto> UpdateGateAsync(Guid id, UpdateGateDto dto);
    Task<bool> DeleteGateAsync(Guid id);
    Task<List<LaneDto>> GetLanesAsync();
    Task<LaneDto> CreateLaneAsync(CreateLaneDto dto);
    Task<LaneDto> UpdateLaneAsync(Guid id, UpdateLaneDto dto);
    Task<bool> DeleteLaneAsync(Guid id);
    Task<List<DeviceDto>> ConfigureGateHardwareAsync(GateHardwareConfigDto dto);
    Task<List<DepartmentDto>> GetDepartmentsAsync();
    Task<DepartmentDto> CreateDepartmentAsync(CreateDepartmentDto dto);
    Task<DepartmentDto> UpdateDepartmentAsync(Guid id, UpdateDepartmentDto dto);
    Task<bool> DeleteDepartmentAsync(Guid id);
    Task<List<ShiftDto>> GetShiftsAsync();
    Task<List<DeviceDto>> GetDevicesAsync();
    Task<DeviceDto> CreateDeviceAsync(CreateDeviceDto dto);
    Task<DeviceDto> UpdateDeviceAsync(Guid id, UpdateDeviceDto dto);
    Task<bool> DeleteDeviceAsync(Guid id);
    Task<bool> UpdateDeviceStatusAsync(Guid deviceId, string status, string? error);
    Task<List<RankDto>> GetRanksAsync();
    Task<RankDto> CreateRankAsync(CreateRankDto dto);
    Task<RankDto> UpdateRankAsync(Guid id, UpdateRankDto dto);
    Task<bool> DeleteRankAsync(Guid id);
    Task<List<AppointmentDto>> GetAppointmentsAsync();
    Task<AppointmentDto> CreateAppointmentAsync(CreateAppointmentDto dto);
    Task<AppointmentDto> UpdateAppointmentAsync(Guid id, UpdateAppointmentDto dto);
    Task<bool> DeleteAppointmentAsync(Guid id);
    Task<List<VisitPurposeDto>> GetVisitPurposesAsync();
    Task<VisitPurposeDto> CreateVisitPurposeAsync(CreateVisitPurposeDto dto);
    Task<VisitPurposeDto> UpdateVisitPurposeAsync(Guid id, UpdateVisitPurposeDto dto);
    Task<bool> DeleteVisitPurposeAsync(Guid id);
    Task<List<SystemSettingDto>> GetSettingsAsync();
    Task<bool> UpdateSettingAsync(string key, string value);
}

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetDashboardSummaryAsync();
}

public interface IIntegrationSimulationService
{
    Task<ANPRDecisionResultContract> SimulateAnprEventAsync(ANPREventContract contract);
    Task<FaceDecisionResultContract> SimulateFaceEventAsync(FaceEventContract contract);
    Task<BarrierCommandResultContract> SimulateBarrierCommandAsync(BarrierCommandContract contract);
}

public interface IReportService
{
    Task<byte[]> ExportVehicleReportCsvAsync(ReportFilterDto filter);
    Task<byte[]> ExportVisitorReportCsvAsync(ReportFilterDto filter);
    Task<byte[]> ExportAttendanceReportCsvAsync(ReportFilterDto filter);
}

public interface IAuditService
{
    Task LogAsync(string? userId, string userName, string action, string entityName, string entityId, string? oldValues, string? newValues, string? reason, string? ipAddress);
}
