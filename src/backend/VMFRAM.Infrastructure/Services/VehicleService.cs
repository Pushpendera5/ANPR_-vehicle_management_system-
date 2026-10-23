using Microsoft.EntityFrameworkCore;
using VMFRAM.Application.Common;
using VMFRAM.Application.DTOs;
using VMFRAM.Application.Interfaces;
using VMFRAM.Domain.Common;
using VMFRAM.Domain.Entities;
using VMFRAM.Domain.Enums;
using VMFRAM.Infrastructure.Data;

namespace VMFRAM.Infrastructure.Services;

public class VehicleService : IVehicleService
{
    private readonly VmframDbContext _db;
    private readonly IAuditService _audit;

    public VehicleService(VmframDbContext db, IAuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    public async Task<PagedResult<VehicleDto>> GetVehiclesAsync(string? search, string? status, int page, int pageSize)
    {
        var query = _db.Vehicles.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpper();
            query = query.Where(v => v.VehicleNumber.Contains(term) ||
                                     v.OwnerName.Contains(term) ||
                                     v.OwnerOrganisation.Contains(term) ||
                                     v.MobileNumber.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            if (Enum.TryParse<VehicleStatus>(status, true, out var parsedStatus))
            {
                query = query.Where(v => v.VehicleStatus == parsedStatus);
            }
        }

        var total = await query.CountAsync();
        var vehicles = await query
            .OrderBy(v => v.SrNo)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var vehicleIds = vehicles.Select(v => (Guid?)v.Id).ToList();

        // Fetch latest movements for InTime and OutTime derivation (projected to avoid sorting 11 NVARCHAR(MAX) columns)
        var movements = await _db.VehicleMovements
            .AsNoTracking()
            .Where(m => vehicleIds.Contains(m.VehicleId))
            .OrderByDescending(m => m.MovementTime)
            .Select(m => new { m.VehicleId, m.Direction, m.MovementTime })
            .ToListAsync();

        var dtos = vehicles.Select(v =>
        {
            var latestIn = movements.FirstOrDefault(m => m.VehicleId == v.Id && m.Direction == MovementDirection.IN)?.MovementTime;
            var latestOut = movements.FirstOrDefault(m => m.VehicleId == v.Id && m.Direction == MovementDirection.OUT)?.MovementTime;
            var latestMovement = movements.FirstOrDefault(m => m.VehicleId == v.Id);
            var isInside = latestMovement != null && latestMovement.Direction == MovementDirection.IN;

            return new VehicleDto
            {
                Id = v.Id,
                SrNo = v.SrNo,
                VehicleNumber = v.VehicleNumber,
                OriginalVehicleNumber = v.OriginalVehicleNumber,
                OwnerOrganisation = v.OwnerOrganisation,
                OwnerName = v.OwnerName,
                MobileNumber = v.MobileNumber,
                VehicleType = v.VehicleType,
                VehicleStatus = v.VehicleStatus.ToString(),
                InTime = latestIn,
                OutTime = latestOut,
                IsInside = isInside,
                DeactivationReason = v.DeactivationReason,
                DeactivatedBy = v.DeactivatedBy,
                DeactivatedAt = v.DeactivatedAt,
                CreatedAt = v.CreatedAt
            };
        }).ToList();

        return new PagedResult<VehicleDto>(dtos, total, page, pageSize);
    }

    public async Task<VehicleDto?> GetVehicleByIdAsync(Guid id)
    {
        var v = await _db.Vehicles.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (v == null) return null;

        var latestIn = await _db.VehicleMovements
            .AsNoTracking()
            .Where(m => m.VehicleId == v.Id && m.Direction == MovementDirection.IN)
            .OrderByDescending(m => m.MovementTime)
            .Select(m => (DateTimeOffset?)m.MovementTime)
            .FirstOrDefaultAsync();

        var latestOut = await _db.VehicleMovements
            .AsNoTracking()
            .Where(m => m.VehicleId == v.Id && m.Direction == MovementDirection.OUT)
            .OrderByDescending(m => m.MovementTime)
            .Select(m => (DateTimeOffset?)m.MovementTime)
            .FirstOrDefaultAsync();

        var latestMovement = await _db.VehicleMovements
            .AsNoTracking()
            .Where(m => m.VehicleId == v.Id)
            .OrderByDescending(m => m.MovementTime)
            .FirstOrDefaultAsync();

        return new VehicleDto
        {
            Id = v.Id,
            SrNo = v.SrNo,
            VehicleNumber = v.VehicleNumber,
            OriginalVehicleNumber = v.OriginalVehicleNumber,
            OwnerOrganisation = v.OwnerOrganisation,
            OwnerName = v.OwnerName,
            MobileNumber = v.MobileNumber,
            VehicleType = v.VehicleType,
            VehicleStatus = v.VehicleStatus.ToString(),
            InTime = latestIn,
            OutTime = latestOut,
            IsInside = latestMovement != null && latestMovement.Direction == MovementDirection.IN,
            DeactivationReason = v.DeactivationReason,
            DeactivatedBy = v.DeactivatedBy,
            DeactivatedAt = v.DeactivatedAt,
            CreatedAt = v.CreatedAt
        };
    }

    public async Task<VehicleDto?> GetVehicleByNumberAsync(string vehicleNumber)
    {
        var normalized = NormalizePlate(vehicleNumber);
        var v = await _db.Vehicles.AsNoTracking().FirstOrDefaultAsync(x => x.VehicleNumber == normalized);
        if (v == null) return null;
        return await GetVehicleByIdAsync(v.Id);
    }

    public async Task<VehicleDto> RegisterVehicleAsync(CreateVehicleDto dto, string username)
    {
        var normalized = NormalizePlate(dto.VehicleNumber);
        var existing = await _db.Vehicles.FirstOrDefaultAsync(v => v.VehicleNumber == normalized);
        if (existing != null)
        {
            throw new InvalidOperationException($"Vehicle with number {normalized} already exists.");
        }

        var maxSr = await _db.Vehicles.MaxAsync(v => (int?)v.SrNo) ?? 0;

        var vehicle = new Vehicle
        {
            SrNo = maxSr + 1,
            VehicleNumber = normalized,
            OriginalVehicleNumber = dto.VehicleNumber.Trim(),
            OwnerOrganisation = dto.OwnerOrganisation.Trim(),
            OwnerName = dto.OwnerName.Trim(),
            MobileNumber = dto.MobileNumber.Trim(),
            VehicleType = dto.VehicleType.Trim(),
            VehicleStatus = VehicleStatus.Active,
            CreatedBy = username,
            CreatedAt = IstClock.Now
        };

        _db.Vehicles.Add(vehicle);
        await _db.SaveChangesAsync();

        await _audit.LogAsync(
            null, username, "REGISTER_VEHICLE", "Vehicle", vehicle.Id.ToString(),
            null, System.Text.Json.JsonSerializer.Serialize(new { vehicle.VehicleNumber, vehicle.OwnerName, vehicle.OwnerOrganisation }),
            "New vehicle registration", null);

        return (await GetVehicleByIdAsync(vehicle.Id))!;
    }

    public async Task<VehicleDto> UpdateVehicleAsync(Guid id, UpdateVehicleDto dto, string username)
    {
        var vehicle = await _db.Vehicles.FirstOrDefaultAsync(v => v.Id == id);
        if (vehicle == null) throw new KeyNotFoundException("Vehicle not found.");

        var normalized = NormalizePlate(dto.VehicleNumber);
        if (vehicle.VehicleNumber != normalized)
        {
            var conflict = await _db.Vehicles.AnyAsync(v => v.Id != id && v.VehicleNumber == normalized);
            if (conflict) throw new InvalidOperationException($"Vehicle with number {normalized} already registered.");
        }

        var oldSnapshot = System.Text.Json.JsonSerializer.Serialize(new { vehicle.VehicleNumber, vehicle.OwnerName, vehicle.OwnerOrganisation, vehicle.MobileNumber });

        vehicle.VehicleNumber = normalized;
        vehicle.OriginalVehicleNumber = dto.VehicleNumber.Trim();
        vehicle.OwnerOrganisation = dto.OwnerOrganisation.Trim();
        vehicle.OwnerName = dto.OwnerName.Trim();
        vehicle.MobileNumber = dto.MobileNumber.Trim();
        vehicle.VehicleType = dto.VehicleType.Trim();
        vehicle.UpdatedBy = username;
        vehicle.UpdatedAt = IstClock.Now;

        await _db.SaveChangesAsync();

        await _audit.LogAsync(
            null, username, "UPDATE_VEHICLE", "Vehicle", vehicle.Id.ToString(),
            oldSnapshot,
            System.Text.Json.JsonSerializer.Serialize(new { vehicle.VehicleNumber, vehicle.OwnerName, vehicle.OwnerOrganisation, vehicle.MobileNumber }),
            "Vehicle details updated", null);

        return (await GetVehicleByIdAsync(vehicle.Id))!;
    }

    public async Task<bool> ActivateVehicleAsync(Guid id, string username)
    {
        var vehicle = await _db.Vehicles.FirstOrDefaultAsync(v => v.Id == id);
        if (vehicle == null) return false;

        vehicle.VehicleStatus = VehicleStatus.Active;
        vehicle.DeactivationReason = null;
        vehicle.DeactivatedBy = null;
        vehicle.DeactivatedAt = null;
        vehicle.UpdatedBy = username;
        vehicle.UpdatedAt = IstClock.Now;

        await _db.SaveChangesAsync();

        await _audit.LogAsync(null, username, "ACTIVATE_VEHICLE", "Vehicle", vehicle.Id.ToString(), null, "Active", "Reactivated by supervisor", null);
        return true;
    }

    public async Task<bool> DeactivateVehicleAsync(Guid id, DeactivateVehicleDto dto, string username)
    {
        var vehicle = await _db.Vehicles.FirstOrDefaultAsync(v => v.Id == id);
        if (vehicle == null) return false;

        vehicle.VehicleStatus = VehicleStatus.Inactive;
        vehicle.DeactivationReason = dto.Reason;
        vehicle.DeactivatedBy = username;
        vehicle.DeactivatedAt = IstClock.Now;
        vehicle.UpdatedBy = username;
        vehicle.UpdatedAt = IstClock.Now;

        await _db.SaveChangesAsync();

        await _audit.LogAsync(null, username, "DEACTIVATE_VEHICLE", "Vehicle", vehicle.Id.ToString(), null, "Inactive", dto.Reason, null);
        return true;
    }

    public async Task<bool> ArchiveVehicleAsync(Guid id, string username)
    {
        var vehicle = await _db.Vehicles.FirstOrDefaultAsync(v => v.Id == id);
        if (vehicle == null) return false;

        vehicle.IsDeleted = true;
        vehicle.DeletedAt = IstClock.Now;
        vehicle.DeletedBy = username;

        await _db.SaveChangesAsync();

        await _audit.LogAsync(null, username, "ARCHIVE_VEHICLE", "Vehicle", vehicle.Id.ToString(), null, "Archived", "Vehicle soft-deleted/archived", null);
        return true;
    }

    public async Task<PagedResult<VehicleMovementDto>> GetVehicleMovementsAsync(
        Guid? vehicleId,
        string? search = null,
        DateTimeOffset? fromDate = null,
        DateTimeOffset? toDate = null,
        string? direction = null,
        Guid? gateId = null,
        int page = 1,
        int pageSize = 15)
    {
        var query = _db.VehicleMovements.AsNoTracking().Include(m => m.Vehicle).AsQueryable();
        if (vehicleId.HasValue)
        {
            query = query.Where(m => m.VehicleId == vehicleId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            var norm = NormalizePlate(term);
            query = query.Where(m =>
                m.VehicleNumber.Contains(term) ||
                (norm.Length > 0 && m.VehicleNumber.Contains(norm)) ||
                (m.DriverName != null && m.DriverName.Contains(term)) ||
                (m.DriverMobile != null && m.DriverMobile.Contains(term)) ||
                (m.GateName != null && m.GateName.Contains(term)) ||
                (m.Vehicle != null && (m.Vehicle.OwnerName.Contains(term) || m.Vehicle.OwnerOrganisation.Contains(term) || m.Vehicle.VehicleType.Contains(term))));
        }

        if (fromDate.HasValue)
        {
            var from = fromDate.Value.ToIst();
            query = query.Where(m => m.MovementTime >= from);
        }

        if (toDate.HasValue)
        {
            var to = toDate.Value.ToIst();
            if (to.TimeOfDay == TimeSpan.Zero)
            {
                to = to.Date.AddDays(1).AddTicks(-1);
            }
            query = query.Where(m => m.MovementTime <= to);
        }

        if (gateId.HasValue)
        {
            query = query.Where(m => m.GateId == gateId.Value);
        }

        if (!string.IsNullOrWhiteSpace(direction))
        {
            if (Enum.TryParse<MovementDirection>(direction, true, out var dir))
            {
                query = query.Where(m => m.Direction == dir);
            }
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(m => m.MovementTime)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var dtos = items.Select(m => new VehicleMovementDto
        {
            Id = m.Id,
            VehicleId = m.VehicleId,
            VehicleNumber = m.VehicleNumber,
            GateId = m.GateId,
            GateName = m.GateName,
            Direction = m.Direction.ToString(),
            MovementTime = m.MovementTime,
            DriverName = m.DriverName,
            DriverMobile = m.DriverMobile,
            Decision = m.Decision.ToString(),
            DecisionReason = m.DecisionReason,
            BarrierStatus = m.BarrierStatus,
            ConfidenceScore = m.ConfidenceScore,
            PlateImageUrl = m.PlateImageUrl,
            IsSimulated = m.IsSimulated,
            RecordedBy = m.RecordedBy,
            OwnerName = m.Vehicle?.OwnerName ?? "—",
            OwnerOrganisation = m.Vehicle?.OwnerOrganisation ?? "—",
            VehicleType = m.Vehicle?.VehicleType ?? "—"
        }).ToList();

        return new PagedResult<VehicleMovementDto>(dtos, total, page, pageSize);
    }

    public async Task<VehicleMovementDto> RecordMovementAsync(CreateVehicleMovementDto dto, string username)
    {
        var normalized = NormalizePlate(dto.VehicleNumber);
        var vehicle = await _db.Vehicles.FirstOrDefaultAsync(v => v.VehicleNumber == normalized);

        var dir = dto.Direction.ToUpper() == "OUT" ? MovementDirection.OUT : MovementDirection.IN;

        // Validation rule: Inactive vehicle cannot receive entry authorization
        AccessDecision decision;
        string decisionReason;
        string barrierStatus = "Closed";

        if (vehicle == null)
        {
            if (dto.IsManualOverride)
            {
                decision = AccessDecision.ManualOverride;
                decisionReason = $"Unregistered vehicle authorized via manual override. Reason: {dto.OverrideReason}";
                barrierStatus = "Opened";
            }
            else
            {
                decision = AccessDecision.Denied;
                decisionReason = "Unregistered vehicle plate.";
            }
        }
        else if (vehicle.VehicleStatus == VehicleStatus.Inactive)
        {
            if (dto.IsManualOverride)
            {
                decision = AccessDecision.ManualOverride;
                decisionReason = $"Inactive vehicle authorized via manual supervisor override. Reason: {dto.OverrideReason}";
                barrierStatus = "Opened";
            }
            else
            {
                decision = AccessDecision.Denied;
                decisionReason = $"Vehicle is Inactive. Reason: {vehicle.DeactivationReason}";
            }
        }
        else
        {
            decision = AccessDecision.Authorized;
            decisionReason = "Registered active vehicle.";
            barrierStatus = "Opened";
        }

        string gateName = "Unassigned Gate";
        if (dto.GateId.HasValue)
        {
            var gate = await _db.Gates.FindAsync(dto.GateId.Value);
            if (gate != null) gateName = gate.GateName;
        }

        var movement = new VehicleMovement
        {
            VehicleId = vehicle?.Id,
            VehicleNumber = normalized,
            GateId = dto.GateId,
            GateName = gateName,
            Direction = dir,
            MovementTime = IstClock.Now,
            DriverName = dto.DriverName,
            DriverMobile = dto.DriverMobile,
            Decision = decision,
            DecisionReason = decisionReason,
            BarrierStatus = barrierStatus,
            IsSimulated = dto.IsSimulated,
            RecordedBy = username,
            ConfidenceScore = dto.IsSimulated ? 0.98 : 1.0
        };

        _db.VehicleMovements.Add(movement);
        await _db.SaveChangesAsync();

        if (decision == AccessDecision.ManualOverride)
        {
            await _audit.LogAsync(null, username, "MANUAL_OVERRIDE", "VehicleMovement", movement.Id.ToString(), null, null, dto.OverrideReason, null);
        }

        return new VehicleMovementDto
        {
            Id = movement.Id,
            VehicleId = movement.VehicleId,
            VehicleNumber = movement.VehicleNumber,
            GateId = movement.GateId,
            GateName = movement.GateName,
            Direction = movement.Direction.ToString(),
            MovementTime = movement.MovementTime,
            DriverName = movement.DriverName,
            DriverMobile = movement.DriverMobile,
            Decision = movement.Decision.ToString(),
            DecisionReason = movement.DecisionReason,
            BarrierStatus = movement.BarrierStatus,
            IsSimulated = movement.IsSimulated,
            RecordedBy = movement.RecordedBy
        };
    }

    private static string NormalizePlate(string plate)
    {
        if (string.IsNullOrWhiteSpace(plate)) return string.Empty;
        return System.Text.RegularExpressions.Regex.Replace(plate.Trim().ToUpper(), @"[^A-Z0-9]", "");
    }
}
