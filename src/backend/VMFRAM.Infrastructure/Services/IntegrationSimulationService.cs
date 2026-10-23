using Microsoft.EntityFrameworkCore;
using VMFRAM.Application.DTOs;
using VMFRAM.Application.Interfaces;
using VMFRAM.Domain.Common;
using VMFRAM.Domain.Entities;
using VMFRAM.Domain.Enums;
using VMFRAM.Infrastructure.Data;
using VMFRAM.IntegrationContracts.Contracts;

namespace VMFRAM.Infrastructure.Services;

public class IntegrationSimulationService : IIntegrationSimulationService
{
    private readonly VmframDbContext _db;
    private readonly IVehicleService _vehicleService;
    private readonly IAttendanceService _attendanceService;

    public IntegrationSimulationService(
        VmframDbContext db,
        IVehicleService vehicleService,
        IAttendanceService attendanceService)
    {
        _db = db;
        _vehicleService = vehicleService;
        _attendanceService = attendanceService;
    }

    public async Task<ANPRDecisionResultContract> SimulateAnprEventAsync(ANPREventContract contract)
    {
        var normalizedPlate = System.Text.RegularExpressions.Regex.Replace(contract.PlateNumber.Trim().ToUpper(), @"[^A-Z0-9]", "");
        var vehicle = await _db.Vehicles.FirstOrDefaultAsync(v => v.VehicleNumber == normalizedPlate);

        // Resolve Camera Device and mapped Gate & Direction
        var camera = contract.DeviceId.HasValue ? await _db.Devices.FindAsync(contract.DeviceId.Value) : null;
        var gateId = contract.GateId ?? camera?.GateId;
        string gateName = "Unassigned Gate";
        if (gateId.HasValue)
        {
            var gate = await _db.Gates.FindAsync(gateId.Value);
            if (gate != null) gateName = gate.GateName;
        }

        // Determine Direction: If specified in payload use it; else read camera's configured Direction ("IN" or "OUT")
        var direction = !string.IsNullOrWhiteSpace(contract.Direction)
            ? contract.Direction.Trim().ToUpper()
            : (camera?.Direction?.ToUpper() == "OUT" ? "OUT" : "IN");

        string decision;
        string reason;
        bool triggerBarrier = false;

        if (vehicle == null)
        {
            decision = "Denied";
            reason = "Plate not registered in Vehicle Master.";
        }
        else if (vehicle.VehicleStatus == VehicleStatus.Inactive)
        {
            decision = "Denied";
            reason = $"Vehicle is Inactive. Reason: {vehicle.DeactivationReason}";
        }
        else
        {
            decision = "Authorized";
            reason = $"Valid registered vehicle. Owner: {vehicle.OwnerName} ({vehicle.OwnerOrganisation}) [{direction} Lane]";
            triggerBarrier = true;
        }

        var commandId = triggerBarrier ? Guid.NewGuid().ToString("N") : null;

        var anprLog = new ANPREvent
        {
            SourceEventId = contract.SourceEventId ?? Guid.NewGuid().ToString("N"),
            DeviceId = contract.DeviceId,
            GateId = gateId,
            PlateNumber = contract.PlateNumber,
            NormalizedPlate = normalizedPlate,
            Confidence = contract.Confidence,
            CaptureTime = contract.CaptureTime,
            ReceiptTime = IstClock.Now,
            Decision = decision == "Authorized" ? AccessDecision.Authorized : AccessDecision.Denied,
            DecisionReason = reason,
            PlateImageUrl = contract.PlateImageUrl,
            IsSimulated = false
        };

        _db.ANPREvents.Add(anprLog);

        if (triggerBarrier)
        {
            var barrierLog = new BarrierCommandLog
            {
                CommandId = commandId!,
                DeviceId = contract.DeviceId,
                GateId = gateId,
                CommandType = BarrierCommandType.Open,
                TriggerSource = $"ANPR_{direction}_Camera_Recognition",
                RequestedAt = IstClock.Now,
                AcknowledgedAt = IstClock.Now.AddMilliseconds(250),
                ExecutionStatus = "Executed",
                OutcomeMessage = $"Barrier boom raised successfully for {direction} lane.",
                IsSimulated = false
            };
            _db.BarrierCommandLogs.Add(barrierLog);
        }

        await _db.SaveChangesAsync();

        // Record movement transaction with correct IN / OUT direction
        await _vehicleService.RecordMovementAsync(new CreateVehicleMovementDto
        {
            VehicleNumber = normalizedPlate,
            GateId = gateId,
            Direction = direction,
            IsSimulated = false,
            IsManualOverride = false
        }, "ANPR_Camera");

        return new ANPRDecisionResultContract
        {
            DecisionId = anprLog.Id,
            Decision = decision,
            Reason = reason,
            VehicleNumber = normalizedPlate,
            Direction = direction,
            GateId = gateId,
            GateName = gateName,
            OwnerName = vehicle?.OwnerName,
            OwnerOrganisation = vehicle?.OwnerOrganisation,
            TriggerBarrier = triggerBarrier,
            BarrierCommandId = commandId,
            EvaluatedAt = IstClock.Now
        };
    }

    public async Task<FaceDecisionResultContract> SimulateFaceEventAsync(FaceEventContract contract)
    {
        var armyNum = contract.ArmyNumber.Trim().ToUpper();
        var employee = await _db.Employees.FirstOrDefaultAsync(e => e.ArmyNumber == armyNum);

        string decision;
        string reason;

        if (employee == null)
        {
            decision = "Denied";
            reason = $"Army Number {armyNum} not found in Employee Master.";
        }
        else if (employee.AuthorizationStatus == EmployeeAuthorizationStatus.Unauthorized)
        {
            decision = "Denied";
            reason = $"Personnel {armyNum} is marked Unauthorized.";
        }
        else
        {
            decision = "Authorized";
            reason = $"Recognized personnel: {employee.Rank} {employee.Name}";

            // Ingest into attendance
            await _attendanceService.ProcessAttendanceEventAsync(new AttendanceIngestionContract
            {
                ArmyNumber = armyNum,
                Direction = contract.Direction,
                GateId = contract.GateId,
                DeviceId = contract.DeviceId,
                ConfidenceScore = contract.Confidence,
                IsSimulated = false,
                EventTime = contract.CaptureTime
            });
        }

        var faceLog = new FaceRecognitionEvent
        {
            SourceEventId = contract.SourceEventId ?? Guid.NewGuid().ToString("N"),
            DeviceId = contract.DeviceId,
            GateId = contract.GateId,
            ArmyNumber = armyNum,
            EmployeeId = employee?.Id,
            Confidence = contract.Confidence,
            Direction = contract.Direction.ToUpper() == "OUT" ? MovementDirection.OUT : MovementDirection.IN,
            CaptureTime = contract.CaptureTime,
            ReceiptTime = IstClock.Now,
            Decision = decision == "Authorized" ? AccessDecision.Authorized : AccessDecision.Denied,
            DecisionReason = reason,
            IsSimulated = false
        };

        _db.FaceRecognitionEvents.Add(faceLog);
        await _db.SaveChangesAsync();

        return new FaceDecisionResultContract
        {
            DecisionId = faceLog.Id,
            Decision = decision,
            Reason = reason,
            ArmyNumber = armyNum,
            EmployeeName = employee?.Name,
            Rank = employee?.Rank,
            EvaluatedAt = IstClock.Now
        };
    }

    public async Task<BarrierCommandResultContract> SimulateBarrierCommandAsync(BarrierCommandContract contract)
    {
        var log = new BarrierCommandLog
        {
            CommandId = contract.CommandId,
            DeviceId = contract.DeviceId,
            GateId = contract.GateId,
            CommandType = contract.CommandType == "Close" ? BarrierCommandType.Close : BarrierCommandType.Open,
            TriggerSource = contract.TriggerSource,
            RequestedAt = contract.RequestedAt,
            AcknowledgedAt = IstClock.Now,
            ExecutionStatus = "Executed",
            OutcomeMessage = $"Command '{contract.CommandType}' processed on barrier controller.",
            IsSimulated = false
        };

        _db.BarrierCommandLogs.Add(log);
        await _db.SaveChangesAsync();

        return new BarrierCommandResultContract
        {
            CommandId = contract.CommandId,
            Success = true,
            ExecutionStatus = "Executed",
            OutcomeMessage = log.OutcomeMessage,
            AcknowledgedAt = IstClock.Now
        };
    }
}
