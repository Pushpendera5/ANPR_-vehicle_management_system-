namespace VMFRAM.Domain.Constants;

public static class SystemPermissions
{
    // Dashboard & Monitoring
    public const string DashboardView = "dashboard:view";
    public const string MonitoringLive = "monitoring:live";
    public const string MonitoringOverride = "monitoring:override";

    // Visitors & Passes
    public const string VisitorsRead = "visitors:read";
    public const string VisitorsRegister = "visitors:register";
    public const string VisitorsApprove = "visitors:approve";
    public const string VisitorsCheckIn = "visitors:checkin";

    // Vehicles & Movements
    public const string VehiclesRead = "vehicles:read";
    public const string VehiclesWrite = "vehicles:write";
    public const string MovementsRecord = "movements:record";

    // Personnel & Attendance
    public const string EmployeesRead = "employees:read";
    public const string EmployeesWrite = "employees:write";
    public const string AttendanceRead = "attendance:read";
    public const string AttendanceCorrect = "attendance:correct";

    // Gate & Hardware Masters
    public const string MastersRead = "masters:read";
    public const string MastersWrite = "masters:write";
    public const string DevicesManage = "devices:manage";

    // Reports & Audits
    public const string ReportsView = "reports:view";
    public const string ReportsExport = "reports:export";
    public const string AuditView = "audit:view";

    // System Administration
    public const string UsersManage = "users:manage";
    public const string RolesManage = "roles:manage";
    public const string SettingsManage = "settings:manage";

    public static readonly List<PermissionItem> All = new()
    {
        // Dashboard & Live Control
        new(DashboardView, "View Command Dashboard", "Dashboard & Telemetry", "View real-time security dashboard analytics and live volume."),
        new(MonitoringLive, "View Live Gate Feeds", "Dashboard & Telemetry", "Watch live ANPR video and biometric terminal streams."),
        new(MonitoringOverride, "Manual Barrier Pulse Override", "Dashboard & Telemetry", "Trigger emergency boom barrier relay pulse directly."),

        // Visitor Management
        new(VisitorsRead, "View Visitors & Passes", "Visitor Management", "Browse registered visitors and gate pass records."),
        new(VisitorsRegister, "Register New Visitors", "Visitor Management", "Register new visitors and schedule host appointments."),
        new(VisitorsApprove, "Approve / Reject Clearances", "Visitor Management", "Grant or deny security clearance for visitors."),
        new(VisitorsCheckIn, "Gate Check-In & Check-Out", "Visitor Management", "Issue visitor passes at gates and record exits."),

        // Vehicle Management
        new(VehiclesRead, "View Vehicles Directory", "Vehicle Management", "Access vehicle registration records and details."),
        new(VehiclesWrite, "Register & Edit Vehicles", "Vehicle Management", "Add or modify authorised military & civilian vehicles."),
        new(MovementsRecord, "Record Vehicle Movements", "Vehicle Management", "Log manual or automated gate crossing events."),

        // Personnel Attendance
        new(EmployeesRead, "View Personnel Directory", "Personnel & Attendance", "View employee profiles, military ranks, and units."),
        new(EmployeesWrite, "Manage Personnel Records", "Personnel & Attendance", "Register personnel and enroll face biometrics."),
        new(AttendanceRead, "View Attendance Sessions", "Personnel & Attendance", "View shift attendance logs and daily muster rolls."),
        new(AttendanceCorrect, "Correct Attendance Records", "Personnel & Attendance", "Approve manual attendance regularisations."),

        // Masters & Hardware
        new(MastersRead, "View Masters Directory", "Hardware & Masters", "Read departments, ranks, gates, and lane mappings."),
        new(MastersWrite, "Manage Master Entities", "Hardware & Masters", "Add or update units, gates, and military ranks."),
        new(DevicesManage, "Configure Hardware Devices", "Hardware & Masters", "Map cameras, turnstiles, and SEMAC barrier controllers."),

        // Reports & Audits
        new(ReportsView, "View Intelligence Reports", "Reports & Audits", "Generate attendance, visitor, and vehicle summaries."),
        new(ReportsExport, "Export Reports (Excel/CSV)", "Reports & Audits", "Download encrypted surveillance and muster CSV exports."),
        new(AuditView, "View System Audit Logs", "Reports & Audits", "Review immutable security audit trails and change logs."),

        // Administration
        new(UsersManage, "Manage System Users", "System Administration", "Create, edit, reset passwords, and toggle operator accounts."),
        new(RolesManage, "Manage Roles & Permissions", "System Administration", "Configure security roles and assign granular privileges."),
        new(SettingsManage, "Modify System Parameters", "System Administration", "Adjust barrier timeout intervals and confidence thresholds.")
    };
}

public record PermissionItem(string Code, string Name, string Category, string Description);
