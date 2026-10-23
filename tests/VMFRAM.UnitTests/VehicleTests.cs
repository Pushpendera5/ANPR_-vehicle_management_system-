using Microsoft.EntityFrameworkCore;
using VMFRAM.Application.DTOs;
using VMFRAM.Domain.Enums;
using VMFRAM.Infrastructure.Data;
using VMFRAM.Infrastructure.Services;
using Xunit;

namespace VMFRAM.UnitTests;

public class VehicleTests
{
    private static VmframDbContext CreateDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<VmframDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new VmframDbContext(options);
    }

    [Fact]
    public async Task VehicleRegistration_ValidPlate_Succeeds()
    {
        using var db = CreateDbContext(Guid.NewGuid().ToString());
        var audit = new AuditService(db);
        var service = new VehicleService(db, audit);

        var dto = new CreateVehicleDto
        {
            VehicleNumber = "DL01AB9999",
            OwnerName = "Col. Test Malhotra",
            OwnerOrganisation = "Army Base Signals",
            MobileNumber = "9800000000",
            VehicleType = "Staff Car"
        };

        var result = await service.RegisterVehicleAsync(dto, "test_admin");

        Assert.NotNull(result);
        Assert.Equal("DL01AB9999", result.VehicleNumber);
        Assert.Equal("Active", result.VehicleStatus);
        Assert.Equal(1, result.SrNo);
    }

    [Fact]
    public async Task VehicleRegistration_DuplicatePlate_ThrowsInvalidOperationException()
    {
        using var db = CreateDbContext(Guid.NewGuid().ToString());
        var audit = new AuditService(db);
        var service = new VehicleService(db, audit);

        var dto = new CreateVehicleDto
        {
            VehicleNumber = "HR26BC1234",
            OwnerName = "Officer One",
            OwnerOrganisation = "Corps",
            MobileNumber = "9811111111",
            VehicleType = "Jeep"
        };

        await service.RegisterVehicleAsync(dto, "test_admin");

        // Attempt registering identical normalized plate with different spacing
        var duplicateDto = new CreateVehicleDto
        {
            VehicleNumber = "HR 26 BC 1234",
            OwnerName = "Officer Two",
            OwnerOrganisation = "HQ",
            MobileNumber = "9822222222",
            VehicleType = "Truck"
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.RegisterVehicleAsync(duplicateDto, "test_admin"));
    }

    [Fact]
    public async Task DeactivateVehicle_WithReason_AuditsAndSetsInactive()
    {
        using var db = CreateDbContext(Guid.NewGuid().ToString());
        var audit = new AuditService(db);
        var service = new VehicleService(db, audit);

        var reg = await service.RegisterVehicleAsync(new CreateVehicleDto
        {
            VehicleNumber = "UP16XY5555",
            OwnerName = "Vendor Rep",
            OwnerOrganisation = "Supply Corp",
            MobileNumber = "9900000000"
        }, "admin");

        var success = await service.DeactivateVehicleAsync(reg.Id, new DeactivateVehicleDto { Reason = "Security clearance revoked" }, "supervisor");

        Assert.True(success);
        var updated = await service.GetVehicleByIdAsync(reg.Id);
        Assert.Equal("Inactive", updated!.VehicleStatus);
        Assert.Equal("Security clearance revoked", updated.DeactivationReason);
        Assert.Equal("supervisor", updated.DeactivatedBy);
    }

    [Fact]
    public async Task VehicleMovement_InactiveVehicle_AccessDenied()
    {
        using var db = CreateDbContext(Guid.NewGuid().ToString());
        var audit = new AuditService(db);
        var service = new VehicleService(db, audit);

        var reg = await service.RegisterVehicleAsync(new CreateVehicleDto
        {
            VehicleNumber = "DL04ZZ8888",
            OwnerName = "Driver Denied",
            OwnerOrganisation = "MES",
            MobileNumber = "9833333333"
        }, "admin");

        await service.DeactivateVehicleAsync(reg.Id, new DeactivateVehicleDto { Reason = "Pass expired" }, "supervisor");

        var movement = await service.RecordMovementAsync(new CreateVehicleMovementDto
        {
            VehicleNumber = "DL04ZZ8888",
            Direction = "IN"
        }, "gateop");

        Assert.Equal("Denied", movement.Decision);
        Assert.Equal("Closed", movement.BarrierStatus);
        Assert.Contains("Inactive", movement.DecisionReason);
    }
}
