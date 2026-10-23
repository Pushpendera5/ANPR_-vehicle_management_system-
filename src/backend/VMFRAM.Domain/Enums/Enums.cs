namespace VMFRAM.Domain.Enums;

public enum VehicleStatus
{
    Active = 1,
    Inactive = 2
}

public enum VisitorAuthorizationStatus
{
    Pending = 1,
    Authorized = 2,
    Unauthorized = 3,
    Rejected = 4,
    Expired = 5
}

public enum VisitorVisitStatus
{
    Inside = 1,
    Completed = 2,
    Overstayed = 3,
    Denied = 4
}

public enum ApprovalStatus
{
    Pending = 1,
    Approved = 2,
    Rejected = 3
}

public enum EmployeeAuthorizationStatus
{
    Authorized = 1,
    Unauthorized = 2
}

public enum FaceEnrollmentStatus
{
    NotEnrolled = 0,
    Enrolled = 1,
    SyncPending = 2,
    SyncFailed = 3
}

public enum AttendanceStatus
{
    Present = 1,
    Late = 2,
    EarlyDeparture = 3,
    MissingOut = 4,
    Absent = 5,
    HalfDay = 6
}

public enum MovementDirection
{
    IN = 1,
    OUT = 2
}

public enum DeviceType
{
    ANPRCamera = 1,
    FaceTerminal = 2,
    BoomBarrierController = 3
}

public enum DeviceOnlineStatus
{
    Online = 1,
    Offline = 2,
    Degraded = 3
}

public enum BarrierCommandType
{
    Open = 1,
    Close = 2,
    KeepOpen = 3,
    Lock = 4
}

public enum AccessDecision
{
    Authorized = 1,
    Denied = 2,
    ManualOverride = 3
}
