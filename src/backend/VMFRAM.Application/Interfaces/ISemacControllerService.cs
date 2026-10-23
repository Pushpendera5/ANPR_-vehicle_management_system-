using VMFRAM.Application.DTOs;

namespace VMFRAM.Application.Interfaces;

/// <summary>
/// Hardware interface for SEMAC / Mivanta MAC-D1 Boom Barrier Controller.
/// Relay wires to Boom Barrier push button / open inputs, triggered when ANPR camera verifies vehicle.
/// </summary>
public interface ISemacControllerService
{
    SemacBarrierStatusDto GetStatus();
    Task<bool> OpenBoomBarrierAsync(string vehicleNumber = "", string? controllerIp = null, int controllerPort = 2000, int relayIndex = 1, int? pulseDurationMs = null, string triggerSource = "ANPR Camera Plate Recognition");
    List<SemacBarrierLogDto> GetRecentBarrierLogs(int limit = 50);
}
