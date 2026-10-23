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
        var query = _db.VehicleMovements.AsNoTracking().AsQueryable();

        if (filter.FromDate.HasValue)
            query = query.Where(m => m.MovementTime >= filter.FromDate.Value.ToIst());
        if (filter.ToDate.HasValue)
            query = query.Where(m => m.MovementTime <= filter.ToDate.Value.ToIst());
        if (filter.GateId.HasValue)
            query = query.Where(m => m.GateId == filter.GateId.Value);

        var list = await query.OrderByDescending(m => m.MovementTime).Take(1000).ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("ID,Vehicle Number,Gate Name,Direction,Movement Time (IST),Driver Name,Driver Mobile,Decision,Barrier Status,Detection Source");

        foreach (var item in list)
        {
            var istTime = item.MovementTime.ToIst().ToString("yyyy-MM-dd HH:mm:ss");
            var source = !string.IsNullOrWhiteSpace(item.RecordedBy) ? item.RecordedBy : "ANPR Camera";
            sb.AppendLine($"\"{item.Id}\",\"{item.VehicleNumber}\",\"{item.GateName}\",\"{item.Direction}\",\"{istTime}\",\"{item.DriverName}\",\"{item.DriverMobile}\",\"{item.Decision}\",\"{item.BarrierStatus}\",\"{source}\"");
        }

        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    public async Task<byte[]> ExportVisitorReportCsvAsync(ReportFilterDto filter)
    {
        var query = _db.VisitorVisits.AsNoTracking().Include(v => v.Visitor).AsQueryable();

        if (filter.FromDate.HasValue)
            query = query.Where(v => v.InTime >= filter.FromDate.Value.ToIst());
        if (filter.ToDate.HasValue)
            query = query.Where(v => v.InTime <= filter.ToDate.Value.ToIst());

        var list = await query.OrderByDescending(v => v.InTime).Take(1000).ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("Visit Number,Pass Number,Visitor Name,ID Number,Gate Name,Host Name,Purpose,In Time (IST),Out Time (IST),Status,Vehicle Number");

        foreach (var item in list)
        {
            var inTimeIst = item.InTime.ToIst().ToString("yyyy-MM-dd HH:mm:ss");
            var outTimeIst = item.OutTime.HasValue ? item.OutTime.Value.ToIst().ToString("yyyy-MM-dd HH:mm:ss") : "—";
            sb.AppendLine($"\"{item.VisitNumber}\",\"{item.PassNumber}\",\"{item.Visitor?.Name}\",\"{item.Visitor?.IdNumber}\",\"{item.GateName}\",\"{item.HostName}\",\"{item.Purpose}\",\"{inTimeIst}\",\"{outTimeIst}\",\"{item.Status}\",\"{item.VehicleNumber}\"");
        }

        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    public async Task<byte[]> ExportAttendanceReportCsvAsync(ReportFilterDto filter)
    {
        var query = _db.AttendanceSessions.AsNoTracking().Include(s => s.Employee).AsQueryable();

        if (filter.FromDate.HasValue)
            query = query.Where(s => s.Date >= filter.FromDate.Value.ToIst().Date);
        if (filter.ToDate.HasValue)
            query = query.Where(s => s.Date <= filter.ToDate.Value.ToIst().Date);

        var list = await query.OrderByDescending(s => s.Date).Take(1000).ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("Date,Army Number,Name,Rank,Unit Branch,First In (IST),Last Out (IST),Hours Worked,Status,Is Corrected");

        foreach (var item in list)
        {
            var firstIn = item.FirstInTime.HasValue ? item.FirstInTime.Value.ToIst().ToString("HH:mm:ss") : "—";
            var lastOut = item.LastOutTime.HasValue ? item.LastOutTime.Value.ToIst().ToString("HH:mm:ss") : "—";
            var corrected = item.IsCorrected ? "Yes" : "No";
            sb.AppendLine($"\"{item.Date:yyyy-MM-dd}\",\"{item.ArmyNumber}\",\"{item.Employee?.Name}\",\"{item.Employee?.Rank}\",\"{item.Employee?.UnitBranch}\",\"{firstIn}\",\"{lastOut}\",\"{item.TotalHoursWorked:F2}\",\"{item.Status}\",\"{corrected}\"");
        }

        return Encoding.UTF8.GetBytes(sb.ToString());
    }
}
