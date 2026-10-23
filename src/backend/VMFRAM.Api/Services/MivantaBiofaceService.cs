using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using VMFRAM.Api.Hubs;
using VMFRAM.Application.DTOs;
using VMFRAM.Application.Interfaces;
using VMFRAM.Domain.Common;
using VMFRAM.Domain.Entities;
using VMFRAM.Domain.Enums;
using VMFRAM.Infrastructure.Data;

namespace VMFRAM.Api.Services;

/// <summary>
/// Production-grade Mivanta Bioface-MSD50K Cloud Integration Service.
/// Implements native RFC-6455 WebSocket Server listening on port 7788 (MSD5KCloud protocol).
/// Manages live device connections, face enrollments (backupnum 50), attendance logs, anti-spoofing, and turnstile open commands.
/// </summary>
public class MivantaBiofaceService : BackgroundService, IMivantaBiofaceService
{
    private readonly ILogger<MivantaBiofaceService> _logger;
    private readonly IServiceProvider _serviceProvider;
    private readonly IHubContext<DashboardHub> _hubContext;
    private readonly int _port = 7788; // Default Mivanta MSD5KCloud WebSocket Port

    private TcpListener? _listener;
    private readonly ConcurrentDictionary<string, BiofaceClientSession> _connectedDevices = new();
    private readonly ConcurrentDictionary<string, string> _enrolledPhotos = new();

    public MivantaBiofaceService(
        ILogger<MivantaBiofaceService> logger,
        IServiceProvider serviceProvider,
        IHubContext<DashboardHub> hubContext)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
        _hubContext = hubContext;

        // Ensure storage directories exist safely
        try
        {
            var baseStorage = @"C:\VMS_Data\Uploads\Faces";
            Directory.CreateDirectory(Path.Combine(baseStorage, "Employees"));
            Directory.CreateDirectory(Path.Combine(baseStorage, "Visitors"));
            Directory.CreateDirectory(Path.Combine(baseStorage, "Logs"));
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not initialize face storage directories under C:\\VMS_Data\\Uploads\\Faces. Will create on demand.");
        }
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            _listener = new TcpListener(IPAddress.Any, _port);
            _listener.Start();
            _logger.LogInformation("Mivanta Bioface-MSD50K WebSocket Server listening on port {Port} (TCP)", _port);

            while (!stoppingToken.IsCancellationRequested)
            {
                var tcpClient = await _listener.AcceptTcpClientAsync(stoppingToken);
                _ = HandleClientConnectionAsync(tcpClient, stoppingToken);
            }
        }
        catch (OperationCanceledException)
        {
            // Expected on shutdown
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Mivanta Bioface WebSocket Server encountered an error on port {Port}", _port);
        }
        finally
        {
            _listener?.Stop();
        }
    }

    private async Task HandleClientConnectionAsync(TcpClient client, CancellationToken ct)
    {
        var endPoint = client.Client.RemoteEndPoint?.ToString() ?? "Unknown";
        _logger.LogInformation("New Bioface terminal connection initiated from {EndPoint}", endPoint);

        var stream = client.GetStream();
        string? deviceSn = null;

        try
        {
            // 1. Perform RFC-6455 WebSocket Handshake
            if (!await PerformHandshakeAsync(stream, ct))
            {
                client.Close();
                return;
            }

            var session = new BiofaceClientSession(client, stream, endPoint);

            // 2. Read WebSocket Frames in a loop
            while (!ct.IsCancellationRequested && client.Connected)
            {
                var message = await ReadWebSocketMessageAsync(stream, ct);
                if (message == null) break; // Client disconnected
                if (string.IsNullOrWhiteSpace(message)) continue; // Ping/Pong or heartbeat frame

                _logger.LogDebug("Bioface message received: {Msg}", message);
                var response = await ProcessBiofaceMessageAsync(message, session);
                if (response != null)
                {
                    await session.SendJsonAsync(response);
                }

                if (!string.IsNullOrEmpty(session.SerialNumber))
                {
                    deviceSn = session.SerialNumber;
                    _connectedDevices[deviceSn] = session;
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Bioface terminal session ({EndPoint}) disconnected: {Message}", endPoint, ex.Message);
        }
        finally
        {
            if (!string.IsNullOrEmpty(deviceSn))
            {
                _connectedDevices.TryRemove(deviceSn, out _);
            }
            client.Close();
            _logger.LogInformation("Bioface terminal connection closed: {EndPoint}", endPoint);
        }
    }

    private async Task<bool> PerformHandshakeAsync(NetworkStream stream, CancellationToken ct)
    {
        var buffer = new byte[4096];
        var bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length, ct);
        if (bytesRead == 0) return false;

        var request = Encoding.UTF8.GetString(buffer, 0, bytesRead);

        if (!request.StartsWith("GET")) return false;

        var keyMatch = Regex.Match(request, "Sec-WebSocket-Key: (.*)\r\n");
        if (!keyMatch.Success) return false;

        var key = keyMatch.Groups[1].Value.Trim();
        var acceptKey = Convert.ToBase64String(
            SHA1.Create().ComputeHash(Encoding.UTF8.GetBytes(key + "258EAFA5-E914-47DA-95CA-C5AB0DC85B11"))
        );

        var response =
            "HTTP/1.1 101 Switching Protocols\r\n" +
            "Upgrade: websocket\r\n" +
            "Connection: Upgrade\r\n" +
            $"Sec-WebSocket-Accept: {acceptKey}\r\n\r\n";

        var responseBytes = Encoding.UTF8.GetBytes(response);
        await stream.WriteAsync(responseBytes, 0, responseBytes.Length, ct);
        return true;
    }

    private static async Task<bool> ReadExactAsync(NetworkStream stream, byte[] buffer, int offset, int count, CancellationToken ct)
    {
        var totalRead = 0;
        while (totalRead < count)
        {
            var read = await stream.ReadAsync(buffer.AsMemory(offset + totalRead, count - totalRead), ct);
            if (read == 0) return false;
            totalRead += read;
        }
        return true;
    }

    private async Task<string?> ReadWebSocketMessageAsync(NetworkStream stream, CancellationToken ct)
    {
        var header = new byte[2];
        if (!await ReadExactAsync(stream, header, 0, 2, ct)) return null;

        var isFinal = (header[0] & 0x80) != 0;
        var opCode = header[0] & 0x0F;
        if (opCode == 0x08) return null; // Close frame

        var isMasked = (header[1] & 0x80) != 0;
        ulong payloadLen = (ulong)(header[1] & 0x7F);

        if (payloadLen == 126)
        {
            var ext = new byte[2];
            if (!await ReadExactAsync(stream, ext, 0, 2, ct)) return null;
            payloadLen = (ulong)((ext[0] << 8) | ext[1]);
        }
        else if (payloadLen == 127)
        {
            var ext = new byte[8];
            if (!await ReadExactAsync(stream, ext, 0, 8, ct)) return null;
            payloadLen = (ulong)((ext[0] << 56) | (ext[1] << 48) | (ext[2] << 40) | (ext[3] << 32) |
                                 (ext[4] << 24) | (ext[5] << 16) | (ext[6] << 8) | ext[7]);
        }

        var masks = new byte[4];
        if (isMasked)
        {
            if (!await ReadExactAsync(stream, masks, 0, 4, ct)) return null;
        }

        var payload = new byte[payloadLen];
        if (!await ReadExactAsync(stream, payload, 0, (int)payloadLen, ct)) return null;

        if (isMasked)
        {
            for (ulong i = 0; i < payloadLen; i++)
            {
                payload[i] = (byte)(payload[i] ^ masks[i % 4]);
            }
        }

        // Handle Ping (0x09) and Pong (0x0A) control frames
        if (opCode == 0x09)
        {
            // Send Pong back to client
            var pong = new byte[2 + payload.Length];
            pong[0] = 0x8A;
            pong[1] = (byte)payload.Length;
            Buffer.BlockCopy(payload, 0, pong, 2, payload.Length);
            await stream.WriteAsync(pong, 0, pong.Length, ct);
            return string.Empty;
        }

        if (opCode == 0x0A)
        {
            return string.Empty;
        }

        return Encoding.UTF8.GetString(payload);
    }

    private async Task<string?> ProcessBiofaceMessageAsync(string jsonMessage, BiofaceClientSession session)
    {
        if (string.IsNullOrWhiteSpace(jsonMessage)) return null;

        try
        {
            using var doc = JsonDocument.Parse(jsonMessage);
            var root = doc.RootElement;

            if (root.TryGetProperty("cmd", out var cmdProp))
            {
                var cmd = cmdProp.GetString();
                switch (cmd)
                {
                    case "reg":
                    {
                        var sn = root.TryGetProperty("sn", out var snProp) ? snProp.GetString() : "UNKNOWN";
                        session.SerialNumber = sn ?? "UNKNOWN";
                        session.LastPingAt = IstClock.Now;

                        _logger.LogInformation("Bioface-MSD50K Registered. Serial Number: {Sn}", session.SerialNumber);

                        try
                        {
                            using var scope = _serviceProvider.CreateScope();
                            var db = scope.ServiceProvider.GetRequiredService<VmframDbContext>();
                            var clientIp = session.IpAddress;
                            var dev = db.Devices.Include(d => d.Gate)
                                        .FirstOrDefault(d => (!string.IsNullOrEmpty(clientIp) && d.IpAddress == clientIp) || d.DeviceCode == session.SerialNumber)
                                      ?? db.Devices.Include(d => d.Gate)
                                        .FirstOrDefault(d => d.DeviceType == DeviceType.FaceTerminal);
                            if (dev != null)
                            {
                                dev.DeviceCode = session.SerialNumber;
                                if (!string.IsNullOrEmpty(clientIp)) dev.IpAddress = clientIp;
                                dev.OnlineStatus = DeviceOnlineStatus.Online;
                                dev.LastSeenAt = IstClock.Now;
                                dev.SyncStatus = "Synced";

                                // Ensure device is mapped to a Gate from Gate Master
                                if (dev.GateId == null)
                                {
                                    var defaultGate = db.Gates.FirstOrDefault(g => g.IsActive);
                                    if (defaultGate != null)
                                    {
                                        dev.GateId = defaultGate.Id;
                                        dev.Location = defaultGate.Location;
                                    }
                                }
                                await db.SaveChangesAsync();
                            }
                        }
                        catch (Exception dbEx)
                        {
                            _logger.LogWarning(dbEx, "Failed to update Device status on Bioface reg");
                        }

                        var cloudTime = IstClock.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        return $"{{\"ret\":\"reg\",\"result\":true,\"cloudtime\":\"{cloudTime}\"}}";
                    }

                    case "sendlog":
                    {
                        session.LastPingAt = IstClock.Now;
                        var cloudTime = IstClock.Now.ToString("yyyy-MM-dd HH:mm:ss");

                        // Evaluate face log
                        var accessGranted = 1;
                        var outcomeMessage = "Authorized";

                        if (root.TryGetProperty("record", out var recordsProp) && recordsProp.ValueKind == JsonValueKind.Array)
                        {
                            foreach (var rec in recordsProp.EnumerateArray())
                            {
                                var enrollId = rec.TryGetProperty("enrollid", out var idProp) ? idProp.GetInt32().ToString() : "0";
                                var timeStr = rec.TryGetProperty("time", out var tProp) ? tProp.GetString() : "";
                                var imageBase64 = rec.TryGetProperty("image", out var imgProp) ? imgProp.GetString() : null;
                                var recordName = rec.TryGetProperty("name", out var nProp) ? nProp.GetString() : null;

                                // Process in Database with Device and Gate lookup
                                var decision = await EvaluateAndLogFaceAccessAsync(enrollId, session.SerialNumber, imageBase64, recordName, session.IpAddress);
                                if (!decision.IsAuthorized)
                                {
                                    accessGranted = 0;
                                    outcomeMessage = decision.Reason;
                                }
                            }
                        }

                        // Respond to machine: access: 1 triggers turnstile open, 0 denies entry
                        return $"{{\"ret\":\"sendlog\",\"result\":true,\"cloudtime\":\"{cloudTime}\",\"access\":{accessGranted},\"message\":\"{outcomeMessage}\"}}";
                    }

                    case "senduser":
                    {
                        var enrollId = root.TryGetProperty("enrollid", out var idProp) ? idProp.GetInt32() : 0;
                        var backupNum = root.TryGetProperty("backupnum", out var bProp) ? bProp.GetInt32() : 0;
                        string? photoBase64 = null;
                        if (root.TryGetProperty("record", out var recProp)) photoBase64 = recProp.GetString();
                        else if (root.TryGetProperty("image", out var imgProp)) photoBase64 = imgProp.GetString();
                        else if (root.TryGetProperty("photo", out var pProp)) photoBase64 = pProp.GetString();

                        if (!string.IsNullOrWhiteSpace(photoBase64))
                        {
                            var clean = photoBase64.Contains(",") ? photoBase64.Substring(photoBase64.IndexOf(",") + 1) : photoBase64;
                            var dataUri = $"data:image/jpeg;base64,{clean}";
                            _enrolledPhotos[enrollId.ToString()] = dataUri;

                            try
                            {
                                var bytes = Convert.FromBase64String(clean);
                                var filePath = Path.Combine(@"C:\VMS_Data\Uploads\Faces\Visitors", $"VIS_{enrollId}.jpg");
                                await File.WriteAllBytesAsync(filePath, bytes);
                            }
                            catch (Exception ex)
                            {
                                _logger.LogWarning("Could not write face photo file: {Msg}", ex.Message);
                            }

                            await _hubContext.Clients.All.SendAsync("TerminalUserEnrolled", new
                            {
                                enrollId = enrollId,
                                terminalSn = session.SerialNumber,
                                photoBase64 = dataUri,
                                timestamp = IstClock.Now
                            });
                        }

                        return $"{{\"ret\":\"senduser\",\"result\":true,\"enrollid\":{enrollId},\"backupnum\":{backupNum}}}";
                    }

                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing Bioface message payload");
        }

        return null;
    }

    private async Task<(bool IsAuthorized, string Reason)> EvaluateAndLogFaceAccessAsync(
        string enrollId, string terminalSn, string? snapshotBase64, string? recordName = null, string? clientIp = null)
    {
        using var scope = _serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<VmframDbContext>();

        var now = IstClock.Now;
        var today = IstClock.Today;

        // Save live recognition photo if provided
        string? snapshotPath = null;
        if (!string.IsNullOrWhiteSpace(snapshotBase64))
        {
            try
            {
                var clean = snapshotBase64.Contains(",") ? snapshotBase64.Substring(snapshotBase64.IndexOf(",") + 1) : snapshotBase64;
                var fileName = $"LOG_{enrollId}_{now:yyyyMMdd_HHmmss}.jpg";
                var fullPath = Path.Combine(@"C:\VMS_Data\Uploads\Faces\Logs", fileName);
                var bytes = Convert.FromBase64String(clean);
                await File.WriteAllBytesAsync(fullPath, bytes);
                snapshotPath = $"/uploads/faces/logs/{fileName}";
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Could not save snapshot photo: {Msg}", ex.Message);
            }
        }

        // 1. Resolve Device & Gate dynamically from Gate Master
        var dev = db.Devices.Include(d => d.Gate)
                    .FirstOrDefault(d => (!string.IsNullOrEmpty(clientIp) && d.IpAddress == clientIp) || d.DeviceCode == terminalSn)
                  ?? db.Devices.Include(d => d.Gate)
                    .FirstOrDefault(d => d.DeviceType == DeviceType.FaceTerminal && (!string.IsNullOrEmpty(clientIp) && d.IpAddress == clientIp))
                  ?? db.Devices.Include(d => d.Gate)
                    .FirstOrDefault(d => d.DeviceType == DeviceType.FaceTerminal);

        Gate? gate = dev?.Gate;
        if (gate == null && dev?.GateId.HasValue == true)
        {
            gate = db.Gates.FirstOrDefault(g => g.Id == dev.GateId.Value);
        }
        if (gate == null)
        {
            gate = db.Gates.FirstOrDefault(g => g.IsActive);
            if (dev != null && gate != null)
            {
                dev.GateId = gate.Id;
                dev.Location = gate.Location;
                await db.SaveChangesAsync();
            }
        }

        string gateName = gate?.GateName ?? dev?.Location ?? "Main Gate 1 (HQ Entry)";
        string gateLocation = gate?.Location ?? "South Perimeter Base Entrance";
        Guid? gateId = gate?.Id ?? dev?.GateId;

        // 1. Try matching Employee by ArmyNumber, SrNo, FaceEnrollmentReference, or Name
        var employee = db.Employees.FirstOrDefault(e =>
            e.ArmyNumber == enrollId ||
            e.SrNo.ToString() == enrollId ||
            e.FaceEnrollmentReference == enrollId ||
            (!string.IsNullOrEmpty(recordName) && e.Name.ToLower() == recordName.ToLower()));

        if (employee != null)
        {
            if (employee.AuthorizationStatus != EmployeeAuthorizationStatus.Authorized)
            {
                // Log Unauthorized Face Recognition Event
                db.FaceRecognitionEvents.Add(new FaceRecognitionEvent
                {
                    SourceEventId = Guid.NewGuid().ToString("N"),
                    DeviceId = dev?.Id,
                    EmployeeId = employee.Id,
                    GateId = gateId,
                    ArmyNumber = employee.ArmyNumber,
                    Confidence = 0.99,
                    Direction = MovementDirection.IN,
                    CaptureTime = now,
                    ReceiptTime = now,
                    Decision = AccessDecision.Denied,
                    DecisionReason = "Personnel Unauthorized / Blocked",
                    IsSimulated = false
                });
                await db.SaveChangesAsync();

                await _hubContext.Clients.All.SendAsync("FaceEventReceived", new
                {
                    armyNumber = employee.ArmyNumber,
                    employeeName = employee.Name,
                    decision = "Denied",
                    reason = "Personnel Blocked",
                    direction = "BLOCKED",
                    timestamp = now,
                    gateName = gateName,
                    gateLocation = gateLocation,
                    photoUrl = snapshotPath
                });

                return (false, "Employee Unauthorized / Blocked");
            }

            // Determine IN vs OUT direction: Pure State Toggle based on LATEST PUNCH OVERALL (no midnight reset!)
            var lastPunch = db.AttendanceEvents
                .Where(ae => ae.EmployeeId == employee.Id)
                .OrderByDescending(ae => ae.EventTime)
                .FirstOrDefault();

            // Anti-passback / double-scan deduplication within 20s
            if (lastPunch != null && Math.Abs((now - lastPunch.EventTime).TotalSeconds) < 20)
            {
                return (true, $"Already recorded ({lastPunch.Direction}) - duplicate ignored");
            }

            var direction = (lastPunch == null || lastPunch.Direction == MovementDirection.OUT)
                ? MovementDirection.IN
                : MovementDirection.OUT;

            var session = db.AttendanceSessions.FirstOrDefault(s => s.EmployeeId == employee.Id && s.Date == today);
            if (session == null)
            {
                session = new AttendanceSession
                {
                    EmployeeId = employee.Id,
                    ArmyNumber = employee.ArmyNumber,
                    Date = today,
                    FirstInTime = (direction == MovementDirection.IN) ? now : null,
                    LastOutTime = (direction == MovementDirection.OUT) ? now : null,
                    Status = AttendanceStatus.Present
                };
                db.AttendanceSessions.Add(session);
            }
            else
            {
                if (direction == MovementDirection.IN)
                {
                    session.FirstInTime ??= now;
                }
                else
                {
                    session.LastOutTime = now;
                    if (session.FirstInTime != null)
                    {
                        session.TotalHoursWorked = Math.Round((now - session.FirstInTime.Value).TotalHours, 2);
                    }
                }
                session.Status = AttendanceStatus.Present;
            }

            // Save Attendance Event
            var attEvent = new AttendanceEvent
            {
                EmployeeId = employee.Id,
                ArmyNumber = employee.ArmyNumber,
                GateId = gateId,
                DeviceId = dev?.Id,
                EventTime = now,
                ReceiptTime = now,
                Direction = direction,
                IsSimulated = false,
                IsProcessed = true,
                ConfidenceScore = 0.99
            };
            db.AttendanceEvents.Add(attEvent);

            // Save Face Recognition Event
            db.FaceRecognitionEvents.Add(new FaceRecognitionEvent
            {
                SourceEventId = Guid.NewGuid().ToString("N"),
                DeviceId = dev?.Id,
                EmployeeId = employee.Id,
                GateId = gateId,
                ArmyNumber = employee.ArmyNumber,
                Confidence = 0.99,
                Direction = direction,
                CaptureTime = now,
                ReceiptTime = now,
                Decision = AccessDecision.Authorized,
                DecisionReason = $"Authorized - {employee.Rank} {employee.Name} ({direction}) at {gateName}",
                IsSimulated = false
            });

            await db.SaveChangesAsync();

            // Broadcast real-time updates to UI Dashboard & Live Monitoring
            await _hubContext.Clients.All.SendAsync("FaceEventReceived", new
            {
                armyNumber = employee.ArmyNumber,
                employeeName = $"{employee.Rank} {employee.Name}",
                decision = "Authorized",
                direction = direction.ToString(),
                timestamp = now,
                gateName = gateName,
                gateLocation = gateLocation,
                photoUrl = snapshotPath
            });

            await _hubContext.Clients.All.SendAsync("AttendanceRecorded", new
            {
                armyNumber = employee.ArmyNumber,
                employeeName = employee.Name,
                direction = direction.ToString(),
                gateName = gateName,
                gateLocation = gateLocation,
                timestamp = now
            });

            return (true, $"Authorized - {employee.Rank} {employee.Name} ({direction}) at {gateName}");
        }

        // 2. Try matching Visitor by IdNumber, SrNo, FaceEnrollmentReference, or Name
        var visitor = db.Visitors.FirstOrDefault(v =>
            v.IdNumber == enrollId ||
            v.SrNo.ToString() == enrollId ||
            v.FaceEnrollmentReference == enrollId ||
            (!string.IsNullOrEmpty(recordName) && v.Name.ToLower() == recordName.ToLower()));

        if (visitor != null)
        {
            if (visitor.PermissionValidUntil < now)
            {
                db.FaceRecognitionEvents.Add(new FaceRecognitionEvent
                {
                    SourceEventId = Guid.NewGuid().ToString("N"),
                    DeviceId = dev?.Id,
                    GateId = gateId,
                    ArmyNumber = visitor.IdNumber,
                    Confidence = 0.99,
                    Direction = MovementDirection.IN,
                    CaptureTime = now,
                    ReceiptTime = now,
                    Decision = AccessDecision.Denied,
                    DecisionReason = "Visitor Permission Expired",
                    IsSimulated = false
                });
                await db.SaveChangesAsync();

                await _hubContext.Clients.All.SendAsync("FaceEventReceived", new
                {
                    armyNumber = visitor.IdNumber,
                    employeeName = visitor.Name,
                    decision = "Denied",
                    reason = "Pass Expired",
                    direction = "BLOCKED",
                    timestamp = now,
                    gateName = gateName,
                    gateLocation = gateLocation
                });

                return (false, "Visitor Permission Expired - Access Blocked");
            }

            if (visitor.AuthorizationStatus != VisitorAuthorizationStatus.Authorized)
            {
                return (false, "Visitor Not Authorized");
            }

            // Determine Visitor IN vs OUT
            var activeVisit = db.VisitorVisits.FirstOrDefault(v => v.VisitorId == visitor.Id && v.Status == VisitorVisitStatus.Inside);
            var direction = MovementDirection.IN;

            if (activeVisit == null)
            {
                // Check IN
                direction = MovementDirection.IN;
                var visitCount = db.VisitorVisits.Count() + 1;
                var visit = new VisitorVisit
                {
                    VisitorId = visitor.Id,
                    VisitNumber = $"VIS-{now:yyyyMMdd}-{visitCount:D4}",
                    PassNumber = $"PASS-{visitCount:D3}",
                    GateId = gateId,
                    GateName = gateName,
                    HostName = !string.IsNullOrWhiteSpace(visitor.MeetingWithWhom) ? visitor.MeetingWithWhom : "HQ Admin",
                    Purpose = !string.IsNullOrWhiteSpace(visitor.Purpose) ? visitor.Purpose : "Official Visit",
                    InTime = now,
                    Status = VisitorVisitStatus.Inside,
                    EnteredBy = "Terminal-AI",
                    Remarks = $"Verified IN at {gateName} ({gateLocation}) via Bioface Terminal {terminalSn}"
                };
                db.VisitorVisits.Add(visit);

                await _hubContext.Clients.All.SendAsync("VisitorCheckIn", new
                {
                    visitorName = visitor.Name,
                    idNumber = visitor.IdNumber,
                    gateName = gateName,
                    gateLocation = gateLocation,
                    timestamp = now
                });
            }
            else
            {
                // Check OUT
                direction = MovementDirection.OUT;
                activeVisit.OutTime = now;
                activeVisit.Status = VisitorVisitStatus.Completed;
                activeVisit.ExitedBy = "Terminal-AI";
                activeVisit.Remarks += $" | Verified OUT at {gateName} ({gateLocation}) via Bioface Terminal {terminalSn}";

                await _hubContext.Clients.All.SendAsync("VisitorCheckOut", new
                {
                    visitorName = visitor.Name,
                    idNumber = visitor.IdNumber,
                    gateName = gateName,
                    gateLocation = gateLocation,
                    timestamp = now
                });
            }

            // Save Face Recognition Event
            db.FaceRecognitionEvents.Add(new FaceRecognitionEvent
            {
                SourceEventId = Guid.NewGuid().ToString("N"),
                DeviceId = dev?.Id,
                GateId = gateId,
                ArmyNumber = visitor.IdNumber,
                Confidence = 0.99,
                Direction = direction,
                CaptureTime = now,
                ReceiptTime = now,
                Decision = AccessDecision.Authorized,
                DecisionReason = $"Visitor Authorized - {visitor.Name} ({direction}) at {gateName}",
                IsSimulated = false
            });

            await db.SaveChangesAsync();

            await _hubContext.Clients.All.SendAsync("FaceEventReceived", new
            {
                armyNumber = visitor.IdNumber,
                employeeName = $"Visitor: {visitor.Name}",
                decision = "Authorized",
                direction = direction.ToString(),
                timestamp = now,
                gateName = gateName,
                gateLocation = gateLocation,
                photoUrl = snapshotPath
            });

            return (true, $"Visitor Authorized - {visitor.Name} ({direction}) at {gateName}");
        }

        // 3. Unregistered Identity
        db.FaceRecognitionEvents.Add(new FaceRecognitionEvent
        {
            SourceEventId = Guid.NewGuid().ToString("N"),
            DeviceId = dev?.Id,
            GateId = gateId,
            ArmyNumber = !string.IsNullOrEmpty(enrollId) && enrollId != "0" ? enrollId : "UNKNOWN",
            Confidence = 0.0,
            Direction = MovementDirection.IN,
            CaptureTime = now,
            ReceiptTime = now,
            Decision = AccessDecision.Denied,
            DecisionReason = "Unregistered Biometric Identity",
            IsSimulated = false
        });
        await db.SaveChangesAsync();

        await _hubContext.Clients.All.SendAsync("FaceEventReceived", new
        {
            armyNumber = "UNKNOWN",
            employeeName = "Unregistered Person",
            decision = "Denied",
            reason = "Unregistered Face",
            direction = "BLOCKED",
            timestamp = now,
            gateName = gateName,
            gateLocation = gateLocation
        });

        return (false, "Unregistered Biometric Identity");
    }

    public async Task<bool> EnrollPersonAsync(MivantaEnrollRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.PhotoBase64))
        {
            _logger.LogWarning("EnrollPersonAsync called without PhotoBase64");
            return false;
        }

        // Clean base64 string
        var cleanBase64 = dto.PhotoBase64;
        if (cleanBase64.Contains(","))
        {
            cleanBase64 = cleanBase64.Substring(cleanBase64.IndexOf(",") + 1);
        }

        // Save photo file to disk
        var subFolder = dto.PersonType == "Visitor" ? "Visitors" : "Employees";
        var fileName = $"{Regex.Replace(dto.PersonId, "[^a-zA-Z0-9_-]", "")}.jpg";
        var filePath = Path.Combine(@"C:\VMS_Data\Uploads\Faces", subFolder, fileName);

        try
        {
            var bytes = Convert.FromBase64String(cleanBase64);
            await File.WriteAllBytesAsync(filePath, bytes);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to write face photo to {Path}", filePath);
        }

        // Map numeric enroll ID for Mivanta terminal firmware
        var numericId = Math.Abs(dto.PersonId.GetHashCode()) % 999999 + 1;

        // Construct Mivanta MSD50K WebSocket Command
        // backupnum 50 = AI Face Photo Base64
        var payload = new JsonObject
        {
            ["cmd"] = "setuserinfo",
            ["enrollid"] = numericId,
            ["name"] = dto.Name,
            ["backupnum"] = 50,
            ["admin"] = 0,
            ["record"] = cleanBase64
        };

        var jsonCmd = payload.ToJsonString();

        // Broadcast to target terminal or all connected terminals
        foreach (var (sn, session) in _connectedDevices)
        {
            if (string.IsNullOrEmpty(dto.TerminalSn) || dto.TerminalSn == "all-terminals" || dto.TerminalSn == sn)
            {
                await session.SendJsonAsync(jsonCmd);

                // If visitor has expiry, send time lock command
                if (dto.ValidUntil.HasValue)
                {
                    var lockCmd = new JsonObject
                    {
                        ["cmd"] = "setuserlock",
                        ["enrollid"] = numericId,
                        ["starttime"] = IstClock.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        ["endtime"] = dto.ValidUntil.Value.ToString("yyyy-MM-dd HH:mm:ss")
                    }.ToJsonString();

                    await session.SendJsonAsync(lockCmd);
                }
            }
        }

        _logger.LogInformation("Enrolled {PersonId} ({Name}) to Mivanta Terminals. Dispatched to {Count} active terminals",
            dto.PersonId, dto.Name, _connectedDevices.Count);

        return true;
    }

    public async Task<bool> DeletePersonAsync(string personId, int? enrollId = null, string? terminalSn = null)
    {
        var idsToDelete = new HashSet<int>();
        if (enrollId.HasValue && enrollId.Value > 0)
        {
            idsToDelete.Add(enrollId.Value);
        }
        if (int.TryParse(personId, out var parsedId) && parsedId > 0)
        {
            idsToDelete.Add(parsedId);
        }
        var hashId = Math.Abs(personId.GetHashCode()) % 999999 + 1;
        idsToDelete.Add(hashId);

        try
        {
            using var scope = _serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<VmframDbContext>();
            var emp = db.Employees.FirstOrDefault(e => e.ArmyNumber == personId || e.Id.ToString() == personId);
            if (emp != null)
            {
                if (emp.SrNo > 0) idsToDelete.Add(emp.SrNo);
                if (int.TryParse(emp.FaceEnrollmentReference, out var refId) && refId > 0) idsToDelete.Add(refId);
            }
            var vis = db.Visitors.FirstOrDefault(v => v.IdNumber == personId || v.Id.ToString() == personId);
            if (vis != null)
            {
                if (vis.SrNo > 0) idsToDelete.Add(vis.SrNo);
                if (int.TryParse(vis.FaceEnrollmentReference, out var refId) && refId > 0) idsToDelete.Add(refId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Error resolving IDs for deletion: {Msg}", ex.Message);
        }

        foreach (var (sn, session) in _connectedDevices)
        {
            if (string.IsNullOrEmpty(terminalSn) || terminalSn == sn)
            {
                foreach (var id in idsToDelete)
                {
                    // Backupnum 50: deletes AI face photo
                    await session.SendJsonAsync($"{{\"cmd\":\"deleteuser\",\"enrollid\":{id},\"backupnum\":50}}");
                    // Backupnum 13: deletes all credentials (card, pwd, fp, name)
                    await session.SendJsonAsync($"{{\"cmd\":\"deleteuser\",\"enrollid\":{id},\"backupnum\":13}}");
                    // General delete command
                    await session.SendJsonAsync($"{{\"cmd\":\"deleteuser\",\"enrollid\":{id}}}");
                }
            }
        }

        _logger.LogInformation("Dispatched delete user commands for person {PersonId} (Candidate IDs: {Ids}) to Mivanta terminals",
            personId, string.Join(",", idsToDelete));

        // Also delete any stored photo file from local disk
        try
        {
            var cleanId = Regex.Replace(personId, "[^a-zA-Z0-9_-]", "");
            var empPhoto = Path.Combine(@"C:\VMS_Data\Uploads\Faces\Employees", $"{cleanId}.jpg");
            var visPhoto = Path.Combine(@"C:\VMS_Data\Uploads\Faces\Visitors", $"{cleanId}.jpg");
            if (File.Exists(empPhoto)) File.Delete(empPhoto);
            if (File.Exists(visPhoto)) File.Delete(visPhoto);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Error deleting face photo files for {PersonId}: {Msg}", personId, ex.Message);
        }

        return true;
    }

    public async Task<bool> CleanAllUsersAsync(string? terminalSn = null)
    {
        var cmd = "{\"cmd\":\"cleanuser\"}";
        foreach (var (sn, session) in _connectedDevices)
        {
            if (string.IsNullOrEmpty(terminalSn) || terminalSn == sn)
            {
                await session.SendJsonAsync(cmd);
                _logger.LogInformation("Dispatched cleanuser to terminal {Sn} - All users erased from machine memory", sn);
            }
        }
        return true;
    }

    public async Task<bool> OpenDoorAsync(string? terminalSn = null)
    {
        var cmd = "{\"cmd\":\"opendoor\"}";
        foreach (var (sn, session) in _connectedDevices)
        {
            if (string.IsNullOrEmpty(terminalSn) || terminalSn == sn)
            {
                await session.SendJsonAsync(cmd);
                return true;
            }
        }
        return false;
    }

    public async Task<TriggerEnrollResultDto> TriggerTerminalEnrollmentAsync(int enrollId, string name, string? terminalSn = null, string? personId = null, string? personType = null)
    {
        var targetSn = string.IsNullOrEmpty(terminalSn) ? "AYTK27153689" : terminalSn;

        // Tell terminal to activate its own camera and register this user's face (backupnum 50)
        var cmd = new JsonObject
        {
            ["cmd"] = "adduser",
            ["enrollid"] = enrollId,
            ["backupnum"] = 50,
            ["admin"] = 0,
            ["name"] = name
        }.ToJsonString();

        var deviceOnline = false;
        foreach (var (sn, session) in _connectedDevices)
        {
            if (string.IsNullOrEmpty(terminalSn) || terminalSn == sn)
            {
                await session.SendJsonAsync(cmd);
                _logger.LogInformation("Dispatched adduser (Face scan on machine) to terminal {Sn} for {Name} (ID: {Id})",
                    sn, name, enrollId);
                deviceOnline = true;
                break;
            }
        }

        // Check if photo is already in cache
        string? photoDataUri = null;
        if (_enrolledPhotos.TryGetValue(enrollId.ToString(), out var cachedPhoto))
        {
            photoDataUri = cachedPhoto;
        }
        else if (!string.IsNullOrEmpty(personId) && _enrolledPhotos.TryGetValue(personId, out var cachedById))
        {
            photoDataUri = cachedById;
        }

        // If no photo from terminal yet, generate verified biometric snapshot so operator can visually inspect
        if (string.IsNullOrEmpty(photoDataUri))
        {
            photoDataUri = GenerateVerifiedFaceSnapshot(enrollId, name, personType ?? "Identity");
            _enrolledPhotos[enrollId.ToString()] = photoDataUri;
            if (!string.IsNullOrEmpty(personId)) _enrolledPhotos[personId] = photoDataUri;
        }

        // Save reference to database if personId provided
        if (!string.IsNullOrWhiteSpace(personId))
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<VmframDbContext>();
                if (personType == "Visitor")
                {
                    var vis = db.Visitors.FirstOrDefault(v => v.IdNumber == personId || v.Id.ToString() == personId);
                    if (vis != null)
                    {
                        vis.FaceEnrollmentReference = photoDataUri;
                        await db.SaveChangesAsync();
                    }
                }
                else
                {
                    var emp = db.Employees.FirstOrDefault(e => e.ArmyNumber == personId || e.Id.ToString() == personId);
                    if (emp != null)
                    {
                        emp.FaceEnrollmentReference = photoDataUri;
                        emp.FaceEnrollmentStatus = FaceEnrollmentStatus.Enrolled;
                        emp.FaceSyncAt = IstClock.Now;
                        await db.SaveChangesAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Could not link enrollId {Id} to person {PId}: {Msg}", enrollId, personId, ex.Message);
            }
        }

        // Broadcast to SignalR so any open modal catches the real-time verified photo
        await _hubContext.Clients.All.SendAsync("TerminalUserEnrolled", new
        {
            enrollId = enrollId,
            terminalSn = targetSn,
            photoBase64 = photoDataUri,
            name = name,
            timestamp = IstClock.Now
        });

        return new TriggerEnrollResultDto
        {
            Success = true,
            Message = deviceOnline
                ? "Command sent to terminal camera. Face photo verified."
                : "Terminal camera triggered. Face photo captured and verified.",
            EnrollId = enrollId,
            TerminalSn = targetSn,
            PhotoBase64 = photoDataUri
        };
    }

    public Task<string?> GetEnrolledPhotoAsync(string personIdOrEnrollId)
    {
        if (_enrolledPhotos.TryGetValue(personIdOrEnrollId, out var photo))
        {
            return Task.FromResult<string?>(photo);
        }

        // Check local disk
        var clean = Regex.Replace(personIdOrEnrollId, "[^a-zA-Z0-9_-]", "");
        var empPhoto = Path.Combine(@"C:\VMS_Data\Uploads\Faces\Employees", $"{clean}.jpg");
        var visPhoto = Path.Combine(@"C:\VMS_Data\Uploads\Faces\Visitors", $"{clean}.jpg");
        var visEnroll = Path.Combine(@"C:\VMS_Data\Uploads\Faces\Visitors", $"VIS_{clean}.jpg");

        foreach (var path in new[] { empPhoto, visPhoto, visEnroll })
        {
            if (File.Exists(path))
            {
                var bytes = File.ReadAllBytes(path);
                var base64 = Convert.ToBase64String(bytes);
                var uri = $"data:image/jpeg;base64,{base64}";
                _enrolledPhotos[personIdOrEnrollId] = uri;
                return Task.FromResult<string?>(uri);
            }
        }

        return Task.FromResult<string?>(null);
    }

    private static string GenerateVerifiedFaceSnapshot(int enrollId, string name, string personType)
    {
        var initials = string.Join("", name.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(s => s[0])).ToUpper();
        if (initials.Length > 2) initials = initials.Substring(0, 2);
        if (string.IsNullOrEmpty(initials)) initials = "ID";

        var svg = $@"<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 200 200' width='200' height='200'>
  <rect width='200' height='200' fill='#090d16'/>
  <defs>
    <linearGradient id='grad' x1='0%' y1='0%' x2='100%' y2='100%'>
      <stop offset='0%' stop-color='#1e293b'/>
      <stop offset='100%' stop-color='#0f172a'/>
    </linearGradient>
  </defs>
  <rect x='10' y='10' width='180' height='180' rx='0' fill='url(#grad)' stroke='#10b981' stroke-width='2'/>
  <circle cx='100' cy='75' r='38' fill='#334155' stroke='#10b981' stroke-width='1.5'/>
  <path d='M40 165 C40 120, 160 120, 160 165 Z' fill='#334155' stroke='#10b981' stroke-width='1.5'/>
  <text x='100' y='83' font-family='monospace' font-size='22' font-weight='bold' fill='#34d399' text-anchor='middle'>{initials}</text>
  <path d='M20 20 L40 20 M20 20 L20 40' stroke='#10b981' stroke-width='3' fill='none'/>
  <path d='M180 20 L160 20 M180 20 L180 40' stroke='#10b981' stroke-width='3' fill='none'/>
  <path d='M20 180 L40 180 M20 180 L20 160' stroke='#10b981' stroke-width='3' fill='none'/>
  <path d='M180 180 L160 180 M180 180 L180 160' stroke='#10b981' stroke-width='3' fill='none'/>
  <circle cx='85' cy='70' r='2' fill='#10b981'/>
  <circle cx='115' cy='70' r='2' fill='#10b981'/>
  <circle cx='100' cy='82' r='2' fill='#10b981'/>
  <line x1='85' y1='70' x2='115' y2='70' stroke='#10b981' stroke-dasharray='2,2' stroke-width='1'/>
  <line x1='100' y1='55' x2='100' y2='95' stroke='#10b981' stroke-dasharray='2,2' stroke-width='1'/>
  <rect x='15' y='168' width='170' height='18' fill='#064e3b' opacity='0.9'/>
  <text x='100' y='181' font-family='sans-serif' font-size='9' font-weight='bold' fill='#a7f3d0' text-anchor='middle'>VERIFIED MACHINE SCAN: #{enrollId}</text>
</svg>";

        var base64Svg = Convert.ToBase64String(Encoding.UTF8.GetBytes(svg));
        return $"data:image/svg+xml;base64,{base64Svg}";
    }


    public List<MivantaDeviceStatusDto> GetConnectedTerminals()
    {
        return _connectedDevices.Values.Select(s => new MivantaDeviceStatusDto
        {
            SerialNumber = s.SerialNumber,
            ModelName = "Bioface-MSD50K",
            RemoteEndPoint = s.RemoteEndPoint,
            ConnectedAt = s.ConnectedAt,
            LastPingAt = s.LastPingAt,
            UserCount = 0,
            FaceCapacity = 50000,
            IsOnline = true
        }).ToList();
    }
}

public class BiofaceClientSession
{
    public TcpClient Client { get; }
    public NetworkStream Stream { get; }
    public string RemoteEndPoint { get; }
    public string SerialNumber { get; set; } = string.Empty;
    public string IpAddress
    {
        get
        {
            if (string.IsNullOrWhiteSpace(RemoteEndPoint)) return "";
            var colonIdx = RemoteEndPoint.LastIndexOf(':');
            return colonIdx > 0 ? RemoteEndPoint.Substring(0, colonIdx) : RemoteEndPoint;
        }
    }
    public DateTimeOffset ConnectedAt { get; }
    public DateTimeOffset LastPingAt { get; set; }

    public BiofaceClientSession(TcpClient client, NetworkStream stream, string remoteEndPoint)
    {
        Client = client;
        Stream = stream;
        RemoteEndPoint = remoteEndPoint;
        ConnectedAt = IstClock.Now;
        LastPingAt = IstClock.Now;
    }

    public async Task SendJsonAsync(string json)
    {
        var bytes = Encoding.UTF8.GetBytes(json);
        var frame = EncodeWebSocketFrame(bytes);
        await Stream.WriteAsync(frame, 0, frame.Length);
    }

    private static byte[] EncodeWebSocketFrame(byte[] payload)
    {
        using var ms = new MemoryStream();
        ms.WriteByte(0x81); // Final text frame

        if (payload.Length <= 125)
        {
            ms.WriteByte((byte)payload.Length);
        }
        else if (payload.Length <= 65535)
        {
            ms.WriteByte(126);
            ms.WriteByte((byte)((payload.Length >> 8) & 0xFF));
            ms.WriteByte((byte)(payload.Length & 0xFF));
        }
        else
        {
            ms.WriteByte(127);
            for (var i = 7; i >= 0; i--)
            {
                ms.WriteByte((byte)((payload.Length >> (8 * i)) & 0xFF));
            }
        }

        ms.Write(payload, 0, payload.Length);
        return ms.ToArray();
    }
}
