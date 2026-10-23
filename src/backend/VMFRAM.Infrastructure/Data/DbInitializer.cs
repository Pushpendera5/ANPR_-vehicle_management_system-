using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VMFRAM.Domain.Common;
using VMFRAM.Domain.Entities;
using VMFRAM.Domain.Enums;
using VMFRAM.Infrastructure.Identity;

namespace VMFRAM.Infrastructure.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(
        VmframDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager)
    {
        await context.Database.EnsureCreatedAsync();

        await context.Database.ExecuteSqlRawAsync(@"
            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'UserNotifications')
            BEGIN
                CREATE TABLE [UserNotifications] (
                    [Id] uniqueidentifier NOT NULL PRIMARY KEY,
                    [TargetUserId] nvarchar(450) NOT NULL DEFAULT '',
                    [TargetUsername] nvarchar(450) NOT NULL DEFAULT '',
                    [Title] nvarchar(200) NOT NULL,
                    [Message] nvarchar(1000) NOT NULL,
                    [Category] nvarchar(50) NOT NULL DEFAULT 'VisitorPass',
                    [ReferenceId] nvarchar(100) NULL,
                    [IsRead] bit NOT NULL DEFAULT 0,
                    [CreatedAt] datetimeoffset NOT NULL
                );
                CREATE INDEX [IX_UserNotifications_TargetUsername] ON [UserNotifications] ([TargetUsername]);
                CREATE INDEX [IX_UserNotifications_TargetUsername_IsRead] ON [UserNotifications] ([TargetUsername], [IsRead]);
            END
        ");

        // 1. Roles
        var roles = new[]
        {
            "Super Administrator",
            "System Administrator",
            "Security Supervisor",
            "Gate Security Operator",
            "Attendance/HR Operator",
            "Reporting/Auditor"
        };

        foreach (var roleName in roles)
        {
            var role = await roleManager.FindByNameAsync(roleName);
            if (role == null)
            {
                role = new ApplicationRole
                {
                    Name = roleName,
                    Description = $"{roleName} role for VMFRAM security control"
                };
                await roleManager.CreateAsync(role);
            }

            var claims = await roleManager.GetClaimsAsync(role);
            if (!claims.Any(c => c.Type == "Permission"))
            {
                var defaultPerms = Services.AuthService.GetDefaultPermissionsForRole(roleName);
                foreach (var perm in defaultPerms)
                {
                    await roleManager.AddClaimAsync(role, new System.Security.Claims.Claim("Permission", perm));
                }
            }
        }

        // 2. Default Users
        if (await userManager.FindByNameAsync("admin") == null)
        {
            var adminUser = new ApplicationUser
            {
                UserName = "admin",
                Email = "admin@vmfram.mil",
                FullName = "Brigadier Admin (Security Chief)",
                IsActive = true,
                CreatedAt = IstClock.Now
            };
            var result = await userManager.CreateAsync(adminUser, "Admin@123456");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Super Administrator");
            }
        }

        if (await userManager.FindByNameAsync("supervisor") == null)
        {
            var supUser = new ApplicationUser
            {
                UserName = "supervisor",
                Email = "supervisor@vmfram.mil",
                FullName = "Major Security Supervisor",
                IsActive = true,
                CreatedAt = IstClock.Now
            };
            var result = await userManager.CreateAsync(supUser, "Supervisor@123456");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(supUser, "Security Supervisor");
            }
        }

        if (await userManager.FindByNameAsync("gateop") == null)
        {
            var gateUser = new ApplicationUser
            {
                UserName = "gateop",
                Email = "gateop@vmfram.mil",
                FullName = "Havildar Gate Security",
                IsActive = true,
                CreatedAt = IstClock.Now
            };
            var result = await userManager.CreateAsync(gateUser, "Gate@123456");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(gateUser, "Gate Security Operator");
            }
        }

        // 3. Gates
        if (!await context.Gates.AnyAsync())
        {
            var g1 = new Gate
            {
                GateNumber = "G-01",
                GateName = "Main Gate 1 (HQ Entry)",
                GateType = "Combined",
                Location = "South Perimeter Base Entrance",
                IsActive = true,
                Description = "Primary automated checkpoint with dual ANPR & Barrier"
            };
            var g2 = new Gate
            {
                GateNumber = "G-02",
                GateName = "North Perimeter Gate 2",
                GateType = "Vehicle",
                Location = "North Logistics & Supply Ring",
                IsActive = true,
                Description = "Heavy vehicles and supplies gate"
            };
            var g3 = new Gate
            {
                GateNumber = "G-03",
                GateName = "Officer Enclave Gate 3",
                GateType = "Pedestrian",
                Location = "Residential Enclave & Mess Area",
                IsActive = true,
                Description = "Personnel face recognition terminal access"
            };

            context.Gates.AddRange(g1, g2, g3);
            await context.SaveChangesAsync();
        }

        // 4. Departments
        if (!await context.Departments.AnyAsync())
        {
            context.Departments.AddRange(
                new Department { UnitCode = "SIG-HQ", UnitName = "Corps of Signals", HeadOfUnit = "Col. V. Malhotra", ContactNumber = "011-230101", IsActive = true },
                new Department { UnitCode = "EME-501", UnitName = "501 Army Base Workshop (EME)", HeadOfUnit = "Lt. Col. P. Sharma", ContactNumber = "011-230102", IsActive = true },
                new Department { UnitCode = "ART-HQ", UnitName = "Artillery Directorate", HeadOfUnit = "Brig. S. Rawat", ContactNumber = "011-230103", IsActive = true },
                new Department { UnitCode = "MIL-POL", UnitName = "Corps of Military Police (CMP)", HeadOfUnit = "Maj. K. Sen", ContactNumber = "011-230104", IsActive = true }
            );
            await context.SaveChangesAsync();
        }

        // 5. Shifts
        if (!await context.Shifts.AnyAsync())
        {
            context.Shifts.AddRange(
                new Shift { ShiftName = "General Military Shift", StartTime = new TimeSpan(8, 30, 0), EndTime = new TimeSpan(17, 30, 0), GracePeriodMinutes = 15, LateThresholdMinutes = 30, EarlyDepartureMinutes = 30, IsOvernight = false, IsActive = true, Description = "Standard daytime office & establishment hours" },
                new Shift { ShiftName = "Guard Duty Alpha", StartTime = new TimeSpan(6, 0, 0), EndTime = new TimeSpan(14, 0, 0), GracePeriodMinutes = 10, LateThresholdMinutes = 15, EarlyDepartureMinutes = 15, IsOvernight = false, IsActive = true, Description = "Morning security perimeter guard rotation" },
                new Shift { ShiftName = "Guard Duty Bravo (Night)", StartTime = new TimeSpan(22, 0, 0), EndTime = new TimeSpan(6, 0, 0), GracePeriodMinutes = 10, LateThresholdMinutes = 15, EarlyDepartureMinutes = 15, IsOvernight = true, IsActive = true, Description = "Night surveillance and perimeter guard rotation" }
            );
            await context.SaveChangesAsync();
        }

        // 6. Devices
        if (!await context.Devices.AnyAsync())
        {
            var g1 = await context.Gates.FirstAsync(g => g.GateNumber == "G-01");
            context.Devices.AddRange(
                new Device { DeviceCode = "ANPR-G1-IN", DeviceName = "Main Gate 1 ANPR (Lane 1 IN)", DeviceType = DeviceType.ANPRCamera, Direction = "IN", IpAddress = "192.168.1.101", Port = 8000, Location = "Main Gate Lane 1 Entry", GateId = g1.Id, VendorModel = "Hikvision ANPR 4K Pro", CommunicationProtocol = "TCP/IP Webhook / Push", ConfiguredStatus = "Active", OnlineStatus = DeviceOnlineStatus.Online, SyncStatus = "Synced", IsSimulated = true, LastSeenAt = IstClock.Now },
                new Device { DeviceCode = "ANPR-G1-OUT", DeviceName = "Main Gate 1 ANPR (Lane 1 OUT)", DeviceType = DeviceType.ANPRCamera, Direction = "OUT", IpAddress = "192.168.1.102", Port = 8000, Location = "Main Gate Lane 1 Exit", GateId = g1.Id, VendorModel = "Hikvision ANPR 4K Pro", CommunicationProtocol = "TCP/IP Webhook / Push", ConfiguredStatus = "Active", OnlineStatus = DeviceOnlineStatus.Online, SyncStatus = "Synced", IsSimulated = true, LastSeenAt = IstClock.Now },
                new Device { DeviceCode = "ANPR-G1-IN2", DeviceName = "Main Gate 1 ANPR (Lane 2 IN)", DeviceType = DeviceType.ANPRCamera, Direction = "IN", IpAddress = "192.168.1.103", Port = 8000, Location = "Main Gate Lane 2 Entry", GateId = g1.Id, VendorModel = "Hikvision ANPR 4K Pro", CommunicationProtocol = "TCP/IP Webhook / Push", ConfiguredStatus = "Active", OnlineStatus = DeviceOnlineStatus.Online, SyncStatus = "Synced", IsSimulated = true, LastSeenAt = IstClock.Now },
                new Device { DeviceCode = "ANPR-G1-OUT2", DeviceName = "Main Gate 1 ANPR (Lane 2 OUT)", DeviceType = DeviceType.ANPRCamera, Direction = "OUT", IpAddress = "192.168.1.104", Port = 8000, Location = "Main Gate Lane 2 Exit", GateId = g1.Id, VendorModel = "Hikvision ANPR 4K Pro", CommunicationProtocol = "TCP/IP Webhook / Push", ConfiguredStatus = "Active", OnlineStatus = DeviceOnlineStatus.Online, SyncStatus = "Synced", IsSimulated = true, LastSeenAt = IstClock.Now },
                new Device { DeviceCode = "BARRIER-CTRL-G1", DeviceName = "Boom Barrier Controller G1", DeviceType = DeviceType.BoomBarrierController, Direction = "Both", IpAddress = "192.168.1.110", Port = 2000, RelayChannel = "Relay 1", Location = "Main Gate Vehicle Barrier Post", GateId = g1.Id, VendorModel = "SEMAC / Mivanta MAC-D1", CommunicationProtocol = "SEMAC TCP Protocol", ConfiguredStatus = "Active", OnlineStatus = DeviceOnlineStatus.Online, SyncStatus = "Synced", IsSimulated = true, LastSeenAt = IstClock.Now },
                new Device { DeviceCode = "FACE-T1-MAIN", DeviceName = "Main Terminal Face Scanner", DeviceType = DeviceType.FaceTerminal, Direction = "IN", IpAddress = "192.168.1.105", Port = 7788, Location = "Personnel Turnstile 1", GateId = g1.Id, VendorModel = "Mivanta Bioface-MSD50K", CommunicationProtocol = "WebSocket Cloud Protocol", ConfiguredStatus = "Active", OnlineStatus = DeviceOnlineStatus.Online, SyncStatus = "Synced", IsSimulated = true, LastSeenAt = IstClock.Now }
            );
            await context.SaveChangesAsync();
        }

        // 6b. Ensure Lanes Table and seed default merged lanes
        try
        {
            await context.Database.ExecuteSqlRawAsync(@"
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Lanes')
                BEGIN
                    CREATE TABLE [Lanes] (
                        [Id] uniqueidentifier NOT NULL,
                        [LaneName] nvarchar(100) NOT NULL,
                        [Direction] nvarchar(max) NOT NULL,
                        [Location] nvarchar(max) NOT NULL,
                        [GateId] uniqueidentifier NULL,
                        [CameraIp] nvarchar(50) NOT NULL,
                        [CameraPort] int NOT NULL,
                        [CameraUsername] nvarchar(max) NULL,
                        [CameraPassword] nvarchar(max) NULL,
                        [ControllerIp] nvarchar(50) NOT NULL,
                        [ControllerPort] int NOT NULL,
                        [RelayChannel] nvarchar(max) NOT NULL,
                        [PulseDurationMs] int NOT NULL,
                        [OnlineStatus] nvarchar(max) NOT NULL,
                        [IsActive] bit NOT NULL,
                        [CreatedAt] datetimeoffset NOT NULL,
                        [CreatedBy] nvarchar(max) NULL,
                        [UpdatedAt] datetimeoffset NULL,
                        [UpdatedBy] nvarchar(max) NULL,
                        [IsDeleted] bit NOT NULL,
                        [DeletedAt] datetimeoffset NULL,
                        [DeletedBy] nvarchar(max) NULL,
                        CONSTRAINT [PK_Lanes] PRIMARY KEY ([Id])
                    );
                END
            ");
        }
        catch { }

        if (!await context.Lanes.AnyAsync())
        {
            var g1 = await context.Gates.FirstOrDefaultAsync(g => g.GateNumber == "G-01");
            context.Lanes.AddRange(
                new Lane
                {
                    LaneName = "Lane 1 (Entry)",
                    Direction = "IN",
                    Location = g1?.GateName ?? "Main Gate",
                    GateId = g1?.Id,
                    CameraIp = "192.168.1.101",
                    CameraPort = 8000,
                    CameraUsername = "admin",
                    CameraPassword = "admin",
                    ControllerIp = "192.168.1.110",
                    ControllerPort = 2000,
                    RelayChannel = "Relay 1",
                    PulseDurationMs = 1500,
                    OnlineStatus = "Online",
                    IsActive = true
                },
                new Lane
                {
                    LaneName = "Lane 1 (Exit)",
                    Direction = "OUT",
                    Location = g1?.GateName ?? "Main Gate",
                    GateId = g1?.Id,
                    CameraIp = "192.168.1.102",
                    CameraPort = 8000,
                    CameraUsername = "admin",
                    CameraPassword = "admin",
                    ControllerIp = "192.168.1.110",
                    ControllerPort = 2000,
                    RelayChannel = "Relay 1",
                    PulseDurationMs = 1500,
                    OnlineStatus = "Online",
                    IsActive = true
                },
                new Lane
                {
                    LaneName = "Lane 2 (Entry)",
                    Direction = "IN",
                    Location = g1?.GateName ?? "Main Gate",
                    GateId = g1?.Id,
                    CameraIp = "192.168.1.103",
                    CameraPort = 8000,
                    CameraUsername = "admin",
                    CameraPassword = "admin",
                    ControllerIp = "192.168.1.110",
                    ControllerPort = 2000,
                    RelayChannel = "Relay 2",
                    PulseDurationMs = 1500,
                    OnlineStatus = "Online",
                    IsActive = true
                },
                new Lane
                {
                    LaneName = "Lane 2 (Exit)",
                    Direction = "OUT",
                    Location = g1?.GateName ?? "Main Gate",
                    GateId = g1?.Id,
                    CameraIp = "192.168.1.104",
                    CameraPort = 8000,
                    CameraUsername = "admin",
                    CameraPassword = "admin",
                    ControllerIp = "192.168.1.110",
                    ControllerPort = 2000,
                    RelayChannel = "Relay 2",
                    PulseDurationMs = 1500,
                    OnlineStatus = "Online",
                    IsActive = true
                }
            );
            await context.SaveChangesAsync();
        }

        // 6c. Ensure Ranks, Appointments, VisitPurposes Tables
        try
        {
            await context.Database.ExecuteSqlRawAsync(@"
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Ranks')
                BEGIN
                    CREATE TABLE [Ranks] (
                        [Id] uniqueidentifier NOT NULL,
                        [RankCode] nvarchar(50) NOT NULL,
                        [RankName] nvarchar(100) NOT NULL,
                        [Category] nvarchar(50) NOT NULL,
                        [SeniorityOrder] int NOT NULL,
                        [IsActive] bit NOT NULL,
                        [Description] nvarchar(max) NULL,
                        [CreatedAt] datetimeoffset NOT NULL,
                        [CreatedBy] nvarchar(max) NULL,
                        [UpdatedAt] datetimeoffset NULL,
                        [UpdatedBy] nvarchar(max) NULL,
                        [IsDeleted] bit NOT NULL,
                        [DeletedAt] datetimeoffset NULL,
                        [DeletedBy] nvarchar(max) NULL,
                        CONSTRAINT [PK_Ranks] PRIMARY KEY ([Id])
                    );
                END

                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Appointments')
                BEGIN
                    CREATE TABLE [Appointments] (
                        [Id] uniqueidentifier NOT NULL,
                        [AppointmentCode] nvarchar(50) NOT NULL,
                        [AppointmentName] nvarchar(100) NOT NULL,
                        [Category] nvarchar(50) NOT NULL,
                        [SeniorityLevel] int NOT NULL,
                        [IsActive] bit NOT NULL,
                        [Description] nvarchar(max) NULL,
                        [CreatedAt] datetimeoffset NOT NULL,
                        [CreatedBy] nvarchar(max) NULL,
                        [UpdatedAt] datetimeoffset NULL,
                        [UpdatedBy] nvarchar(max) NULL,
                        [IsDeleted] bit NOT NULL,
                        [DeletedAt] datetimeoffset NULL,
                        [DeletedBy] nvarchar(max) NULL,
                        CONSTRAINT [PK_Appointments] PRIMARY KEY ([Id])
                    );
                END

                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'VisitPurposes')
                BEGIN
                    CREATE TABLE [VisitPurposes] (
                        [Id] uniqueidentifier NOT NULL,
                        [PurposeCode] nvarchar(50) NOT NULL,
                        [PurposeName] nvarchar(100) NOT NULL,
                        [Category] nvarchar(50) NOT NULL,
                        [RequiresEscort] bit NOT NULL,
                        [IsActive] bit NOT NULL,
                        [Description] nvarchar(max) NULL,
                        [CreatedAt] datetimeoffset NOT NULL,
                        [CreatedBy] nvarchar(max) NULL,
                        [UpdatedAt] datetimeoffset NULL,
                        [UpdatedBy] nvarchar(max) NULL,
                        [IsDeleted] bit NOT NULL,
                        [DeletedAt] datetimeoffset NULL,
                        [DeletedBy] nvarchar(max) NULL,
                        CONSTRAINT [PK_VisitPurposes] PRIMARY KEY ([Id])
                    );
                END
            ");
        }
        catch { }

        // Seed Ranks
        if (!await context.Ranks.AnyAsync())
        {
            context.Ranks.AddRange(
                new Rank { RankCode = "GEN", RankName = "General", Category = "Officers", SeniorityOrder = 1, IsActive = true, Description = "Chief of Army Staff / Apex Commander" },
                new Rank { RankCode = "LT GEN", RankName = "Lieutenant General", Category = "Officers", SeniorityOrder = 2, IsActive = true, Description = "Army Commander / Corps Commander" },
                new Rank { RankCode = "MAJ GEN", RankName = "Major General", Category = "Officers", SeniorityOrder = 3, IsActive = true, Description = "Divisional Commander" },
                new Rank { RankCode = "BRIG", RankName = "Brigadier", Category = "Officers", SeniorityOrder = 4, IsActive = true, Description = "Brigade Commander / Station Commander" },
                new Rank { RankCode = "COL", RankName = "Colonel", Category = "Officers", SeniorityOrder = 5, IsActive = true, Description = "Commanding Officer (CO)" },
                new Rank { RankCode = "LT COL", RankName = "Lieutenant Colonel", Category = "Officers", SeniorityOrder = 6, IsActive = true, Description = "Second-in-Command / Staff Officer" },
                new Rank { RankCode = "MAJ", RankName = "Major", Category = "Officers", SeniorityOrder = 7, IsActive = true, Description = "Company Commander" },
                new Rank { RankCode = "CAPT", RankName = "Captain", Category = "Officers", SeniorityOrder = 8, IsActive = true, Description = "Adjutant / Technical Officer" },
                new Rank { RankCode = "LT", RankName = "Lieutenant", Category = "Officers", SeniorityOrder = 9, IsActive = true, Description = "Platoon Commander" },
                new Rank { RankCode = "SM", RankName = "Subedar Major", Category = "JCO", SeniorityOrder = 10, IsActive = true, Description = "Senior JCO of Unit" },
                new Rank { RankCode = "SUB", RankName = "Subedar", Category = "JCO", SeniorityOrder = 11, IsActive = true, Description = "Junior Commissioned Officer" },
                new Rank { RankCode = "NB SUB", RankName = "Naib Subedar", Category = "JCO", SeniorityOrder = 12, IsActive = true, Description = "Junior Commissioned Officer" },
                new Rank { RankCode = "HAV", RankName = "Havildar", Category = "Other Ranks", SeniorityOrder = 13, IsActive = true, Description = "Non-Commissioned Officer (NCO)" },
                new Rank { RankCode = "NK", RankName = "Naik", Category = "Other Ranks", SeniorityOrder = 14, IsActive = true, Description = "Non-Commissioned Officer" },
                new Rank { RankCode = "L/NK", RankName = "Lance Naik", Category = "Other Ranks", SeniorityOrder = 15, IsActive = true, Description = "Junior NCO" },
                new Rank { RankCode = "SEP", RankName = "Sepoy / Soldier", Category = "Other Ranks", SeniorityOrder = 16, IsActive = true, Description = "Infantry / Services Personnel" },
                new Rank { RankCode = "CGO", RankName = "Civilian Gazetted Officer", Category = "Civilian", SeniorityOrder = 17, IsActive = true, Description = "MoD Civilian Officer" },
                new Rank { RankCode = "CIV", RankName = "Civilian Staff", Category = "Civilian", SeniorityOrder = 18, IsActive = true, Description = "Administrative / Support Staff" }
            );
            await context.SaveChangesAsync();
        }

        // Seed Appointments
        if (!await context.Appointments.AnyAsync())
        {
            context.Appointments.AddRange(
                new Appointment { AppointmentCode = "CO", AppointmentName = "Commanding Officer", Category = "Command", SeniorityLevel = 1, IsActive = true, Description = "Battalion / Station Commander" },
                new Appointment { AppointmentCode = "2IC", AppointmentName = "Second-in-Command", Category = "Command", SeniorityLevel = 2, IsActive = true, Description = "Deputy Battalion Commander" },
                new Appointment { AppointmentCode = "ADJ", AppointmentName = "Adjutant", Category = "Staff", SeniorityLevel = 3, IsActive = true, Description = "Principal Discipline & Security Staff" },
                new Appointment { AppointmentCode = "QM", AppointmentName = "Quartermaster", Category = "Logistics", SeniorityLevel = 4, IsActive = true, Description = "Stores, Rations & Equipment Custodian" },
                new Appointment { AppointmentCode = "OC", AppointmentName = "Company Commander", Category = "Command", SeniorityLevel = 5, IsActive = true, Description = "Officer Commanding Company" },
                new Appointment { AppointmentCode = "BSO", AppointmentName = "Base Security Officer", Category = "Security", SeniorityLevel = 6, IsActive = true, Description = "Perimeter & Automated Gate Security Head" },
                new Appointment { AppointmentCode = "BDO", AppointmentName = "Base Duty Officer", Category = "Security", SeniorityLevel = 7, IsActive = true, Description = "24/7 Security Operations Watch" },
                new Appointment { AppointmentCode = "SM", AppointmentName = "Subedar Major", Category = "Command", SeniorityLevel = 8, IsActive = true, Description = "Regimental Subedar Major" },
                new Appointment { AppointmentCode = "CHM", AppointmentName = "Company Havildar Major", Category = "Staff", SeniorityLevel = 9, IsActive = true, Description = "Company Drill & Attendance In-charge" },
                new Appointment { AppointmentCode = "SENTRY-CDR", AppointmentName = "Gate Sentry Commander", Category = "Security", SeniorityLevel = 10, IsActive = true, Description = "Gate Post NCO in charge of sentries" },
                new Appointment { AppointmentCode = "MTO", AppointmentName = "Mechanical Transport Officer", Category = "Logistics", SeniorityLevel = 11, IsActive = true, Description = "Fleet, Vehicles & Barrier Movement In-charge" },
                new Appointment { AppointmentCode = "STAFF", AppointmentName = "Administrative Staff", Category = "Administrative", SeniorityLevel = 12, IsActive = true, Description = "General administrative & office staff" }
            );
            await context.SaveChangesAsync();
        }

        // Seed Visit Purposes
        if (!await context.VisitPurposes.AnyAsync())
        {
            context.VisitPurposes.AddRange(
                new VisitPurpose { PurposeCode = "PUR-CONF", PurposeName = "Official Military Conference & Briefing", Category = "Official", RequiresEscort = false, IsActive = true, Description = "HQ Briefings and Joint Staff Meetings" },
                new VisitPurpose { PurposeCode = "PUR-AUDIT", PurposeName = "Operational Inspection & Security Audit", Category = "Official", RequiresEscort = true, IsActive = true, Description = "Command Level Inspections and Base Audits" },
                new VisitPurpose { PurposeCode = "PUR-MES", PurposeName = "MES Civil & Infrastructure Maintenance", Category = "Contractor", RequiresEscort = true, IsActive = true, Description = "Military Engineer Services Contractor Works" },
                new VisitPurpose { PurposeCode = "PUR-AMMO", PurposeName = "Ordnance & Equipment Delivery", Category = "Official", RequiresEscort = true, IsActive = true, Description = "Arms, Ammunition & Technical Stores Supply" },
                new VisitPurpose { PurposeCode = "PUR-ASC", PurposeName = "ASC Ration & Supply Convoy", Category = "Service", RequiresEscort = false, IsActive = true, Description = "Daily rations, fuel and supplies delivery" },
                new VisitPurpose { PurposeCode = "PUR-CSD", PurposeName = "CSD Canteen & Veteran Services", Category = "Personal", RequiresEscort = false, IsActive = true, Description = "Ex-servicemen welfare and canteen access" },
                new VisitPurpose { PurposeCode = "PUR-MED", PurposeName = "Base Hospital & Medical Facility", Category = "Personal", RequiresEscort = false, IsActive = true, Description = "Medical consultation and treatment" },
                new VisitPurpose { PurposeCode = "PUR-VEND", PurposeName = "Vendor & Commercial Contractor Work", Category = "Contractor", RequiresEscort = true, IsActive = true, Description = "Commercial civil contractors and technicians" },
                new VisitPurpose { PurposeCode = "PUR-FAM", PurposeName = "Family & Dependent Personal Visit", Category = "Personal", RequiresEscort = false, IsActive = true, Description = "Authorized visits to personnel residential quarters" }
            );
            await context.SaveChangesAsync();
        }

        // 7. Vehicles (Clean start - no dummy data)
        // 8. Visitors (Clean start - no dummy data)
        // 9. Employees (Clean start - no dummy data)

        // 10. System Settings
        if (!await context.SystemSettings.AnyAsync())
        {
            context.SystemSettings.AddRange(
                new SystemSetting { SettingKey = "Base.Name", SettingValue = "Western Command Garrison", Description = "Establishment / Base Name", Group = "General" },
                new SystemSetting { SettingKey = "Security.DefaultVisitorPassDays", SettingValue = "4", Description = "Default preset validity duration for visitors (Days)", Group = "Security" },
                new SystemSetting { SettingKey = "Security.RequireSupervisorApproval", SettingValue = "true", Description = "Require supervisor approval before visitor entry", Group = "Security" },
                new SystemSetting { SettingKey = "ANPR.PlateConfidenceThreshold", SettingValue = "0.85", Description = "Minimum OCR confidence required to trigger boom barrier", Group = "Device" },
                new SystemSetting { SettingKey = "Attendance.GracePeriodMinutes", SettingValue = "15", Description = "Grace minutes after shift start before late mark", Group = "Attendance" }
            );
            await context.SaveChangesAsync();
        }
    }
}
