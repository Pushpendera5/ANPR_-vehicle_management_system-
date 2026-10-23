using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using VMFRAM.Api.Hubs;
using VMFRAM.Application.Common;
using VMFRAM.Application.DTOs;
using VMFRAM.Application.Interfaces;
using VMFRAM.Domain.Common;
using VMFRAM.Domain.Entities;
using VMFRAM.Domain.Enums;
using VMFRAM.Infrastructure.Data;
using VMFRAM.IntegrationContracts.Contracts;

namespace VMFRAM.Api.Controllers;

[ApiController]
[Route("api/v1/integration")]
public class IntegrationController : ControllerBase
{
    private readonly IIntegrationSimulationService _simulationService;
    private readonly IMasterService _masterService;
    private readonly IHubContext<DashboardHub> _hub;
    private readonly IMivantaBiofaceService _biofaceService;
    private readonly ISemacControllerService _semacService;
    private readonly VmframDbContext _db;

    public IntegrationController(
        IIntegrationSimulationService simulationService,
        IMasterService masterService,
        IHubContext<DashboardHub> hub,
        IMivantaBiofaceService biofaceService,
        ISemacControllerService semacService,
        VmframDbContext db)
    {
        _simulationService = simulationService;
        _masterService = masterService;
        _hub = hub;
        _biofaceService = biofaceService;
        _semacService = semacService;
        _db = db;
    }

    [HttpPost("anpr-events")]
    public async Task<IActionResult> HandleAnprEvent([FromBody] ANPREventContract contract)
    {
        // ⚡ INSTANT FAST-PATH BARRIER TRIGGER (< 2ms):
        // Normalize plate and immediately check authorization in memory/fast read
        var normPlate = System.Text.RegularExpressions.Regex.Replace(contract.PlateNumber?.Trim().ToUpper() ?? "", @"[^A-Z0-9]", "");
        var isPreAuthorized = !string.IsNullOrEmpty(normPlate) && await _db.Vehicles.AsNoTracking()
            .AnyAsync(v => v.VehicleNumber == normPlate && v.VehicleStatus != VehicleStatus.Inactive);

        if (isPreAuthorized)
        {
            Lane? lane = null;
            if (!string.IsNullOrEmpty(contract.CameraIp))
            {
                lane = await _db.Lanes.AsNoTracking().FirstOrDefaultAsync(l => l.CameraIp == contract.CameraIp);
            }
            if (lane == null && contract.GateId.HasValue)
            {
                lane = await _db.Lanes.AsNoTracking().FirstOrDefaultAsync(l =>
                    l.GateId == contract.GateId.Value &&
                    (!string.IsNullOrEmpty(contract.Direction) ? l.Direction == contract.Direction : true));
            }
            if (lane == null)
            {
                lane = await _db.Lanes.AsNoTracking().FirstOrDefaultAsync(l =>
                    !string.IsNullOrEmpty(contract.Direction) && l.Direction == contract.Direction);
            }

            var ctrlIp = lane?.ControllerIp ?? "192.168.0.66";
            var relayIdx = ParseRelayIndex(lane?.RelayChannel ?? "Relay 1");
            var pulseMs = lane?.PulseDurationMs ?? 1500;

            // ⚡ Fire Relay Open Command IMMEDIATELY! Do not wait for slow SQL logging!
            _ = Task.Run(async () =>
            {
                try
                {
                    await _semacService.OpenBoomBarrierAsync(
                        normPlate,
                        ctrlIp,
                        lane?.ControllerPort ?? 2000,
                        relayIdx,
                        pulseMs,
                        $"ANPR Fast-Path [{contract.CameraIp}] Verified ({normPlate})");
                }
                catch { }
            });
        }

        // Database transactions, movements, audit logging, and SignalR broadcasts continue smoothly in parallel
        var result = await _simulationService.SimulateAnprEventAsync(contract);

        await _hub.Clients.Group("DashboardClients").SendAsync("AnprEventReceived", result);
        return Ok(ApiResponse<ANPRDecisionResultContract>.Ok(result, $"ANPR {result.Direction} event evaluated."));
    }

    [HttpPost("face-events")]
    public async Task<IActionResult> HandleFaceEvent([FromBody] FaceEventContract contract)
    {
        var result = await _simulationService.SimulateFaceEventAsync(contract);
        await _hub.Clients.Group("DashboardClients").SendAsync("FaceEventReceived", result);
        return Ok(ApiResponse<FaceDecisionResultContract>.Ok(result, "Face recognition event evaluated."));
    }

    [HttpPost("barrier-commands")]
    public async Task<IActionResult> TriggerBarrierCommand([FromBody] BarrierCommandContract contract)
    {
        var result = await _simulationService.SimulateBarrierCommandAsync(contract);

        // Resolve the actual controller device for this gate and pulse the relay
        if (string.Equals(contract.CommandType, "Open", StringComparison.OrdinalIgnoreCase))
        {
            var barrierDevice = contract.GateId.HasValue
                ? await _db.Devices.AsNoTracking().FirstOrDefaultAsync(d => d.GateId == contract.GateId.Value && d.DeviceType == DeviceType.BoomBarrierController && !d.IsDeleted)
                : await _db.Devices.AsNoTracking().FirstOrDefaultAsync(d => d.DeviceType == DeviceType.BoomBarrierController && !d.IsDeleted);

            if (barrierDevice != null)
            {
                var relayIndex = ParseRelayIndex(barrierDevice.RelayChannel);
                await _semacService.OpenBoomBarrierAsync(
                    "",
                    barrierDevice.IpAddress,
                    barrierDevice.Port,
                    relayIndex,
                    barrierDevice.PulseDurationMs,
                    $"Manual Barrier Command ({contract.CommandType}) on [{barrierDevice.DeviceCode}]");
            }
        }

        await _hub.Clients.Group("DashboardClients").SendAsync("BarrierCommandExecuted", result);
        return Ok(ApiResponse<BarrierCommandResultContract>.Ok(result, "Barrier command sent to controller."));
    }

    [HttpGet("devices")]
    public async Task<IActionResult> GetDevices()
    {
        var devices = await _masterService.GetDevicesAsync();
        return Ok(ApiResponse<List<DeviceDto>>.Ok(devices));
    }

    [HttpGet("devices/{id:guid}/health")]
    public async Task<IActionResult> GetDeviceHealth(Guid id)
    {
        var devices = await _masterService.GetDevicesAsync();
        var device = devices.FirstOrDefault(d => d.Id == id);
        if (device == null) return NotFound(ApiResponse<string>.Fail("Device not found."));

        return Ok(ApiResponse<object>.Ok(new
        {
            device.Id,
            device.DeviceCode,
            device.OnlineStatus,
            device.LastSeenAt,
            IsHealthy = device.OnlineStatus == "Online",
            device.LastError,
            device.CommunicationProtocol,
            device.IpAddress,
            device.Port
        }));
    }

    [HttpGet("devices/{id:guid}/sync-status")]
    public async Task<IActionResult> GetDeviceSyncStatus(Guid id)
    {
        var devices = await _masterService.GetDevicesAsync();
        var device = devices.FirstOrDefault(d => d.Id == id);
        if (device == null) return NotFound(ApiResponse<string>.Fail("Device not found."));

        return Ok(ApiResponse<object>.Ok(new
        {
            device.Id,
            device.DeviceCode,
            device.SyncStatus,
            device.LastSeenAt,
            device.OnlineStatus,
            device.ConfiguredStatus
        }));
    }

    // ==========================================
    // SCENARIO 2: PERSONNEL (EMPLOYEE & VISITOR)
    // MIVANTA BIOFACE-MSD50K FACE RECOGNITION
    // ==========================================
    [HttpPost("bioface/enroll")]
    public async Task<IActionResult> EnrollBiofacePerson([FromBody] MivantaEnrollRequestDto dto)
    {
        var success = await _biofaceService.EnrollPersonAsync(dto);
        return Ok(ApiResponse<bool>.Ok(success, "Person enrolled to Mivanta Bioface terminal successfully."));
    }

    [HttpGet("bioface/terminals")]
    public IActionResult GetBiofaceTerminals()
    {
        var terminals = _biofaceService.GetConnectedTerminals();
        return Ok(ApiResponse<List<MivantaDeviceStatusDto>>.Ok(terminals));
    }

    [HttpPost("bioface/opendoor")]
    public async Task<IActionResult> OpenBiofaceDoor([FromQuery] string? terminalSn)
    {
        var success = await _biofaceService.OpenDoorAsync(terminalSn);
        return Ok(ApiResponse<bool>.Ok(success, "Turnstile open pulse dispatched to terminal."));
    }

    [HttpPost("bioface/trigger-enroll")]
    public async Task<IActionResult> TriggerBiofaceEnrollment([FromBody] TriggerEnrollDto dto)
    {
        var result = await _biofaceService.TriggerTerminalEnrollmentAsync(dto.EnrollId, dto.Name, dto.TerminalSn, dto.PersonId, dto.PersonType);
        return Ok(ApiResponse<TriggerEnrollResultDto>.Ok(result, result.Message));
    }

    [HttpGet("bioface/person/{personId}/photo")]
    public async Task<IActionResult> GetPersonPhoto(string personId)
    {
        var photo = await _biofaceService.GetEnrolledPhotoAsync(personId);
        if (string.IsNullOrEmpty(photo))
        {
            return NotFound(ApiResponse<string?>.Fail("No photo enrolled for this person."));
        }
        return Ok(ApiResponse<string>.Ok(photo, "Photo retrieved"));
    }


    [HttpDelete("bioface/person/{personId}")]
    public async Task<IActionResult> DeleteBiofacePerson(string personId, [FromQuery] int? enrollId, [FromQuery] string? terminalSn)
    {
        var success = await _biofaceService.DeletePersonAsync(personId, enrollId, terminalSn);
        return Ok(ApiResponse<bool>.Ok(success, $"Person {personId} delete command dispatched to Face Machine."));
    }

    [HttpPost("bioface/clean-all")]
    public async Task<IActionResult> CleanAllBiofaceUsers([FromQuery] string? terminalSn)
    {
        var success = await _biofaceService.CleanAllUsersAsync(terminalSn);
        return Ok(ApiResponse<bool>.Ok(success, "Clean all users command dispatched to Face Machine."));
    }

    // ==========================================
    // SCENARIO 1: VEHICLES
    // SEMAC / MIVANTA MAC-D1 BOOM BARRIER CONTROLLER
    // ==========================================
    [HttpGet("barrier-controller/status")]
    public IActionResult GetBarrierControllerStatus()
    {
        var status = _semacService.GetStatus();
        return Ok(ApiResponse<SemacBarrierStatusDto>.Ok(status));
    }

    [HttpPost("barrier-controller/open")]
    public async Task<IActionResult> OpenBarrier([FromBody] SemacPulseBarrierDto dto)
    {
        var success = await _semacService.OpenBoomBarrierAsync(dto.VehicleNumber, dto.ControllerIp, dto.ControllerPort, dto.RelayIndex, dto.PulseDurationMs, dto.TriggerSource);
        return Ok(ApiResponse<bool>.Ok(success, "Boom barrier relay pulse sent to controller."));
    }

    [HttpGet("barrier-controller/logs")]
    public IActionResult GetBarrierLogs([FromQuery] int limit = 50)
    {
        var logs = _semacService.GetRecentBarrierLogs(limit);
        return Ok(ApiResponse<List<SemacBarrierLogDto>>.Ok(logs));
    }

    /// <summary>Parses relay channel string ("Relay 1", "Relay 2", etc.) into 1-based int index.</summary>
    private static int ParseRelayIndex(string? relayChannel)
    {
        if (string.IsNullOrWhiteSpace(relayChannel)) return 1;
        var parts = relayChannel.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length >= 2 && int.TryParse(parts[^1], out var idx)) return idx;
        return 1;
    }
}
