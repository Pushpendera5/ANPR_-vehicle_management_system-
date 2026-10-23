using System.Text;
using Microsoft.EntityFrameworkCore;
using VMFRAM.Application.DTOs;
using VMFRAM.Application.Interfaces;
using VMFRAM.Domain.Common;
using VMFRAM.Domain.Enums;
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
        {
            var to = filter.ToDate.Value.ToIst();
            if (to.TimeOfDay == TimeSpan.Zero)
            {
                to = to.Date.AddDays(1).AddTicks(-1);
            }
            query = query.Where(m => m.MovementTime <= to);
        }
        if (filter.GateId.HasValue)
            query = query.Where(m => m.GateId == filter.GateId.Value);

        if (!string.IsNullOrWhiteSpace(filter.Direction))
        {
            if (Enum.TryParse<MovementDirection>(filter.Direction, true, out var dir))
                query = query.Where(m => m.Direction == dir);
        }

        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var search = filter.SearchTerm.Trim();
            query = query.Where(m =>
                m.VehicleNumber.Contains(search) ||
                (m.DriverName != null && m.DriverName.Contains(search)) ||
                (m.DriverMobile != null && m.DriverMobile.Contains(search)) ||
                (m.GateName != null && m.GateName.Contains(search)) ||
                (m.Vehicle != null && (m.Vehicle.OwnerName.Contains(search) || m.Vehicle.OwnerOrganisation.Contains(search) || m.Vehicle.VehicleType.Contains(search))));
        }

        var list = await query.OrderByDescending(m => m.MovementTime).Take(5000).ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("Sr No.,Movement Time (IST),Vehicle Number,Vehicle Type,Unit / Branch,Owner / Officer Name,Direction,Gate Checkpoint,Access Decision,Barrier Status,Detection Source");

        int srNo = 1;
        foreach (var item in list)
        {
            var istTime = item.MovementTime.ToIst().ToString("yyyy-MM-dd HH:mm:ss");
            var source = !string.IsNullOrWhiteSpace(item.RecordedBy) ? item.RecordedBy : "ANPR Camera";
            var vType = item.Vehicle?.VehicleType ?? "—";
            var unit = item.Vehicle?.OwnerOrganisation ?? "—";
            var owner = item.Vehicle?.OwnerName ?? "—";
            var gate = !string.IsNullOrWhiteSpace(item.GateName) ? item.GateName : "Main Gate";

            sb.AppendLine($"\"{srNo++}\",\"{istTime}\",\"{item.VehicleNumber}\",\"{vType}\",\"{unit}\",\"{owner}\",\"{item.Direction}\",\"{gate}\",\"{item.Decision}\",\"{item.BarrierStatus}\",\"{source}\"");
        }

        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
    }

    public async Task<byte[]> ExportVisitorReportCsvAsync(ReportFilterDto filter)
    {
        var query = _db.VisitorVisits.AsNoTracking().Include(v => v.Visitor).Include(v => v.Gate).AsQueryable();

        if (filter.FromDate.HasValue)
            query = query.Where(v => v.InTime >= filter.FromDate.Value.ToIst());
        if (filter.ToDate.HasValue)
        {
            var to = filter.ToDate.Value.ToIst();
            if (to.TimeOfDay == TimeSpan.Zero)
            {
                to = to.Date.AddDays(1).AddTicks(-1);
            }
            query = query.Where(v => v.InTime <= to);
        }
        if (filter.GateId.HasValue)
            query = query.Where(v => v.GateId == filter.GateId.Value);

        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var search = filter.SearchTerm.Trim();
            query = query.Where(v =>
                (v.PassNumber != null && v.PassNumber.Contains(search)) ||
                v.VisitNumber.Contains(search) ||
                (v.Visitor != null && (v.Visitor.Name.Contains(search) || v.Visitor.IdNumber.Contains(search) || v.Visitor.MobileNumber.Contains(search) || (v.Visitor.HostDepartment != null && v.Visitor.HostDepartment.Contains(search)))) ||
                v.HostName.Contains(search) ||
                v.Purpose.Contains(search) ||
                (v.GateName != null && v.GateName.Contains(search)));
        }

        var list = await query.OrderByDescending(v => v.InTime).Take(5000).ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("Sr No.,Pass Number,Visitor Name,ID Type,ID Number,Mobile Number,Host Officer,Host Department,Purpose of Visit,Gate Checkpoint,In Time (IST),Out Time (IST),Status");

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
            var statusStr = item.Status.ToString() == "1" || item.Status.ToString().Equals("Inside", StringComparison.OrdinalIgnoreCase) ? "Inside Compound" : "Departed";

            sb.AppendLine($"\"{srNo++}\",\"{passNo}\",\"{item.Visitor?.Name}\",\"{idType}\",\"{idNumber}\",\"{mobile}\",\"{item.HostName}\",\"{hostDept}\",\"{item.Purpose}\",\"{gate}\",\"{inTimeIst}\",\"{outTimeIst}\",\"{statusStr}\"");
        }

        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
    }

    public async Task<byte[]> ExportAttendanceReportCsvAsync(ReportFilterDto filter)
    {
        var query = _db.AttendanceSessions.AsNoTracking().Include(s => s.Employee).Include(s => s.Shift).AsQueryable();

        if (filter.FromDate.HasValue)
            query = query.Where(s => s.Date >= filter.FromDate.Value.ToIst().Date);
        if (filter.ToDate.HasValue)
            query = query.Where(s => s.Date <= filter.ToDate.Value.ToIst().Date);

        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var search = filter.SearchTerm.Trim();
            query = query.Where(s =>
                s.ArmyNumber.Contains(search) ||
                (s.Employee != null && (
                    s.Employee.Name.Contains(search) ||
                    s.Employee.Rank.Contains(search) ||
                    s.Employee.UnitBranch.Contains(search) ||
                    (s.Employee.Appointment != null && s.Employee.Appointment.Contains(search)))));
        }

        var list = await query.OrderByDescending(s => s.Date).Take(5000).ToListAsync();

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

        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
    }
}
