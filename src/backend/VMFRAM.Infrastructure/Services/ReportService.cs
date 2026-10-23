using System.Text;
using Microsoft.EntityFrameworkCore;
using VMFRAM.Application.DTOs;
using VMFRAM.Application.Interfaces;
using VMFRAM.Domain.Common;
using VMFRAM.Infrastructure.Data;

namespace VMFRAM.Infrastructure.Services;

public class ReportService : IReportService
{
    private readonly VmframDbContext _db;

    public ReportService(VmframDbContext db)
    {
        _db = db;
    }

    public async Task<byte[]> ExportVehicleReportCsvAsync(ReportFilterDto filter)
    {
        var query = _db.VehicleMovements.AsNoTracking().Include(m => m.Vehicle).AsQueryable();

        if (filter.FromDate.HasValue)
            query = query.Where(m => m.MovementTime >= filter.FromDate.Value.ToIst());
        if (filter.ToDate.HasValue)
            query = query.Where(m => m.MovementTime <= filter.ToDate.Value.ToIst());
        if (filter.GateId.HasValue)
            query = query.Where(m => m.GateId == filter.GateId.Value);

        var list = await query.OrderByDescending(m => m.MovementTime).Take(2000).ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("Sr No.,Movement Time (IST),Vehicle Number,Vehicle Type,Unit / Branch,Owner / Officer,Direction,Gate Checkpoint,Driver Name,Driver Mobile,Access Decision,Barrier Status,Detection Source");

        int srNo = 1;
        foreach (var item in list)
        {
            var istTime = item.MovementTime.ToIst().ToString("yyyy-MM-dd HH:mm:ss");
            var source = !string.IsNullOrWhiteSpace(item.RecordedBy) ? item.RecordedBy : "ANPR Camera";
            var vType = item.Vehicle?.VehicleType ?? "—";
            var unit = item.Vehicle?.OwnerOrganisation ?? "—";
            var owner = item.Vehicle?.OwnerName ?? "—";
            var driver = !string.IsNullOrWhiteSpace(item.DriverName) ? item.DriverName : "—";
            var mobile = !string.IsNullOrWhiteSpace(item.DriverMobile) ? item.DriverMobile : "—";
            var gate = !string.IsNullOrWhiteSpace(item.GateName) ? item.GateName : "Main Gate";

            sb.AppendLine($"\"{srNo++}\",\"{istTime}\",\"{item.VehicleNumber}\",\"{vType}\",\"{unit}\",\"{owner}\",\"{item.Direction}\",\"{gate}\",\"{driver}\",\"{mobile}\",\"{item.Decision}\",\"{item.BarrierStatus}\",\"{source}\"");
        }

        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    public async Task<byte[]> ExportVisitorReportCsvAsync(ReportFilterDto filter)
    {
        var query = _db.VisitorVisits.AsNoTracking().Include(v => v.Visitor).Include(v => v.Gate).AsQueryable();

        if (filter.FromDate.HasValue)
            query = query.Where(v => v.InTime >= filter.FromDate.Value.ToIst());
        if (filter.ToDate.HasValue)
            query = query.Where(v => v.InTime <= filter.ToDate.Value.ToIst());

        var list = await query.OrderByDescending(v => v.InTime).Take(2000).ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("Sr No.,Pass Number,Visitor Name,ID Type,ID Number,Mobile Number,Host Officer,Host Department,Purpose of Visit,Vehicle Number,Gate Checkpoint,In Time (IST),Out Time (IST),Status");

        int srNo = 1;
        foreach (var item in list)
        {
            var inTimeIst = item.InTime.ToIst().ToString("yyyy-MM-dd HH:mm:ss");
            var outTimeIst = item.OutTime.HasValue ? item.OutTime.Value.ToIst().ToString("yyyy-MM-dd HH:mm:ss") : "—";
            var idType = item.Visitor?.IdType ?? "—";
            var idNumber = item.Visitor?.IdNumber ?? "—";
            var mobile = item.Visitor?.MobileNumber ?? "—";
            var hostDept = item.Visitor?.HostDepartment ?? "—";
            var passNo = !string.IsNullOrWhiteSpace(item.PassNumber) ? item.PassNumber : item.VisitNumber;
            var gate = item.Gate?.GateName ?? (!string.IsNullOrWhiteSpace(item.GateName) ? item.GateName : "Main Gate");
            var veh = !string.IsNullOrWhiteSpace(item.VehicleNumber) ? item.VehicleNumber : "Pedestrian";
            var statusStr = item.Status.ToString() == "1" || item.Status.ToString().Equals("Inside", StringComparison.OrdinalIgnoreCase) ? "Inside Compound" : "Departed";

            sb.AppendLine($"\"{srNo++}\",\"{passNo}\",\"{item.Visitor?.Name}\",\"{idType}\",\"{idNumber}\",\"{mobile}\",\"{item.HostName}\",\"{hostDept}\",\"{item.Purpose}\",\"{veh}\",\"{gate}\",\"{inTimeIst}\",\"{outTimeIst}\",\"{statusStr}\"");
        }

        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    public async Task<byte[]> ExportAttendanceReportCsvAsync(ReportFilterDto filter)
    {
        var query = _db.AttendanceSessions.AsNoTracking().Include(s => s.Employee).Include(s => s.Shift).AsQueryable();

        if (filter.FromDate.HasValue)
            query = query.Where(s => s.Date >= filter.FromDate.Value.ToIst().Date);
        if (filter.ToDate.HasValue)
            query = query.Where(s => s.Date <= filter.ToDate.Value.ToIst().Date);

        var list = await query.OrderByDescending(s => s.Date).Take(2000).ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("Sr No.,Date (IST),Army Number,Rank,Personnel Name,Unit / Branch,Appointment,Shift Plan,First In (IST),Last Out (IST),Hours Worked,Status");

        int srNo = 1;
        foreach (var item in list)
        {
            var firstIn = item.FirstInTime.HasValue ? item.FirstInTime.Value.ToIst().ToString("HH:mm:ss") : "—";
            var lastOut = item.LastOutTime.HasValue ? item.LastOutTime.Value.ToIst().ToString("HH:mm:ss") : "—";
            var shift = item.Shift?.ShiftName ?? "—";
            var appointment = item.Employee?.Appointment ?? "—";
            var rank = item.Employee?.Rank ?? "—";
            var name = item.Employee?.Name ?? "—";
            var unit = item.Employee?.UnitBranch ?? "—";

            sb.AppendLine($"\"{srNo++}\",\"{item.Date:yyyy-MM-dd}\",\"{item.ArmyNumber}\",\"{rank}\",\"{name}\",\"{unit}\",\"{appointment}\",\"{shift}\",\"{firstIn}\",\"{lastOut}\",\"{item.TotalHoursWorked:F2} hrs\",\"{item.Status}\"");
        }

        return Encoding.UTF8.GetBytes(sb.ToString());
    }
}
