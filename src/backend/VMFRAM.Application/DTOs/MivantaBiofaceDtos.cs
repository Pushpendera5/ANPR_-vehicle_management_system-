namespace VMFRAM.Application.DTOs;

public class MivantaEnrollRequestDto
{
    public string PersonId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string PhotoBase64 { get; set; } = string.Empty;
    public string PersonType { get; set; } = "Employee";
    public string? TerminalSn { get; set; }
    public DateTimeOffset? ValidUntil { get; set; }
}

public class MivantaDeviceStatusDto
{
    public string SerialNumber { get; set; } = string.Empty;
    public string ModelName { get; set; } = "Bioface-MSD50K";
    public string RemoteEndPoint { get; set; } = string.Empty;
    public DateTimeOffset ConnectedAt { get; set; }
    public DateTimeOffset LastPingAt { get; set; }
    public int UserCount { get; set; }
    public int FaceCapacity { get; set; } = 50000;
    public bool IsOnline { get; set; }
}

public class TriggerEnrollDto
{
    public int EnrollId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? TerminalSn { get; set; }
    public string? PersonId { get; set; }
    public string? PersonType { get; set; }
}

public class TriggerEnrollResultDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int EnrollId { get; set; }
    public string? TerminalSn { get; set; }
    public string? PhotoBase64 { get; set; }
}

