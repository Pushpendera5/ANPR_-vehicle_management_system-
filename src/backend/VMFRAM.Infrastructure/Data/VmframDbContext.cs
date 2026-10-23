using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VMFRAM.Domain.Entities;
using VMFRAM.Infrastructure.Identity;

namespace VMFRAM.Infrastructure.Data;

public class VmframDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
{
    public VmframDbContext(DbContextOptions<VmframDbContext> options) : base(options)
    {
    }

    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<VehicleMovement> VehicleMovements => Set<VehicleMovement>();
    public DbSet<Visitor> Visitors => Set<Visitor>();
    public DbSet<VisitorVisit> VisitorVisits => Set<VisitorVisit>();
    public DbSet<VisitorApproval> VisitorApprovals => Set<VisitorApproval>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<AttendanceEvent> AttendanceEvents => Set<AttendanceEvent>();
    public DbSet<AttendanceSession> AttendanceSessions => Set<AttendanceSession>();
    public DbSet<AttendanceCorrection> AttendanceCorrections => Set<AttendanceCorrection>();
    public DbSet<Gate> Gates => Set<Gate>();
    public DbSet<Lane> Lanes => Set<Lane>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Device> Devices => Set<Device>();
    public DbSet<Shift> Shifts => Set<Shift>();
    public DbSet<Rank> Ranks => Set<Rank>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<VisitPurpose> VisitPurposes => Set<VisitPurpose>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<ANPREvent> ANPREvents => Set<ANPREvent>();
    public DbSet<FaceRecognitionEvent> FaceRecognitionEvents => Set<FaceRecognitionEvent>();
    public DbSet<BarrierCommandLog> BarrierCommandLogs => Set<BarrierCommandLog>();
    public DbSet<AccessDecisionLog> AccessDecisionLogs => Set<AccessDecisionLog>();
    public DbSet<DeviceHealthLog> DeviceHealthLogs => Set<DeviceHealthLog>();
    public DbSet<SystemSetting> SystemSettings => Set<SystemSetting>();
    public DbSet<UserNotification> UserNotifications => Set<UserNotification>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Vehicle
        builder.Entity<Vehicle>(b =>
        {
            b.HasIndex(v => v.VehicleNumber).IsUnique().HasFilter("[IsDeleted] = 0");
            b.HasIndex(v => new { v.IsDeleted, v.SrNo });
            b.HasIndex(v => new { v.IsDeleted, v.VehicleNumber });
            b.Property(v => v.VehicleNumber).IsRequired().HasMaxLength(50);
            b.Property(v => v.OwnerOrganisation).IsRequired().HasMaxLength(150);
            b.Property(v => v.OwnerName).IsRequired().HasMaxLength(150);
            b.Property(v => v.MobileNumber).HasMaxLength(20);
            b.HasQueryFilter(v => !v.IsDeleted);
        });

        // VehicleMovement
        builder.Entity<VehicleMovement>(b =>
        {
            b.HasIndex(vm => vm.MovementTime);
            b.HasIndex(vm => vm.VehicleNumber);
            b.HasIndex(vm => new { vm.VehicleId, vm.MovementTime });
            b.HasIndex(vm => new { vm.IsDeleted, vm.MovementTime });
            b.HasOne(vm => vm.Vehicle)
                .WithMany(v => v.Movements)
                .HasForeignKey(vm => vm.VehicleId)
                .OnDelete(DeleteBehavior.SetNull);
            b.HasOne(vm => vm.Gate)
                .WithMany()
                .HasForeignKey(vm => vm.GateId)
                .OnDelete(DeleteBehavior.SetNull);
            b.HasQueryFilter(vm => !vm.IsDeleted);
        });

        // Visitor
        builder.Entity<Visitor>(b =>
        {
            b.HasIndex(v => v.IdNumber);
            b.HasIndex(v => v.PermissionValidUntil);
            b.HasIndex(v => new { v.IsDeleted, v.SrNo });
            b.HasIndex(v => new { v.IsDeleted, v.IdNumber });
            b.Property(v => v.Name).IsRequired().HasMaxLength(150);
            b.Property(v => v.IdNumber).IsRequired().HasMaxLength(50);
            b.Property(v => v.MobileNumber).HasMaxLength(20);
            b.Property(v => v.Purpose).IsRequired().HasMaxLength(200);
            b.Property(v => v.MeetingWithWhom).IsRequired().HasMaxLength(150);
            b.HasQueryFilter(v => !v.IsDeleted);
        });

        // VisitorVisit
        builder.Entity<VisitorVisit>(b =>
        {
            b.HasIndex(vv => vv.InTime);
            b.HasIndex(vv => vv.Status);
            b.HasIndex(vv => new { vv.VisitorId, vv.InTime });
            b.HasIndex(vv => new { vv.IsDeleted, vv.InTime });
            b.HasOne(vv => vv.Visitor)
                .WithMany(v => v.Visits)
                .HasForeignKey(vv => vv.VisitorId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne(vv => vv.Gate)
                .WithMany()
                .HasForeignKey(vv => vv.GateId)
                .OnDelete(DeleteBehavior.SetNull);
            b.HasQueryFilter(vv => !vv.IsDeleted);
        });

        // VisitorApproval
        builder.Entity<VisitorApproval>(b =>
        {
            b.HasOne(va => va.Visitor)
                .WithMany(v => v.Approvals)
                .HasForeignKey(va => va.VisitorId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasQueryFilter(va => !va.IsDeleted);
        });

        // Employee
        builder.Entity<Employee>(b =>
        {
            b.HasIndex(e => e.ArmyNumber).IsUnique().HasFilter("[IsDeleted] = 0");
            b.HasIndex(e => new { e.IsDeleted, e.SrNo });
            b.HasIndex(e => new { e.IsDeleted, e.ArmyNumber });
            b.Property(e => e.ArmyNumber).IsRequired().HasMaxLength(50);
            b.Property(e => e.Rank).IsRequired().HasMaxLength(50);
            b.Property(e => e.Name).IsRequired().HasMaxLength(150);
            b.Property(e => e.UnitBranch).IsRequired().HasMaxLength(150);
            b.Property(e => e.Appointment).HasMaxLength(100);
            b.Property(e => e.MobileNumber).HasMaxLength(20);
            b.HasOne(e => e.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.SetNull);
            b.HasOne(e => e.Shift)
                .WithMany()
                .HasForeignKey(e => e.ShiftId)
                .OnDelete(DeleteBehavior.SetNull);
            b.HasQueryFilter(e => !e.IsDeleted);
        });

        // AttendanceEvent
        builder.Entity<AttendanceEvent>(b =>
        {
            b.HasIndex(ae => ae.EventTime);
            b.HasIndex(ae => ae.ArmyNumber);
            b.HasIndex(ae => new { ae.EmployeeId, ae.EventTime });
            b.HasOne(ae => ae.Employee)
                .WithMany(e => e.AttendanceEvents)
                .HasForeignKey(ae => ae.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasQueryFilter(ae => !ae.IsDeleted);
        });

        // AttendanceSession
        builder.Entity<AttendanceSession>(b =>
        {
            b.HasIndex(s => new { s.EmployeeId, s.Date }).IsUnique();
            b.HasIndex(s => s.Date);
            b.HasIndex(s => new { s.Date, s.EmployeeId });
            b.HasOne(s => s.Employee)
                .WithMany(e => e.AttendanceSessions)
                .HasForeignKey(s => s.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasQueryFilter(s => !s.IsDeleted);
        });

        // AttendanceCorrection
        builder.Entity<AttendanceCorrection>(b =>
        {
            b.HasOne(ac => ac.AttendanceSession)
                .WithMany(s => s.Corrections)
                .HasForeignKey(ac => ac.AttendanceSessionId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne(ac => ac.Employee)
                .WithMany()
                .HasForeignKey(ac => ac.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasQueryFilter(ac => !ac.IsDeleted);
        });

        // DeviceHealthLog
        builder.Entity<DeviceHealthLog>(b =>
        {
            b.HasOne(d => d.Device)
                .WithMany()
                .HasForeignKey(d => d.DeviceId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasQueryFilter(d => !d.IsDeleted);
        });

        // Gate
        builder.Entity<Gate>(b =>
        {
            b.HasIndex(g => g.GateNumber).IsUnique().HasFilter("[IsDeleted] = 0");
            b.Property(g => g.GateNumber).IsRequired().HasMaxLength(50);
            b.Property(g => g.GateName).IsRequired().HasMaxLength(100);
            b.HasQueryFilter(g => !g.IsDeleted);
        });

        // Department
        builder.Entity<Department>(b =>
        {
            b.HasIndex(d => d.UnitCode).IsUnique().HasFilter("[IsDeleted] = 0");
            b.Property(d => d.UnitCode).IsRequired().HasMaxLength(50);
            b.Property(d => d.UnitName).IsRequired().HasMaxLength(100);
            b.HasQueryFilter(d => !d.IsDeleted);
        });

        // Device
        builder.Entity<Device>(b =>
        {
            b.HasIndex(d => d.DeviceCode).IsUnique().HasFilter("[IsDeleted] = 0");
            b.Property(d => d.DeviceCode).IsRequired().HasMaxLength(50);
            b.Property(d => d.DeviceName).IsRequired().HasMaxLength(100);
            b.HasOne(d => d.Gate)
                .WithMany(g => g.Devices)
                .HasForeignKey(d => d.GateId)
                .OnDelete(DeleteBehavior.SetNull);
            b.HasQueryFilter(d => !d.IsDeleted);
        });

        // Lane
        builder.Entity<Lane>(b =>
        {
            b.Property(l => l.LaneName).IsRequired().HasMaxLength(100);
            b.Property(l => l.CameraIp).IsRequired().HasMaxLength(50);
            b.Property(l => l.ControllerIp).IsRequired().HasMaxLength(50);
            b.HasOne(l => l.Gate)
                .WithMany()
                .HasForeignKey(l => l.GateId)
                .OnDelete(DeleteBehavior.SetNull);
            b.HasQueryFilter(l => !l.IsDeleted);
        });

        // AuditLog
        builder.Entity<AuditLog>(b =>
        {
            b.HasIndex(a => a.Timestamp);
            b.HasIndex(a => a.EntityName);
        });

        // Rank
        builder.Entity<Rank>(b =>
        {
            b.Property(r => r.RankCode).IsRequired().HasMaxLength(50);
            b.Property(r => r.RankName).IsRequired().HasMaxLength(100);
            b.HasQueryFilter(r => !r.IsDeleted);
        });

        // Appointment
        builder.Entity<Appointment>(b =>
        {
            b.Property(a => a.AppointmentCode).IsRequired().HasMaxLength(50);
            b.Property(a => a.AppointmentName).IsRequired().HasMaxLength(100);
            b.HasQueryFilter(a => !a.IsDeleted);
        });

        // VisitPurpose
        builder.Entity<VisitPurpose>(b =>
        {
            b.Property(p => p.PurposeCode).IsRequired().HasMaxLength(50);
            b.Property(p => p.PurposeName).IsRequired().HasMaxLength(100);
            b.HasQueryFilter(p => !p.IsDeleted);
        });

        // SystemSetting
        builder.Entity<SystemSetting>(b =>
        {
            b.HasIndex(s => s.SettingKey).IsUnique();
        });

        // UserNotification
        builder.Entity<UserNotification>(b =>
        {
            b.HasIndex(n => n.TargetUsername);
            b.HasIndex(n => new { n.TargetUsername, n.IsRead });
            b.Property(n => n.Title).IsRequired().HasMaxLength(200);
            b.Property(n => n.Message).IsRequired().HasMaxLength(1000);
        });
    }
}
