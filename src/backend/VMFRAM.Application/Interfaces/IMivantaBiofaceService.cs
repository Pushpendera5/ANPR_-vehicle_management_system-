using VMFRAM.Application.DTOs;

namespace VMFRAM.Application.Interfaces;

public interface IMivantaBiofaceService
{
    Task<bool> EnrollPersonAsync(MivantaEnrollRequestDto dto);
    Task<bool> DeletePersonAsync(string personId, int? enrollId = null, string? terminalSn = null);
    Task<bool> CleanAllUsersAsync(string? terminalSn = null);
    Task<bool> OpenDoorAsync(string? terminalSn = null);
    Task<TriggerEnrollResultDto> TriggerTerminalEnrollmentAsync(int enrollId, string name, string? terminalSn = null, string? personId = null, string? personType = null);
    Task<string?> GetEnrolledPhotoAsync(string personIdOrEnrollId);
    List<MivantaDeviceStatusDto> GetConnectedTerminals();
}

