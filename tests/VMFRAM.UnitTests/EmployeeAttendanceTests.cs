using Microsoft.EntityFrameworkCore;
using VMFRAM.Application.DTOs;
using VMFRAM.Domain.Common;
using VMFRAM.Domain.Entities;
using VMFRAM.Domain.Enums;
using VMFRAM.Infrastructure.Data;
using VMFRAM.Infrastructure.Services;
using VMFRAM.IntegrationContracts.Contracts;
using Xunit;

namespace VMFRAM.UnitTests;

public class EmployeeAttendanceTests
{
    private static VmframDbContext CreateDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<VmframDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new VmframDbContext(options);
    }

    [Fact]
    public async Task EmployeeRegistration_DuplicateArmyNumber_ThrowsInvalidOperationException()
    {
        using var db = CreateDbContext(Guid.NewGuid().ToString());
        var audit = new AuditService(db);
        var empService = new EmployeeService(db, audit);

        await empService.RegisterEmployeeAsync(new CreateEmployeeDto
        {
            ArmyNumber = "IC-12345A",
            Rank = "Major",
            Name = "Ajay Sharma",
            UnitBranch = "Signals",
            Appointment = "2IC",
            MobileNumber = "9812345678"
        }, "admin");

        // Duplicate registration
        await Assert.ThrowsAsync<InvalidOperationException>(() => empService.RegisterEmployeeAsync(new CreateEmployeeDto
        {
            ArmyNumber = "IC-12345A",
            Rank = "Captain",
            Name = "Other Officer",
            UnitBranch = "EME",
            Appointment = "Staff Officer",
            MobileNumber = "9899999999"
        }, "admin"));
    }

    [Fact]
    public async Task AttendanceEvent_SingleIn_CreatesSessionWithFirstIn()
    {
        using var db = CreateDbContext(Guid.NewGuid().ToString());
        var audit = new AuditService(db);
        var empService = new EmployeeService(db, audit);
        var attService = new AttendanceService(db, audit);

        var emp = await empService.RegisterEmployeeAsync(new CreateEmployeeDto
        {
            ArmyNumber = "IC-99887B",
            Rank = "Colonel",
            Name = "Bikramjit Singh",
            UnitBranch = "Artillery",
            Appointment = "CO",
            MobileNumber = "9822221111"
        }, "admin");

        var now = DateTimeOffset.UtcNow;
        var evt = await attService.ProcessAttendanceEventAsync(new AttendanceIngestionContract
        {
            ArmyNumber = "IC-99887B",
            Direction = "IN",
            EventTime = now,
            IsSimulated = true
        });

        Assert.NotNull(evt);
        Assert.Equal("IN", evt.Direction);

        var sessions = await attService.GetAttendanceSessionsAsync(now.UtcDateTime.Date, null, 1, 10);
        Assert.Single(sessions.Items);
        Assert.Equal(now, sessions.Items[0].FirstInTime);
        Assert.Null(sessions.Items[0].LastOutTime);
    }

    [Fact]
    public async Task AttendanceEvent_RepeatedReadWithin15Seconds_DeduplicatesEvent()
    {
        using var db = CreateDbContext(Guid.NewGuid().ToString());
        var audit = new AuditService(db);
        var empService = new EmployeeService(db, audit);
        var attService = new AttendanceService(db, audit);

        await empService.RegisterEmployeeAsync(new CreateEmployeeDto
        {
            ArmyNumber = "JC-77665C",
            Rank = "Subedar",
            Name = "Charan Singh",
            UnitBranch = "Infantry",
            Appointment = "JCO",
            MobileNumber = "9833332222"
        }, "admin");

        var time1 = DateTimeOffset.UtcNow;
        var time2 = time1.AddSeconds(5); // 5 seconds later (within 15s window)

        await attService.ProcessAttendanceEventAsync(new AttendanceIngestionContract
        {
            ArmyNumber = "JC-77665C",
            Direction = "IN",
            EventTime = time1
        });

        await attService.ProcessAttendanceEventAsync(new AttendanceIngestionContract
        {
            ArmyNumber = "JC-77665C",
            Direction = "IN",
            EventTime = time2
        });

        var count = await db.AttendanceEvents.CountAsync(e => e.ArmyNumber == "JC-77665C");
        Assert.Equal(1, count); // Duplicate was skipped
    }

    [Fact]
    public async Task AttendanceEvent_InAndOut_CalculatesHoursWorked()
    {
        using var db = CreateDbContext(Guid.NewGuid().ToString());
        var audit = new AuditService(db);
        var empService = new EmployeeService(db, audit);
        var attService = new AttendanceService(db, audit);

        await empService.RegisterEmployeeAsync(new CreateEmployeeDto
        {
            ArmyNumber = "IC-55443D",
            Rank = "Captain",
            Name = "Devendra Joshi",
            UnitBranch = "Signals",
            Appointment = "Signals Officer",
            MobileNumber = "9844443333"
        }, "admin");

        var inTime = DateTimeOffset.UtcNow.AddHours(-8);
        var outTime = DateTimeOffset.UtcNow;

        await attService.ProcessAttendanceEventAsync(new AttendanceIngestionContract
        {
            ArmyNumber = "IC-55443D",
            Direction = "IN",
            EventTime = inTime
        });

        await attService.ProcessAttendanceEventAsync(new AttendanceIngestionContract
        {
            ArmyNumber = "IC-55443D",
            Direction = "OUT",
            EventTime = outTime
        });

        var sessions = await attService.GetAttendanceSessionsAsync(inTime.ToIst().Date, null, 1, 10);
        var session = sessions.Items.First(s => s.ArmyNumber == "IC-55443D");

        Assert.Equal(inTime, session.FirstInTime);
        Assert.Equal(outTime, session.LastOutTime);
        Assert.True(session.TotalHoursWorked >= 7.9);
    }
}
