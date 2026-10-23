using Microsoft.EntityFrameworkCore;
using VMFRAM.Application.DTOs;
using VMFRAM.Domain.Enums;
using VMFRAM.Infrastructure.Data;
using VMFRAM.Infrastructure.Services;
using Xunit;

namespace VMFRAM.UnitTests;

public class VisitorTests
{
    private static VmframDbContext CreateDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<VmframDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new VmframDbContext(options);
    }

    [Fact]
    public async Task VisitorRegistration_Preset5DayPass_CalculatesValidUntilCorrectly()
    {
        using var db = CreateDbContext(Guid.NewGuid().ToString());
        var audit = new AuditService(db);
        var service = new VisitorService(db, audit);

        var start = DateTimeOffset.UtcNow;
        var dto = new CreateVisitorDto
        {
            Name = "Lt. Guest",
            IdNumber = "AADHAAR-1122-3344",
            MobileNumber = "9988776655",
            Purpose = "Official Visit",
            MeetingWithWhom = "Brigadier",
            PresetDurationDays = 5,
            PermissionValidFrom = start
        };

        var result = await service.RegisterVisitorAsync(dto, "supervisor");

        Assert.NotNull(result);
        var expectedEnd = start.AddDays(5);
        Assert.True(Math.Abs((result.PermissionValidUntil - expectedEnd).TotalSeconds) < 5);
        Assert.Equal("Pending", result.AuthorizationStatus);
    }

    [Fact]
    public async Task VisitorCheckIn_UnapprovedVisitor_ThrowsInvalidOperationException()
    {
        using var db = CreateDbContext(Guid.NewGuid().ToString());
        var audit = new AuditService(db);
        var service = new VisitorService(db, audit);

        var reg = await service.RegisterVisitorAsync(new CreateVisitorDto
        {
            Name = "Unapproved Guest",
            IdNumber = "VOTER-554433",
            MobileNumber = "9911223344",
            Purpose = "Meeting",
            MeetingWithWhom = "Col. Vikram",
            PresetDurationDays = 4,
            AutoAuthorize = false
        }, "gateop");

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CheckInVisitorAsync(new CheckInVisitorDto
        {
            VisitorId = reg.Id
        }, "gateop"));
    }

    [Fact]
    public async Task VisitorCheckIn_ApprovedVisitor_Succeeds()
    {
        using var db = CreateDbContext(Guid.NewGuid().ToString());
        var audit = new AuditService(db);
        var service = new VisitorService(db, audit);

        var reg = await service.RegisterVisitorAsync(new CreateVisitorDto
        {
            Name = "Approved Guest",
            IdNumber = "PASSPORT-Z998811",
            MobileNumber = "9922334455",
            Purpose = "Inspection",
            MeetingWithWhom = "Maj. Rohit",
            PresetDurationDays = 4,
            AutoAuthorize = false
        }, "gateop");

        // Approve visitor
        await service.ApproveVisitorAsync(reg.Id, new VisitorApprovalActionDto { Approved = true, Comments = "Clearance verified" }, "supervisor");

        var visit = await service.CheckInVisitorAsync(new CheckInVisitorDto
        {
            VisitorId = reg.Id,
            PassNumber = "PASS-TEST-100"
        }, "gateop");

        Assert.NotNull(visit);
        Assert.Equal("Inside", visit.Status);
        Assert.Equal("PASS-TEST-100", visit.PassNumber);
    }

    [Fact]
    public async Task VisitorCheckIn_AlreadyInsideVisitor_ThrowsDuplicateEntryException()
    {
        using var db = CreateDbContext(Guid.NewGuid().ToString());
        var audit = new AuditService(db);
        var service = new VisitorService(db, audit);

        var reg = await service.RegisterVisitorAsync(new CreateVisitorDto
        {
            Name = "Repeat Guest",
            IdNumber = "PAN-ZZZ1234K",
            MobileNumber = "9933445566",
            Purpose = "Delivery",
            MeetingWithWhom = "Canteen Officer",
            PresetDurationDays = 5,
            AutoAuthorize = true
        }, "supervisor");

        // First check-in
        await service.CheckInVisitorAsync(new CheckInVisitorDto { VisitorId = reg.Id }, "gateop");

        // Duplicate second check-in while already inside
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CheckInVisitorAsync(new CheckInVisitorDto
        {
            VisitorId = reg.Id
        }, "gateop"));
    }

    [Fact]
    public async Task VisitorCheckIn_ExpiredPermission_ThrowsInvalidOperationException()
    {
        using var db = CreateDbContext(Guid.NewGuid().ToString());
        var audit = new AuditService(db);
        var service = new VisitorService(db, audit);

        var reg = await service.RegisterVisitorAsync(new CreateVisitorDto
        {
            Name = "Expired Guest",
            IdNumber = "ID-EXPIRED-99",
            MobileNumber = "9944556677",
            Purpose = "Old Meeting",
            MeetingWithWhom = "Officer",
            PermissionValidFrom = DateTimeOffset.UtcNow.AddDays(-10),
            PermissionValidUntil = DateTimeOffset.UtcNow.AddDays(-2),
            AutoAuthorize = true
        }, "supervisor");

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CheckInVisitorAsync(new CheckInVisitorDto
        {
            VisitorId = reg.Id
        }, "gateop"));
    }
}
