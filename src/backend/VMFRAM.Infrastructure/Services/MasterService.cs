using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using VMFRAM.Application.DTOs;
using VMFRAM.Application.Interfaces;
using VMFRAM.Domain.Common;
using VMFRAM.Domain.Entities;
using VMFRAM.Domain.Enums;
using VMFRAM.Infrastructure.Data;

namespace VMFRAM.Infrastructure.Services;

public class MasterService : IMasterService
{
    private readonly VmframDbContext _db;
    private readonly IMemoryCache _cache;

    private const string GatesCacheKey = "Masters_Gates_List";
    private const string LanesCacheKey = "Masters_Lanes_List";
    private const string DevicesCacheKey = "Masters_Devices_List";
    private const string DepartmentsCacheKey = "Masters_Departments_List";
    private const string ShiftsCacheKey = "Masters_Shifts_List";
    private const string RanksCacheKey = "Masters_Ranks_List";
    private const string AppointmentsCacheKey = "Masters_Appointments_List";
    private const string VisitPurposesCacheKey = "Masters_VisitPurposes_List";
    private const string SettingsCacheKey = "Masters_SystemSettings_List";

    public MasterService(VmframDbContext db, IMemoryCache cache)
    {
        _db = db;
        _cache = cache;
    }

    public async Task<List<GateDto>> GetGatesAsync()
    {
        if (_cache.TryGetValue(GatesCacheKey, out List<GateDto>? cached) && cached != null)
            return cached;

        var gates = await _db.Gates.AsNoTracking().OrderBy(g => g.GateNumber).ToListAsync();
        var dtos = gates.Select(g => new GateDto
        {
            Id = g.Id,
            GateNumber = g.GateNumber,
            GateName = g.GateName,
            GateType = g.GateType,
            Location = g.Location,
            IsActive = g.IsActive,
            Description = g.Description
        }).ToList();

        _cache.Set(GatesCacheKey, dtos, TimeSpan.FromMinutes(10));
        return dtos;
    }

    public async Task<GateDto> CreateGateAsync(CreateGateDto dto)
    {
        var gate = new Gate
        {
            GateNumber = dto.GateNumber.Trim().ToUpper(),
            GateName = dto.GateName.Trim(),
            GateType = dto.GateType.Trim(),
            Location = dto.Location.Trim(),
            Description = dto.Description?.Trim(),
            IsActive = true
        };
        _db.Gates.Add(gate);
        await _db.SaveChangesAsync();
        _cache.Remove(GatesCacheKey);

        return new GateDto
        {
            Id = gate.Id,
            GateNumber = gate.GateNumber,
            GateName = gate.GateName,
            GateType = gate.GateType,
            Location = gate.Location,
            IsActive = gate.IsActive,
            Description = gate.Description
        };
    }

    public async Task<GateDto> UpdateGateAsync(Guid id, UpdateGateDto dto)
    {
        var gate = await _db.Gates.FirstOrDefaultAsync(g => g.Id == id);
        if (gate == null) throw new InvalidOperationException("Gate not found");

        gate.GateNumber = dto.GateNumber.Trim().ToUpper();
        gate.GateName = dto.GateName.Trim();
        gate.GateType = dto.GateType.Trim();
        gate.Location = dto.Location.Trim();
        gate.Description = dto.Description?.Trim();
        gate.IsActive = dto.IsActive;

        await _db.SaveChangesAsync();
        _cache.Remove(GatesCacheKey);

        return new GateDto
        {
            Id = gate.Id,
            GateNumber = gate.GateNumber,
            GateName = gate.GateName,
            GateType = gate.GateType,
            Location = gate.Location,
            IsActive = gate.IsActive,
            Description = gate.Description
        };
    }

    public async Task<bool> DeleteGateAsync(Guid id)
    {
        var gate = await _db.Gates.FirstOrDefaultAsync(g => g.Id == id);
        if (gate == null) return false;

        gate.IsDeleted = true;
        gate.DeletedAt = IstClock.Now;
        await _db.SaveChangesAsync();
        _cache.Remove(GatesCacheKey);
        return true;
    }

    public async Task<List<LaneDto>> GetLanesAsync()
    {
        if (_cache.TryGetValue(LanesCacheKey, out List<LaneDto>? cached) && cached != null)
            return cached;

        var lanes = await _db.Lanes.AsNoTracking().Include(l => l.Gate).OrderBy(l => l.LaneName).ToListAsync();
        var dtos = lanes.Select(l => new LaneDto
        {
            Id = l.Id,
            LaneName = l.LaneName,
            Direction = l.Direction,
            Location = l.Location,
            GateId = l.GateId,
            GateName = l.Gate?.GateName,
            CameraIp = l.CameraIp,
            CameraPort = l.CameraPort,
            CameraUsername = l.CameraUsername,
            CameraPassword = l.CameraPassword,
            ControllerIp = l.ControllerIp,
            ControllerPort = l.ControllerPort,
            RelayChannel = l.RelayChannel,
            PulseDurationMs = l.PulseDurationMs,
            OnlineStatus = l.OnlineStatus,
            IsActive = l.IsActive
        }).ToList();

        _cache.Set(LanesCacheKey, dtos, TimeSpan.FromMinutes(10));
        return dtos;
    }

    public async Task<LaneDto> CreateLaneAsync(CreateLaneDto dto)
    {
        var lane = new Lane
        {
            LaneName = dto.LaneName.Trim(),
            Direction = string.IsNullOrWhiteSpace(dto.Direction) ? "IN" : dto.Direction.Trim().ToUpper(),
            Location = dto.Location.Trim(),
            GateId = dto.GateId,
            CameraIp = dto.CameraIp.Trim(),
            CameraPort = dto.CameraPort > 0 ? dto.CameraPort : 8000,
            CameraUsername = dto.CameraUsername?.Trim() ?? "admin",
            CameraPassword = dto.CameraPassword?.Trim(),
            ControllerIp = dto.ControllerIp.Trim(),
            ControllerPort = dto.ControllerPort > 0 ? dto.ControllerPort : 2000,
            RelayChannel = string.IsNullOrWhiteSpace(dto.RelayChannel) ? "Relay 1" : dto.RelayChannel.Trim(),
            PulseDurationMs = dto.PulseDurationMs > 0 ? dto.PulseDurationMs : 1500,
            OnlineStatus = "Online",
            IsActive = true
        };

        _db.Lanes.Add(lane);
        await _db.SaveChangesAsync();
        _cache.Remove(LanesCacheKey);

        return (await GetLanesAsync()).First(l => l.Id == lane.Id);
    }

    public async Task<LaneDto> UpdateLaneAsync(Guid id, UpdateLaneDto dto)
    {
        var lane = await _db.Lanes.FindAsync(id);
        if (lane == null)
            throw new InvalidOperationException($"Lane with ID {id} not found.");

        lane.LaneName = dto.LaneName.Trim();
        lane.Direction = string.IsNullOrWhiteSpace(dto.Direction) ? "IN" : dto.Direction.Trim().ToUpper();
        lane.Location = dto.Location.Trim();
        lane.GateId = dto.GateId;
        lane.CameraIp = dto.CameraIp.Trim();
        lane.CameraPort = dto.CameraPort > 0 ? dto.CameraPort : 8000;
        lane.CameraUsername = dto.CameraUsername?.Trim() ?? "admin";
        lane.CameraPassword = dto.CameraPassword?.Trim();
        lane.ControllerIp = dto.ControllerIp.Trim();
        lane.ControllerPort = dto.ControllerPort > 0 ? dto.ControllerPort : 2000;
        lane.RelayChannel = string.IsNullOrWhiteSpace(dto.RelayChannel) ? "Relay 1" : dto.RelayChannel.Trim();
        lane.PulseDurationMs = dto.PulseDurationMs > 0 ? dto.PulseDurationMs : 1500;

        await _db.SaveChangesAsync();
        _cache.Remove(LanesCacheKey);
        return (await GetLanesAsync()).First(l => l.Id == lane.Id);
    }

    public async Task<bool> DeleteLaneAsync(Guid id)
    {
        var lane = await _db.Lanes.FindAsync(id);
        if (lane == null) return false;

        lane.IsDeleted = true;
        lane.DeletedAt = IstClock.Now;
        await _db.SaveChangesAsync();
        _cache.Remove(LanesCacheKey);
        return true;
    }

    public async Task<List<DeviceDto>> ConfigureGateHardwareAsync(GateHardwareConfigDto dto)
    {
        var gate = await _db.Gates.FirstOrDefaultAsync(g => g.Id == dto.GateId);
        if (gate == null)
            throw new InvalidOperationException($"Gate with ID {dto.GateId} not found.");

        var existing = await _db.Devices.Where(d => d.GateId == dto.GateId).ToListAsync();
        var cleanCode = gate.GateNumber.Replace("-", "").ToUpper();

        // 1. Boom Barrier Controller (SEMAC / MAC-D1 Relay)
        if (!string.IsNullOrWhiteSpace(dto.ControllerIp))
        {
            var ctrl = existing.FirstOrDefault(d => d.DeviceType == DeviceType.BoomBarrierController);
            if (ctrl == null)
            {
                ctrl = new Device
                {
                    DeviceCode = $"BARRIER-CTRL-{cleanCode}",
                    DeviceName = $"{gate.GateName} Barrier Controller",
                    DeviceType = DeviceType.BoomBarrierController,
                    GateId = gate.Id,
                    Direction = "Both",
                    ConfiguredStatus = "Active",
                    OnlineStatus = DeviceOnlineStatus.Online,
                    SyncStatus = "Synced",
                    IsSimulated = false,
                    LastSeenAt = IstClock.Now
                };
                _db.Devices.Add(ctrl);
            }
            ctrl.IpAddress = dto.ControllerIp.Trim();
            ctrl.Port = dto.ControllerPort > 0 ? dto.ControllerPort : 2000;
            ctrl.RelayChannel = string.IsNullOrWhiteSpace(dto.ControllerRelay) ? "Relay 1" : dto.ControllerRelay.Trim();
            ctrl.VendorModel = "SEMAC / Mivanta MAC-D1";
            ctrl.CommunicationProtocol = "SEMAC TCP Protocol";
            ctrl.Location = $"{gate.GateName} Barrier Post";
        }

        // 2. Camera 1 (Lane 1 Entry IN)
        if (!string.IsNullOrWhiteSpace(dto.Camera1Ip))
        {
            var cam1 = existing.FirstOrDefault(d => d.DeviceType == DeviceType.ANPRCamera && d.Direction == "IN" && (d.DeviceCode.Contains("IN1") || d.DeviceCode.EndsWith("-IN")));
            if (cam1 == null)
            {
                cam1 = new Device
                {
                    DeviceCode = $"ANPR-{cleanCode}-IN1",
                    DeviceName = $"{gate.GateName} ANPR (Lane 1 IN)",
                    DeviceType = DeviceType.ANPRCamera,
                    Direction = "IN",
                    GateId = gate.Id,
                    ConfiguredStatus = "Active",
                    OnlineStatus = DeviceOnlineStatus.Online,
                    SyncStatus = "Synced",
                    IsSimulated = false,
                    LastSeenAt = IstClock.Now
                };
                _db.Devices.Add(cam1);
            }
            cam1.IpAddress = dto.Camera1Ip.Trim();
            cam1.Port = dto.Camera1Port > 0 ? dto.Camera1Port : 8000;
            cam1.VendorModel = "Hikvision ANPR 4K Pro";
            cam1.CommunicationProtocol = "TCP/IP Webhook / Push";
            cam1.Location = $"{gate.GateName} Lane 1 Entry";
        }

        // 3. Camera 2 (Lane 1 Exit OUT)
        if (!string.IsNullOrWhiteSpace(dto.Camera2Ip))
        {
            var cam2 = existing.FirstOrDefault(d => d.DeviceType == DeviceType.ANPRCamera && d.Direction == "OUT" && (d.DeviceCode.Contains("OUT1") || d.DeviceCode.EndsWith("-OUT")));
            if (cam2 == null)
            {
                cam2 = new Device
                {
                    DeviceCode = $"ANPR-{cleanCode}-OUT1",
                    DeviceName = $"{gate.GateName} ANPR (Lane 1 OUT)",
                    DeviceType = DeviceType.ANPRCamera,
                    Direction = "OUT",
                    GateId = gate.Id,
                    ConfiguredStatus = "Active",
                    OnlineStatus = DeviceOnlineStatus.Online,
                    SyncStatus = "Synced",
                    IsSimulated = false,
                    LastSeenAt = IstClock.Now
                };
                _db.Devices.Add(cam2);
            }
            cam2.IpAddress = dto.Camera2Ip.Trim();
            cam2.Port = dto.Camera2Port > 0 ? dto.Camera2Port : 8000;
            cam2.VendorModel = "Hikvision ANPR 4K Pro";
            cam2.CommunicationProtocol = "TCP/IP Webhook / Push";
            cam2.Location = $"{gate.GateName} Lane 1 Exit";
        }

        // 4. Camera 3 (Lane 2 Entry IN)
        if (!string.IsNullOrWhiteSpace(dto.Camera3Ip))
        {
            var cam3 = existing.FirstOrDefault(d => d.DeviceType == DeviceType.ANPRCamera && d.Direction == "IN" && (d.DeviceCode.Contains("IN2") || d.DeviceCode.EndsWith("-IN2")));
            if (cam3 == null)
            {
                cam3 = new Device
                {
                    DeviceCode = $"ANPR-{cleanCode}-IN2",
                    DeviceName = $"{gate.GateName} ANPR (Lane 2 IN)",
                    DeviceType = DeviceType.ANPRCamera,
                    Direction = "IN",
                    GateId = gate.Id,
                    ConfiguredStatus = "Active",
                    OnlineStatus = DeviceOnlineStatus.Online,
                    SyncStatus = "Synced",
                    IsSimulated = false,
                    LastSeenAt = IstClock.Now
                };
                _db.Devices.Add(cam3);
            }
            cam3.IpAddress = dto.Camera3Ip.Trim();
            cam3.Port = dto.Camera3Port > 0 ? dto.Camera3Port : 8000;
            cam3.VendorModel = "Hikvision ANPR 4K Pro";
            cam3.CommunicationProtocol = "TCP/IP Webhook / Push";
            cam3.Location = $"{gate.GateName} Lane 2 Entry";
        }

        // 5. Camera 4 (Lane 2 Exit OUT)
        if (!string.IsNullOrWhiteSpace(dto.Camera4Ip))
        {
            var cam4 = existing.FirstOrDefault(d => d.DeviceType == DeviceType.ANPRCamera && d.Direction == "OUT" && (d.DeviceCode.Contains("OUT2") || d.DeviceCode.EndsWith("-OUT2")));
            if (cam4 == null)
            {
                cam4 = new Device
                {
                    DeviceCode = $"ANPR-{cleanCode}-OUT2",
                    DeviceName = $"{gate.GateName} ANPR (Lane 2 OUT)",
                    DeviceType = DeviceType.ANPRCamera,
                    Direction = "OUT",
                    GateId = gate.Id,
                    ConfiguredStatus = "Active",
                    OnlineStatus = DeviceOnlineStatus.Online,
                    SyncStatus = "Synced",
                    IsSimulated = false,
                    LastSeenAt = IstClock.Now
                };
                _db.Devices.Add(cam4);
            }
            cam4.IpAddress = dto.Camera4Ip.Trim();
            cam4.Port = dto.Camera4Port > 0 ? dto.Camera4Port : 8000;
            cam4.VendorModel = "Hikvision ANPR 4K Pro";
            cam4.CommunicationProtocol = "TCP/IP Webhook / Push";
            cam4.Location = $"{gate.GateName} Lane 2 Exit";
        }

        // 6. Face Terminal (Personnel / Turnstile)
        if (!string.IsNullOrWhiteSpace(dto.FaceMachineIp))
        {
            var face = existing.FirstOrDefault(d => d.DeviceType == DeviceType.FaceTerminal);
            if (face == null)
            {
                face = new Device
                {
                    DeviceCode = $"FACE-{cleanCode}-MAIN",
                    DeviceName = $"{gate.GateName} Face Terminal",
                    DeviceType = DeviceType.FaceTerminal,
                    Direction = "IN",
                    GateId = gate.Id,
                    ConfiguredStatus = "Active",
                    OnlineStatus = DeviceOnlineStatus.Online,
                    SyncStatus = "Synced",
                    IsSimulated = false,
                    LastSeenAt = IstClock.Now
                };
                _db.Devices.Add(face);
            }
            face.IpAddress = dto.FaceMachineIp.Trim();
            face.Port = dto.FaceMachinePort > 0 ? dto.FaceMachinePort : 7788;
            face.VendorModel = "Mivanta Bioface-MSD50K";
            face.CommunicationProtocol = "WebSocket Cloud Protocol";
            face.Location = $"{gate.GateName} Personnel Turnstile";
        }

        await _db.SaveChangesAsync();
        _cache.Remove(DevicesCacheKey);
        _cache.Remove(GatesCacheKey);

        var allDevices = await GetDevicesAsync();
        return allDevices.Where(d => d.GateId == gate.Id).ToList();
    }

    public async Task<List<DepartmentDto>> GetDepartmentsAsync()
    {
        if (_cache.TryGetValue(DepartmentsCacheKey, out List<DepartmentDto>? cached) && cached != null)
            return cached;

        var depts = await _db.Departments.AsNoTracking().OrderBy(d => d.UnitCode).ToListAsync();
        var dtos = depts.Select(d => new DepartmentDto
        {
            Id = d.Id,
            UnitCode = d.UnitCode,
            UnitName = d.UnitName,
            HeadOfUnit = d.HeadOfUnit,
            ContactNumber = d.ContactNumber,
            IsActive = d.IsActive
        }).ToList();

        _cache.Set(DepartmentsCacheKey, dtos, TimeSpan.FromMinutes(10));
        return dtos;
    }

    public async Task<DepartmentDto> CreateDepartmentAsync(CreateDepartmentDto dto)
    {
        var dept = new Department
        {
            UnitCode = dto.UnitCode.Trim().ToUpper(),
            UnitName = dto.UnitName.Trim(),
            HeadOfUnit = dto.HeadOfUnit?.Trim(),
            ContactNumber = dto.ContactNumber?.Trim(),
            IsActive = true
        };
        _db.Departments.Add(dept);
        await _db.SaveChangesAsync();
        _cache.Remove(DepartmentsCacheKey);

        return new DepartmentDto
        {
            Id = dept.Id,
            UnitCode = dept.UnitCode,
            UnitName = dept.UnitName,
            HeadOfUnit = dept.HeadOfUnit,
            ContactNumber = dept.ContactNumber,
            IsActive = dept.IsActive
        };
    }

    public async Task<DepartmentDto> UpdateDepartmentAsync(Guid id, UpdateDepartmentDto dto)
    {
        var dept = await _db.Departments.FirstOrDefaultAsync(d => d.Id == id);
        if (dept == null) throw new InvalidOperationException("Department not found");

        dept.UnitCode = dto.UnitCode.Trim().ToUpper();
        dept.UnitName = dto.UnitName.Trim();
        dept.HeadOfUnit = dto.HeadOfUnit?.Trim();
        dept.ContactNumber = dto.ContactNumber?.Trim();
        dept.IsActive = dto.IsActive;

        await _db.SaveChangesAsync();
        _cache.Remove(DepartmentsCacheKey);

        return new DepartmentDto
        {
            Id = dept.Id,
            UnitCode = dept.UnitCode,
            UnitName = dept.UnitName,
            HeadOfUnit = dept.HeadOfUnit,
            ContactNumber = dept.ContactNumber,
            IsActive = dept.IsActive
        };
    }

    public async Task<bool> DeleteDepartmentAsync(Guid id)
    {
        var dept = await _db.Departments.FirstOrDefaultAsync(d => d.Id == id);
        if (dept == null) return false;

        dept.IsDeleted = true;
        dept.DeletedAt = IstClock.Now;
        await _db.SaveChangesAsync();
        _cache.Remove(DepartmentsCacheKey);
        return true;
    }

    public async Task<List<ShiftDto>> GetShiftsAsync()
    {
        if (_cache.TryGetValue(ShiftsCacheKey, out List<ShiftDto>? cached) && cached != null)
            return cached;

        var shifts = await _db.Shifts.AsNoTracking().OrderBy(s => s.StartTime).ToListAsync();
        var dtos = shifts.Select(s => new ShiftDto
        {
            Id = s.Id,
            ShiftName = s.ShiftName,
            StartTime = s.StartTime,
            EndTime = s.EndTime,
            GracePeriodMinutes = s.GracePeriodMinutes,
            LateThresholdMinutes = s.LateThresholdMinutes,
            EarlyDepartureMinutes = s.EarlyDepartureMinutes,
            IsOvernight = s.IsOvernight,
            IsActive = s.IsActive
        }).ToList();

        _cache.Set(ShiftsCacheKey, dtos, TimeSpan.FromMinutes(10));
        return dtos;
    }

    public async Task<List<DeviceDto>> GetDevicesAsync()
    {
        if (_cache.TryGetValue(DevicesCacheKey, out List<DeviceDto>? cached) && cached != null)
            return cached;

        var devices = await _db.Devices.AsNoTracking().Include(d => d.Gate).OrderBy(d => d.DeviceCode).ToListAsync();
        var dtos = devices.Select(d => new DeviceDto
        {
            Id = d.Id,
            DeviceCode = d.DeviceCode,
            DeviceName = d.DeviceName,
            DeviceType = d.DeviceType.ToString(),
            IpAddress = d.IpAddress,
            Port = d.Port,
            Location = d.Location,
            GateId = d.GateId,
            GateName = d.Gate?.GateName,
            VendorModel = d.VendorModel,
            Direction = d.Direction,
            RelayChannel = d.RelayChannel,
            PulseDurationMs = d.PulseDurationMs,
            CommunicationProtocol = d.CommunicationProtocol,
            RtspUrl = d.RtspUrl,
            ChannelId = d.ChannelId,
            ConfiguredStatus = d.ConfiguredStatus,
            OnlineStatus = d.OnlineStatus.ToString(),
            LastSeenAt = d.LastSeenAt,
            SyncStatus = d.SyncStatus,
            LastError = d.LastError,
            IsSimulated = d.IsSimulated
        }).ToList();

        _cache.Set(DevicesCacheKey, dtos, TimeSpan.FromMinutes(10));
        return dtos;
    }

    public async Task<DeviceDto> CreateDeviceAsync(CreateDeviceDto dto)
    {
        if (!Enum.TryParse<DeviceType>(dto.DeviceType, true, out var devType))
        {
            devType = DeviceType.ANPRCamera;
        }

        var dev = new Device
        {
            DeviceCode = dto.DeviceCode.Trim().ToUpper(),
            DeviceName = dto.DeviceName.Trim(),
            DeviceType = devType,
            IpAddress = dto.IpAddress.Trim(),
            Port = dto.Port,
            Location = dto.Location.Trim(),
            GateId = dto.GateId,
            VendorModel = dto.VendorModel.Trim(),
            Direction = string.IsNullOrWhiteSpace(dto.Direction) ? "IN" : dto.Direction.Trim().ToUpper(),
            RelayChannel = dto.RelayChannel?.Trim() ?? "Relay 1",
            PulseDurationMs = dto.PulseDurationMs > 0 ? dto.PulseDurationMs : 1500,
            CommunicationProtocol = string.IsNullOrWhiteSpace(dto.CommunicationProtocol) ? "TCP/IP" : dto.CommunicationProtocol.Trim(),
            RtspUrl = dto.RtspUrl?.Trim(),
            ChannelId = dto.ChannelId?.Trim(),
            ConfiguredStatus = "Active",
            OnlineStatus = DeviceOnlineStatus.Online,
            LastSeenAt = IstClock.Now,
            SyncStatus = "Synced",
            IsSimulated = dto.IsSimulated
        };

        _db.Devices.Add(dev);
        await _db.SaveChangesAsync();
        _cache.Remove(DevicesCacheKey);

        return (await GetDevicesAsync()).First(d => d.Id == dev.Id);
    }

    public async Task<DeviceDto> UpdateDeviceAsync(Guid id, UpdateDeviceDto dto)
    {
        var dev = await _db.Devices.FindAsync(id);
        if (dev == null)
            throw new InvalidOperationException($"Device with ID {id} not found.");

        if (Enum.TryParse<DeviceType>(dto.DeviceType, true, out var devType))
        {
            dev.DeviceType = devType;
        }

        dev.DeviceName = dto.DeviceName.Trim();
        dev.IpAddress = dto.IpAddress.Trim();
        dev.Port = dto.Port;
        dev.Location = dto.Location.Trim();
        dev.GateId = dto.GateId;
        dev.VendorModel = dto.VendorModel.Trim();
        dev.Direction = string.IsNullOrWhiteSpace(dto.Direction) ? "IN" : dto.Direction.Trim().ToUpper();
        dev.RelayChannel = dto.RelayChannel?.Trim() ?? "Relay 1";
        dev.PulseDurationMs = dto.PulseDurationMs > 0 ? dto.PulseDurationMs : 1500;
        dev.CommunicationProtocol = string.IsNullOrWhiteSpace(dto.CommunicationProtocol) ? "TCP/IP" : dto.CommunicationProtocol.Trim();
        dev.RtspUrl = dto.RtspUrl?.Trim();
        dev.ChannelId = dto.ChannelId?.Trim();
        dev.ConfiguredStatus = dto.ConfiguredStatus;
        dev.IsSimulated = dto.IsSimulated;

        await _db.SaveChangesAsync();
        _cache.Remove(DevicesCacheKey);

        return (await GetDevicesAsync()).First(d => d.Id == dev.Id);
    }

    public async Task<bool> DeleteDeviceAsync(Guid id)
    {
        var dev = await _db.Devices.FindAsync(id);
        if (dev == null) return false;

        dev.IsDeleted = true;
        dev.DeletedAt = IstClock.Now;
        await _db.SaveChangesAsync();
        _cache.Remove(DevicesCacheKey);
        return true;
    }

    public async Task<bool> UpdateDeviceStatusAsync(Guid deviceId, string status, string? error)
    {
        var device = await _db.Devices.FindAsync(deviceId);
        if (device == null) return false;

        if (Enum.TryParse<DeviceOnlineStatus>(status, true, out var onlineStatus))
        {
            device.OnlineStatus = onlineStatus;
        }

        device.LastError = error;
        device.LastSeenAt = IstClock.Now;
        await _db.SaveChangesAsync();
        _cache.Remove(DevicesCacheKey);
        return true;
    }

    // Rank Master
    public async Task<List<RankDto>> GetRanksAsync()
    {
        if (_cache.TryGetValue(RanksCacheKey, out List<RankDto>? cached) && cached != null)
            return cached;

        var ranks = await _db.Ranks.AsNoTracking().OrderBy(r => r.SeniorityOrder).ToListAsync();
        var dtos = ranks.Select(r => new RankDto
        {
            Id = r.Id,
            RankCode = r.RankCode,
            RankName = r.RankName,
            Category = r.Category,
            SeniorityOrder = r.SeniorityOrder,
            IsActive = r.IsActive,
            Description = r.Description
        }).ToList();

        _cache.Set(RanksCacheKey, dtos, TimeSpan.FromMinutes(10));
        return dtos;
    }

    public async Task<RankDto> CreateRankAsync(CreateRankDto dto)
    {
        var rank = new Rank
        {
            RankCode = dto.RankCode.Trim().ToUpper(),
            RankName = dto.RankName.Trim(),
            Category = string.IsNullOrWhiteSpace(dto.Category) ? "Officers" : dto.Category.Trim(),
            SeniorityOrder = dto.SeniorityOrder,
            Description = dto.Description?.Trim(),
            IsActive = true
        };
        _db.Ranks.Add(rank);
        await _db.SaveChangesAsync();
        _cache.Remove(RanksCacheKey);

        return new RankDto
        {
            Id = rank.Id,
            RankCode = rank.RankCode,
            RankName = rank.RankName,
            Category = rank.Category,
            SeniorityOrder = rank.SeniorityOrder,
            IsActive = rank.IsActive,
            Description = rank.Description
        };
    }

    public async Task<RankDto> UpdateRankAsync(Guid id, UpdateRankDto dto)
    {
        var rank = await _db.Ranks.FirstOrDefaultAsync(r => r.Id == id);
        if (rank == null) throw new InvalidOperationException("Rank not found");

        rank.RankCode = dto.RankCode.Trim().ToUpper();
        rank.RankName = dto.RankName.Trim();
        rank.Category = string.IsNullOrWhiteSpace(dto.Category) ? "Officers" : dto.Category.Trim();
        rank.SeniorityOrder = dto.SeniorityOrder;
        rank.Description = dto.Description?.Trim();
        rank.IsActive = dto.IsActive;

        await _db.SaveChangesAsync();
        _cache.Remove(RanksCacheKey);

        return new RankDto
        {
            Id = rank.Id,
            RankCode = rank.RankCode,
            RankName = rank.RankName,
            Category = rank.Category,
            SeniorityOrder = rank.SeniorityOrder,
            IsActive = rank.IsActive,
            Description = rank.Description
        };
    }

    public async Task<bool> DeleteRankAsync(Guid id)
    {
        var rank = await _db.Ranks.FirstOrDefaultAsync(r => r.Id == id);
        if (rank == null) return false;

        rank.IsDeleted = true;
        rank.DeletedAt = IstClock.Now;
        await _db.SaveChangesAsync();
        _cache.Remove(RanksCacheKey);
        return true;
    }

    // Appointment Master
    public async Task<List<AppointmentDto>> GetAppointmentsAsync()
    {
        if (_cache.TryGetValue(AppointmentsCacheKey, out List<AppointmentDto>? cached) && cached != null)
            return cached;

        var list = await _db.Appointments.AsNoTracking().OrderBy(a => a.SeniorityLevel).ToListAsync();
        var dtos = list.Select(a => new AppointmentDto
        {
            Id = a.Id,
            AppointmentCode = a.AppointmentCode,
            AppointmentName = a.AppointmentName,
            Category = a.Category,
            SeniorityLevel = a.SeniorityLevel,
            IsActive = a.IsActive,
            Description = a.Description
        }).ToList();

        _cache.Set(AppointmentsCacheKey, dtos, TimeSpan.FromMinutes(10));
        return dtos;
    }

    public async Task<AppointmentDto> CreateAppointmentAsync(CreateAppointmentDto dto)
    {
        var item = new Appointment
        {
            AppointmentCode = dto.AppointmentCode.Trim().ToUpper(),
            AppointmentName = dto.AppointmentName.Trim(),
            Category = string.IsNullOrWhiteSpace(dto.Category) ? "Command" : dto.Category.Trim(),
            SeniorityLevel = dto.SeniorityLevel,
            Description = dto.Description?.Trim(),
            IsActive = true
        };
        _db.Appointments.Add(item);
        await _db.SaveChangesAsync();
        _cache.Remove(AppointmentsCacheKey);

        return new AppointmentDto
        {
            Id = item.Id,
            AppointmentCode = item.AppointmentCode,
            AppointmentName = item.AppointmentName,
            Category = item.Category,
            SeniorityLevel = item.SeniorityLevel,
            IsActive = item.IsActive,
            Description = item.Description
        };
    }

    public async Task<AppointmentDto> UpdateAppointmentAsync(Guid id, UpdateAppointmentDto dto)
    {
        var item = await _db.Appointments.FirstOrDefaultAsync(a => a.Id == id);
        if (item == null) throw new InvalidOperationException("Appointment not found");

        item.AppointmentCode = dto.AppointmentCode.Trim().ToUpper();
        item.AppointmentName = dto.AppointmentName.Trim();
        item.Category = string.IsNullOrWhiteSpace(dto.Category) ? "Command" : dto.Category.Trim();
        item.SeniorityLevel = dto.SeniorityLevel;
        item.Description = dto.Description?.Trim();
        item.IsActive = dto.IsActive;

        await _db.SaveChangesAsync();
        _cache.Remove(AppointmentsCacheKey);

        return new AppointmentDto
        {
            Id = item.Id,
            AppointmentCode = item.AppointmentCode,
            AppointmentName = item.AppointmentName,
            Category = item.Category,
            SeniorityLevel = item.SeniorityLevel,
            IsActive = item.IsActive,
            Description = item.Description
        };
    }

    public async Task<bool> DeleteAppointmentAsync(Guid id)
    {
        var item = await _db.Appointments.FirstOrDefaultAsync(a => a.Id == id);
        if (item == null) return false;

        item.IsDeleted = true;
        item.DeletedAt = IstClock.Now;
        await _db.SaveChangesAsync();
        _cache.Remove(AppointmentsCacheKey);
        return true;
    }

    // Visit Purpose Master
    public async Task<List<VisitPurposeDto>> GetVisitPurposesAsync()
    {
        if (_cache.TryGetValue(VisitPurposesCacheKey, out List<VisitPurposeDto>? cached) && cached != null)
            return cached;

        var list = await _db.VisitPurposes.AsNoTracking().OrderBy(p => p.PurposeName).ToListAsync();
        var dtos = list.Select(p => new VisitPurposeDto
        {
            Id = p.Id,
            PurposeCode = p.PurposeCode,
            PurposeName = p.PurposeName,
            Category = p.Category,
            RequiresEscort = p.RequiresEscort,
            IsActive = p.IsActive,
            Description = p.Description
        }).ToList();

        _cache.Set(VisitPurposesCacheKey, dtos, TimeSpan.FromMinutes(10));
        return dtos;
    }

    public async Task<VisitPurposeDto> CreateVisitPurposeAsync(CreateVisitPurposeDto dto)
    {
        var item = new VisitPurpose
        {
            PurposeCode = dto.PurposeCode.Trim().ToUpper(),
            PurposeName = dto.PurposeName.Trim(),
            Category = string.IsNullOrWhiteSpace(dto.Category) ? "Official" : dto.Category.Trim(),
            RequiresEscort = dto.RequiresEscort,
            Description = dto.Description?.Trim(),
            IsActive = true
        };
        _db.VisitPurposes.Add(item);
        await _db.SaveChangesAsync();
        _cache.Remove(VisitPurposesCacheKey);

        return new VisitPurposeDto
        {
            Id = item.Id,
            PurposeCode = item.PurposeCode,
            PurposeName = item.PurposeName,
            Category = item.Category,
            RequiresEscort = item.RequiresEscort,
            IsActive = item.IsActive,
            Description = item.Description
        };
    }

    public async Task<VisitPurposeDto> UpdateVisitPurposeAsync(Guid id, UpdateVisitPurposeDto dto)
    {
        var item = await _db.VisitPurposes.FirstOrDefaultAsync(p => p.Id == id);
        if (item == null) throw new InvalidOperationException("Visit Purpose not found");

        item.PurposeCode = dto.PurposeCode.Trim().ToUpper();
        item.PurposeName = dto.PurposeName.Trim();
        item.Category = string.IsNullOrWhiteSpace(dto.Category) ? "Official" : dto.Category.Trim();
        item.RequiresEscort = dto.RequiresEscort;
        item.Description = dto.Description?.Trim();
        item.IsActive = dto.IsActive;

        await _db.SaveChangesAsync();
        _cache.Remove(VisitPurposesCacheKey);

        return new VisitPurposeDto
        {
            Id = item.Id,
            PurposeCode = item.PurposeCode,
            PurposeName = item.PurposeName,
            Category = item.Category,
            RequiresEscort = item.RequiresEscort,
            IsActive = item.IsActive,
            Description = item.Description
        };
    }

    public async Task<bool> DeleteVisitPurposeAsync(Guid id)
    {
        var item = await _db.VisitPurposes.FirstOrDefaultAsync(p => p.Id == id);
        if (item == null) return false;

        item.IsDeleted = true;
        item.DeletedAt = IstClock.Now;
        await _db.SaveChangesAsync();
        _cache.Remove(VisitPurposesCacheKey);
        return true;
    }

    public async Task<List<SystemSettingDto>> GetSettingsAsync()
    {
        if (_cache.TryGetValue(SettingsCacheKey, out List<SystemSettingDto>? cached) && cached != null)
            return cached;

        var settings = await _db.SystemSettings.AsNoTracking().ToListAsync();
        var dtos = settings.Select(s => new SystemSettingDto
        {
            Id = s.Id,
            SettingKey = s.SettingKey,
            SettingValue = s.SettingValue,
            Description = s.Description,
            Group = s.Group
        }).ToList();

        _cache.Set(SettingsCacheKey, dtos, TimeSpan.FromMinutes(10));
        return dtos;
    }

    public async Task<bool> UpdateSettingAsync(string key, string value)
    {
        var setting = await _db.SystemSettings.FirstOrDefaultAsync(s => s.SettingKey == key);
        if (setting == null)
        {
            _db.SystemSettings.Add(new SystemSetting { SettingKey = key, SettingValue = value, Description = key });
        }
        else
        {
            setting.SettingValue = value;
        }

        await _db.SaveChangesAsync();
        _cache.Remove(SettingsCacheKey);
        return true;
    }
}
