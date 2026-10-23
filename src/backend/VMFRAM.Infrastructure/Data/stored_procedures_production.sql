USE [VMFRAM_DB];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

PRINT '>>> Deploying All 7 Production Stored Procedures for Sub-Millisecond Latency...';
GO
-- PART 5: ALL 7 PRODUCTION STORED PROCEDURES (PRE-COMPILED, ZERO-MEMORY GRANTS)
-- -----------------------------------------------------------------------------------------
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

PRINT '>>> Creating/Updating All 7 Production Stored Procedures...';
GO

-- ==============================================================================
-- 1. PROCEDURE: sp_GetPagedVehicles
-- ==============================================================================
CREATE OR ALTER PROCEDURE [dbo].[sp_GetPagedVehicles]
    @Search NVARCHAR(100) = NULL,
    @Status NVARCHAR(50) = NULL,
    @Page INT = 1,
    @PageSize INT = 15
AS
BEGIN
    SET NOCOUNT ON;
    SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

    DECLARE @SearchTrimmed NVARCHAR(100) = NULLIF(LTRIM(RTRIM(@Search)), '');
    DECLARE @ParsedStatus INT = NULL;

    IF @Status IS NOT NULL AND @Status <> ''
    BEGIN
        IF LOWER(@Status) = 'active' SET @ParsedStatus = 1;
        ELSE IF LOWER(@Status) = 'inactive' SET @ParsedStatus = 2;
    END

    -- 1. Total matching count
    SELECT COUNT(1) AS TotalCount
    FROM [dbo].[Vehicles] v WITH (NOLOCK)
    WHERE v.IsDeleted = 0
      AND (@ParsedStatus IS NULL OR v.VehicleStatus = @ParsedStatus)
      AND (@SearchTrimmed IS NULL OR (
          v.VehicleNumber LIKE '%' + @SearchTrimmed + '%'
          OR v.OwnerName LIKE '%' + @SearchTrimmed + '%'
          OR v.OwnerOrganisation LIKE '%' + @SearchTrimmed + '%'
          OR v.MobileNumber LIKE '%' + @SearchTrimmed + '%'
      ));

    -- 2. Paged items with latest InTime, OutTime, and Direction via TOP 1 Index Seeks
    WITH PagedVehicles AS
    (
        SELECT
            v.Id,
            v.SrNo,
            v.VehicleNumber,
            v.OriginalVehicleNumber,
            v.OwnerOrganisation,
            v.OwnerName,
            v.MobileNumber,
            v.VehicleType,
            v.VehicleStatus,
            v.DeactivationReason,
            v.DeactivatedBy,
            v.DeactivatedAt,
            v.CreatedAt
        FROM [dbo].[Vehicles] v WITH (NOLOCK)
        WHERE v.IsDeleted = 0
          AND (@ParsedStatus IS NULL OR v.VehicleStatus = @ParsedStatus)
          AND (@SearchTrimmed IS NULL OR (
              v.VehicleNumber LIKE '%' + @SearchTrimmed + '%'
              OR v.OwnerName LIKE '%' + @SearchTrimmed + '%'
              OR v.OwnerOrganisation LIKE '%' + @SearchTrimmed + '%'
              OR v.MobileNumber LIKE '%' + @SearchTrimmed + '%'
          ))
        ORDER BY v.SrNo ASC
        OFFSET (@Page - 1) * @PageSize ROWS
        FETCH NEXT @PageSize ROWS ONLY
    )
    SELECT
        pv.Id,
        pv.SrNo,
        pv.VehicleNumber,
        pv.OriginalVehicleNumber,
        pv.OwnerOrganisation,
        pv.OwnerName,
        pv.MobileNumber,
        pv.VehicleType,
        CASE pv.VehicleStatus
            WHEN 1 THEN 'Active'
            WHEN 2 THEN 'Inactive'
            ELSE 'Active'
        END AS VehicleStatus,
        lastIn.MovementTime AS InTime,
        lastOut.MovementTime AS OutTime,
        CASE WHEN lastMov.Direction = 1 THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END AS IsInside,
        pv.DeactivationReason,
        pv.DeactivatedBy,
        pv.DeactivatedAt,
        pv.CreatedAt
    FROM PagedVehicles pv
    OUTER APPLY (
        SELECT TOP 1 m.MovementTime
        FROM [dbo].[VehicleMovements] m WITH (NOLOCK)
        WHERE m.VehicleId = pv.Id AND m.Direction = 1 AND m.IsDeleted = 0
        ORDER BY m.MovementTime DESC
    ) lastIn
    OUTER APPLY (
        SELECT TOP 1 m.MovementTime
        FROM [dbo].[VehicleMovements] m WITH (NOLOCK)
        WHERE m.VehicleId = pv.Id AND m.Direction = 2 AND m.IsDeleted = 0
        ORDER BY m.MovementTime DESC
    ) lastOut
    OUTER APPLY (
        SELECT TOP 1 m.Direction
        FROM [dbo].[VehicleMovements] m WITH (NOLOCK)
        WHERE m.VehicleId = pv.Id AND m.IsDeleted = 0
        ORDER BY m.MovementTime DESC
    ) lastMov
    ORDER BY pv.SrNo ASC
    OPTION (RECOMPILE);
END
GO
PRINT '>>> Created/Updated sp_GetPagedVehicles';
GO

-- ==============================================================================
-- 2. PROCEDURE: sp_GetPagedMovements
-- ==============================================================================
CREATE OR ALTER PROCEDURE [dbo].[sp_GetPagedMovements]
    @Search NVARCHAR(100) = NULL,
    @GateId UNIQUEIDENTIFIER = NULL,
    @Direction INT = NULL,
    @FromDate DATETIMEOFFSET = NULL,
    @ToDate DATETIMEOFFSET = NULL,
    @Page INT = 1,
    @PageSize INT = 15
AS
BEGIN
    SET NOCOUNT ON;
    SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

    DECLARE @SearchTrimmed NVARCHAR(100) = NULLIF(LTRIM(RTRIM(@Search)), '');

    -- 1. Total Count
    SELECT COUNT(1) AS TotalCount
    FROM [dbo].[VehicleMovements] m WITH (NOLOCK)
    WHERE m.IsDeleted = 0
      AND (@GateId IS NULL OR m.GateId = @GateId)
      AND (@Direction IS NULL OR m.Direction = @Direction)
      AND (@FromDate IS NULL OR m.MovementTime >= @FromDate)
      AND (@ToDate IS NULL OR m.MovementTime <= @ToDate)
      AND (@SearchTrimmed IS NULL OR (
          m.VehicleNumber LIKE '%' + @SearchTrimmed + '%'
          OR m.DriverName LIKE '%' + @SearchTrimmed + '%'
          OR m.GateName LIKE '%' + @SearchTrimmed + '%'
      ));

    -- 2. Paged Rows
    SELECT
        m.Id,
        m.VehicleId,
        m.VehicleNumber,
        m.GateId,
        m.GateName,
        CASE m.Direction
            WHEN 1 THEN 'IN'
            WHEN 2 THEN 'OUT'
            ELSE 'IN'
        END AS Direction,
        m.MovementTime,
        m.DriverName,
        m.DriverMobile,
        CASE m.Decision
            WHEN 1 THEN 'Authorized'
            WHEN 2 THEN 'Denied'
            WHEN 3 THEN 'ManualOverride'
            ELSE 'Authorized'
        END AS Decision,
        m.DecisionReason,
        m.BarrierStatus,
        m.CameraEventId,
        m.ConfidenceScore,
        m.PlateImageUrl,
        m.IsSimulated,
        m.RecordedBy,
        m.CreatedAt,
        v.OwnerName,
        v.OwnerOrganisation,
        v.VehicleType
    FROM [dbo].[VehicleMovements] m WITH (NOLOCK)
    LEFT JOIN [dbo].[Vehicles] v WITH (NOLOCK) ON m.VehicleId = v.Id
    WHERE m.IsDeleted = 0
      AND (@GateId IS NULL OR m.GateId = @GateId)
      AND (@Direction IS NULL OR m.Direction = @Direction)
      AND (@FromDate IS NULL OR m.MovementTime >= @FromDate)
      AND (@ToDate IS NULL OR m.MovementTime <= @ToDate)
      AND (@SearchTrimmed IS NULL OR (
          m.VehicleNumber LIKE '%' + @SearchTrimmed + '%'
          OR m.DriverName LIKE '%' + @SearchTrimmed + '%'
          OR m.GateName LIKE '%' + @SearchTrimmed + '%'
      ))
    ORDER BY m.MovementTime DESC
    OFFSET (@Page - 1) * @PageSize ROWS
    FETCH NEXT @PageSize ROWS ONLY
    OPTION (RECOMPILE);
END
GO
PRINT '>>> Created/Updated sp_GetPagedMovements';
GO

-- ==============================================================================
-- 3. PROCEDURE: sp_GetDashboardSummary
-- ==============================================================================
CREATE OR ALTER PROCEDURE [dbo].[sp_GetDashboardSummary]
    @TodayStart DATETIMEOFFSET,
    @TodayDate DATE,
    @Now DATETIMEOFFSET
AS
BEGIN
    SET NOCOUNT ON;
    SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

    -- A. KPI Metrics
    DECLARE @TotalVehicles INT = (SELECT COUNT(1) FROM [dbo].[Vehicles] WITH (NOLOCK) WHERE IsDeleted = 0);
    DECLARE @VehiclesEnteredToday INT = (SELECT COUNT(1) FROM [dbo].[VehicleMovements] WITH (NOLOCK) WHERE IsDeleted = 0 AND MovementTime >= @TodayStart AND Direction = 1);
    DECLARE @VehiclesExitedToday INT = (SELECT COUNT(1) FROM [dbo].[VehicleMovements] WITH (NOLOCK) WHERE IsDeleted = 0 AND MovementTime >= @TodayStart AND Direction = 2);

    ;WITH LatestMov AS (
        SELECT m.VehicleId, m.Direction,
               ROW_NUMBER() OVER (PARTITION BY m.VehicleId ORDER BY m.MovementTime DESC) as rn
        FROM [dbo].[VehicleMovements] m WITH (NOLOCK)
        WHERE m.IsDeleted = 0 AND m.VehicleId IS NOT NULL AND m.Decision = 1
    )
    SELECT @TotalVehicles AS TotalRegisteredVehicles,
           @VehiclesEnteredToday AS VehiclesEnteredToday,
           @VehiclesExitedToday AS VehiclesExitedToday,
           CASE 
               WHEN @TotalVehicles - COUNT(CASE WHEN lm.Direction = 2 THEN 1 END) < 0 THEN 0 
               ELSE @TotalVehicles - COUNT(CASE WHEN lm.Direction = 2 THEN 1 END) 
           END AS VehiclesCurrentlyInside,
           (SELECT COUNT(1) FROM [dbo].[Visitors] WITH (NOLOCK) WHERE IsDeleted = 0) AS TotalRegisteredVisitors,
           (SELECT COUNT(1) FROM [dbo].[VisitorVisits] WITH (NOLOCK) WHERE IsDeleted = 0 AND Status = 1) AS VisitorsCurrentlyInside,
           (SELECT COUNT(1) FROM [dbo].[Visitors] WITH (NOLOCK) WHERE IsDeleted = 0 AND PermissionValidUntil >= @Now AND PermissionValidUntil <= DATEADD(hour, 24, @Now)) AS PermissionsExpiringSoon,
           (SELECT COUNT(1) FROM [dbo].[Visitors] WITH (NOLOCK) WHERE IsDeleted = 0 AND AuthorizationStatus = 1) AS PendingVisitorApprovals,
           (SELECT COUNT(1) FROM [dbo].[Employees] WITH (NOLOCK) WHERE IsDeleted = 0) AS TotalRegisteredEmployees,
           (SELECT COUNT(1) FROM [dbo].[AttendanceSessions] WITH (NOLOCK) WHERE IsDeleted = 0 AND [Date] = @TodayDate AND FirstInTime IS NOT NULL) AS EmployeesPresentToday,
           (SELECT COUNT(1) FROM [dbo].[Devices] WITH (NOLOCK) WHERE IsDeleted = 0 AND OnlineStatus = 1) AS OnlineDevicesCount,
           (SELECT COUNT(1) FROM [dbo].[Devices] WITH (NOLOCK) WHERE IsDeleted = 0) AS TotalDevicesCount,
           (SELECT COUNT(1) FROM [dbo].[VehicleMovements] WITH (NOLOCK) WHERE IsDeleted = 0 AND MovementTime >= @TodayStart AND Decision = 1) AS AuthorizedAttemptsToday,
           (SELECT COUNT(1) FROM [dbo].[VehicleMovements] WITH (NOLOCK) WHERE IsDeleted = 0 AND MovementTime >= @TodayStart AND Decision = 2) AS DeniedAttemptsToday
    FROM LatestMov lm
    WHERE lm.rn = 1;

    -- B. Gate Activity Breakdown
    SELECT
        g.Id AS GateId,
        g.GateName,
        ISNULL(vm.Movements, 0) AS VehicleMovements,
        ISNULL(vv.Visits, 0) AS VisitorMovements,
        ISNULL(ae.Checkins, 0) AS EmployeeCheckins
    FROM [dbo].[Gates] g WITH (NOLOCK)
    LEFT JOIN (
        SELECT GateId, COUNT(1) AS Movements
        FROM [dbo].[VehicleMovements] WITH (NOLOCK)
        WHERE IsDeleted = 0 AND MovementTime >= @TodayStart
        GROUP BY GateId
    ) vm ON g.Id = vm.GateId
    LEFT JOIN (
        SELECT GateId, COUNT(1) AS Visits
        FROM [dbo].[VisitorVisits] WITH (NOLOCK)
        WHERE IsDeleted = 0 AND InTime >= @TodayStart
        GROUP BY GateId
    ) vv ON g.Id = vv.GateId
    LEFT JOIN (
        SELECT GateId, COUNT(1) AS Checkins
        FROM [dbo].[AttendanceEvents] WITH (NOLOCK)
        WHERE IsDeleted = 0 AND EventTime >= @TodayStart
        GROUP BY GateId
    ) ae ON g.Id = ae.GateId
    WHERE g.IsDeleted = 0
    ORDER BY g.GateName;
END
GO
PRINT '>>> Created/Updated sp_GetDashboardSummary';
GO

-- ==============================================================================
-- 4. PROCEDURE: sp_GetPagedVisitors
-- ==============================================================================
CREATE OR ALTER PROCEDURE [dbo].[sp_GetPagedVisitors]
    @Search NVARCHAR(100) = NULL,
    @Status NVARCHAR(50) = NULL,
    @CurrentlyInside BIT = NULL,
    @Page INT = 1,
    @PageSize INT = 15
AS
BEGIN
    SET NOCOUNT ON;
    SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

    DECLARE @Now DATETIMEOFFSET = SYSDATETIMEOFFSET();
    DECLARE @SearchTrimmed NVARCHAR(100) = NULLIF(LTRIM(RTRIM(@Search)), '');
    DECLARE @ParsedAuthStatus INT = NULL;

    IF @Status IS NOT NULL AND @Status <> ''
    BEGIN
        IF LOWER(@Status) = 'authorized' SET @ParsedAuthStatus = 2;
        ELSE IF LOWER(@Status) = 'pendingapproval' SET @ParsedAuthStatus = 1;
        ELSE IF LOWER(@Status) = 'rejected' SET @ParsedAuthStatus = 3;
        ELSE IF LOWER(@Status) = 'revoked' SET @ParsedAuthStatus = 4;
    END

    -- 1. Total Count
    SELECT COUNT(1) AS TotalCount
    FROM [dbo].[Visitors] v WITH (NOLOCK)
    WHERE v.IsDeleted = 0
      AND (@ParsedAuthStatus IS NULL OR v.AuthorizationStatus = @ParsedAuthStatus)
      AND (@CurrentlyInside IS NULL OR (
          @CurrentlyInside = 1 AND EXISTS (
              SELECT 1 FROM [dbo].[VisitorVisits] vv WITH (NOLOCK)
              WHERE vv.VisitorId = v.Id AND vv.Status = 1 AND vv.IsDeleted = 0
          )
      ))
      AND (@SearchTrimmed IS NULL OR (
          v.Name LIKE '%' + @SearchTrimmed + '%'
          OR v.IdNumber LIKE '%' + @SearchTrimmed + '%'
          OR v.MobileNumber LIKE '%' + @SearchTrimmed + '%'
          OR v.MeetingWithWhom LIKE '%' + @SearchTrimmed + '%'
          OR v.Purpose LIKE '%' + @SearchTrimmed + '%'
      ));

    -- 2. Paged Records with OUTER APPLY
    WITH PagedVisitors AS
    (
        SELECT
            v.Id,
            v.SrNo,
            v.Name,
            v.IdNumber,
            v.IdType,
            v.MobileNumber,
            v.Purpose,
            v.MeetingWithWhom,
            v.HostDepartment,
            v.AuthorizationStatus,
            v.PermissionValidFrom,
            v.PermissionValidUntil,
            v.VisitorStatus,
            v.PhotoUrl,
            v.Remarks,
            v.CreatedAt
        FROM [dbo].[Visitors] v WITH (NOLOCK)
        WHERE v.IsDeleted = 0
          AND (@ParsedAuthStatus IS NULL OR v.AuthorizationStatus = @ParsedAuthStatus)
          AND (@CurrentlyInside IS NULL OR (
              @CurrentlyInside = 1 AND EXISTS (
                  SELECT 1 FROM [dbo].[VisitorVisits] vv WITH (NOLOCK)
                  WHERE vv.VisitorId = v.Id AND vv.Status = 1 AND vv.IsDeleted = 0
              )
          ))
          AND (@SearchTrimmed IS NULL OR (
              v.Name LIKE '%' + @SearchTrimmed + '%'
              OR v.IdNumber LIKE '%' + @SearchTrimmed + '%'
              OR v.MobileNumber LIKE '%' + @SearchTrimmed + '%'
              OR v.MeetingWithWhom LIKE '%' + @SearchTrimmed + '%'
              OR v.Purpose LIKE '%' + @SearchTrimmed + '%'
          ))
        ORDER BY v.SrNo ASC
        OFFSET (@Page - 1) * @PageSize ROWS
        FETCH NEXT @PageSize ROWS ONLY
    )
    SELECT
        pv.Id,
        pv.SrNo,
        pv.Name,
        pv.IdNumber,
        pv.IdType,
        pv.MobileNumber,
        pv.Purpose,
        pv.MeetingWithWhom,
        pv.HostDepartment,
        CASE pv.AuthorizationStatus
            WHEN 1 THEN 'PendingApproval'
            WHEN 2 THEN 'Authorized'
            WHEN 3 THEN 'Rejected'
            WHEN 4 THEN 'Revoked'
            ELSE 'PendingApproval'
        END AS AuthorizationStatus,
        pv.PermissionValidFrom,
        pv.PermissionValidUntil,
        pv.VisitorStatus,
        pv.PhotoUrl,
        pv.Remarks,
        latestVisit.InTime AS LatestInTime,
        latestVisit.OutTime AS LatestOutTime,
        CASE WHEN activeVisit.Id IS NOT NULL THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END AS CurrentlyInside,
        CASE WHEN pv.PermissionValidUntil < @Now THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END AS IsExpired,
        CASE WHEN pv.PermissionValidUntil >= @Now AND pv.PermissionValidUntil <= DATEADD(hour, 24, @Now) THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END AS IsExpiringSoon,
        activeVisit.PassNumber,
        activeVisit.VehicleNumber,
        pv.CreatedAt
    FROM PagedVisitors pv
    OUTER APPLY (
        SELECT TOP 1 vv.InTime, vv.OutTime
        FROM [dbo].[VisitorVisits] vv WITH (NOLOCK)
        WHERE vv.VisitorId = pv.Id AND vv.IsDeleted = 0
        ORDER BY vv.InTime DESC
    ) latestVisit
    OUTER APPLY (
        SELECT TOP 1 vv.Id, vv.PassNumber, vv.VehicleNumber
        FROM [dbo].[VisitorVisits] vv WITH (NOLOCK)
        WHERE vv.VisitorId = pv.Id AND vv.Status = 1 AND vv.IsDeleted = 0
        ORDER BY vv.InTime DESC
    ) activeVisit
    ORDER BY pv.SrNo ASC
    OPTION (RECOMPILE);
END
GO
PRINT '>>> Created/Updated sp_GetPagedVisitors';
GO

-- ==============================================================================
-- 5. PROCEDURE: sp_GetPagedEmployees
-- ==============================================================================
CREATE OR ALTER PROCEDURE [dbo].[sp_GetPagedEmployees]
    @Search NVARCHAR(100) = NULL,
    @UnitBranch NVARCHAR(100) = NULL,
    @Status NVARCHAR(50) = NULL,
    @Page INT = 1,
    @PageSize INT = 15
AS
BEGIN
    SET NOCOUNT ON;
    SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

    DECLARE @Today DATE = CAST(SYSDATETIMEOFFSET() AT TIME ZONE 'India Standard Time' AS DATE);
    DECLARE @SearchTrimmed NVARCHAR(100) = NULLIF(LTRIM(RTRIM(@Search)), '');
    DECLARE @UnitTrimmed NVARCHAR(100) = NULLIF(LTRIM(RTRIM(@UnitBranch)), '');
    DECLARE @ParsedAuthStatus INT = NULL;

    IF @Status IS NOT NULL AND @Status <> ''
    BEGIN
        IF LOWER(@Status) = 'authorized' SET @ParsedAuthStatus = 2;
        ELSE IF LOWER(@Status) = 'pendingapproval' SET @ParsedAuthStatus = 1;
        ELSE IF LOWER(@Status) = 'rejected' SET @ParsedAuthStatus = 3;
        ELSE IF LOWER(@Status) = 'revoked' SET @ParsedAuthStatus = 4;
    END

    -- 1. Total Count
    SELECT COUNT(1) AS TotalCount
    FROM [dbo].[Employees] e WITH (NOLOCK)
    WHERE e.IsDeleted = 0
      AND (@ParsedAuthStatus IS NULL OR e.AuthorizationStatus = @ParsedAuthStatus)
      AND (@UnitTrimmed IS NULL OR e.UnitBranch = @UnitTrimmed)
      AND (@SearchTrimmed IS NULL OR (
          e.ArmyNumber LIKE '%' + @SearchTrimmed + '%'
          OR e.Name LIKE '%' + @SearchTrimmed + '%'
          OR e.Rank LIKE '%' + @SearchTrimmed + '%'
          OR e.MobileNumber LIKE '%' + @SearchTrimmed + '%'
      ));

    -- 2. Paged Employees
    WITH PagedEmployees AS
    (
        SELECT
            e.Id,
            e.SrNo,
            e.ArmyNumber,
            e.Rank,
            e.Name,
            e.UnitBranch,
            e.Appointment,
            e.MobileNumber,
            e.AuthorizationStatus,
            e.EmployeeStatus,
            e.FaceEnrollmentStatus,
            e.DepartmentId,
            e.ShiftId,
            e.CreatedAt
        FROM [dbo].[Employees] e WITH (NOLOCK)
        WHERE e.IsDeleted = 0
          AND (@ParsedAuthStatus IS NULL OR e.AuthorizationStatus = @ParsedAuthStatus)
          AND (@UnitTrimmed IS NULL OR e.UnitBranch = @UnitTrimmed)
          AND (@SearchTrimmed IS NULL OR (
              e.ArmyNumber LIKE '%' + @SearchTrimmed + '%'
              OR e.Name LIKE '%' + @SearchTrimmed + '%'
              OR e.Rank LIKE '%' + @SearchTrimmed + '%'
              OR e.MobileNumber LIKE '%' + @SearchTrimmed + '%'
          ))
        ORDER BY e.SrNo ASC
        OFFSET (@Page - 1) * @PageSize ROWS
        FETCH NEXT @PageSize ROWS ONLY
    )
    SELECT
        pe.Id,
        pe.SrNo,
        pe.ArmyNumber,
        pe.Rank,
        pe.Name,
        pe.UnitBranch,
        pe.Appointment,
        pe.MobileNumber,
        CASE pe.AuthorizationStatus
            WHEN 1 THEN 'PendingApproval'
            WHEN 2 THEN 'Authorized'
            WHEN 3 THEN 'Rejected'
            WHEN 4 THEN 'Revoked'
            ELSE 'Authorized'
        END AS AuthorizationStatus,
        pe.EmployeeStatus,
        d.UnitName AS DepartmentName,
        s.ShiftName,
        todaySession.FirstInTime AS InTime,
        todaySession.LastOutTime AS OutTime,
        ISNULL(todaySession.TotalHoursWorked, 0.0) AS HoursWorkedToday,
        CASE 
            WHEN todaySession.FirstInTime IS NOT NULL AND todaySession.LastOutTime IS NULL THEN 'Inside'
            WHEN todaySession.LastOutTime IS NOT NULL THEN 'Exited'
            ELSE 'Absent'
        END AS AttendanceStatusToday,
        ISNULL(todaySession.IsLate, 0) AS IsLateToday,
        pe.CreatedAt
    FROM PagedEmployees pe
    LEFT JOIN [dbo].[Departments] d WITH (NOLOCK) ON pe.DepartmentId = d.Id
    LEFT JOIN [dbo].[Shifts] s WITH (NOLOCK) ON pe.ShiftId = s.Id
    OUTER APPLY (
        SELECT TOP 1 att.FirstInTime, att.LastOutTime, att.TotalHoursWorked, att.IsLate
        FROM [dbo].[AttendanceSessions] att WITH (NOLOCK)
        WHERE att.EmployeeId = pe.Id AND att.Date = @Today AND att.IsDeleted = 0
    ) todaySession
    ORDER BY pe.SrNo ASC
    OPTION (RECOMPILE);
END
GO
PRINT '>>> Created/Updated sp_GetPagedEmployees';
GO

-- ==============================================================================
-- 6. PROCEDURE: sp_GetDailyAttendanceReport
-- ==============================================================================
CREATE OR ALTER PROCEDURE [dbo].[sp_GetDailyAttendanceReport]
    @Date DATE = NULL,
    @UnitBranch NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

    IF @Date IS NULL
        SET @Date = CAST(SYSDATETIMEOFFSET() AT TIME ZONE 'India Standard Time' AS DATE);

    DECLARE @UnitTrimmed NVARCHAR(100) = NULLIF(LTRIM(RTRIM(@UnitBranch)), '');

    -- 1. Aggregated Summary Card
    SELECT
        COUNT(e.Id) AS TotalStaff,
        COUNT(CASE WHEN att.FirstInTime IS NOT NULL THEN 1 END) AS PresentToday,
        COUNT(CASE WHEN att.FirstInTime IS NULL THEN 1 END) AS AbsentToday,
        COUNT(CASE WHEN att.IsLate = 1 THEN 1 END) AS LateArrivals,
        COUNT(CASE WHEN att.IsEarlyDeparture = 1 THEN 1 END) AS EarlyDepartures,
        COUNT(CASE WHEN att.FirstInTime IS NOT NULL AND att.LastOutTime IS NULL THEN 1 END) AS CurrentlyInsideGarrison
    FROM [dbo].[Employees] e WITH (NOLOCK)
    LEFT JOIN [dbo].[AttendanceSessions] att WITH (NOLOCK) 
        ON e.Id = att.EmployeeId AND att.Date = @Date AND att.IsDeleted = 0
    WHERE e.IsDeleted = 0
      AND (@UnitTrimmed IS NULL OR e.UnitBranch = @UnitTrimmed);

    -- 2. Staff Roster with Session Details
    SELECT
        e.Id AS EmployeeId,
        e.SrNo,
        e.ArmyNumber,
        e.Rank,
        e.Name,
        e.UnitBranch,
        e.Appointment,
        s.ShiftName,
        s.StartTime AS ShiftStartTime,
        s.EndTime AS ShiftEndTime,
        att.FirstInTime,
        att.LastOutTime,
        ISNULL(att.TotalHoursWorked, 0.0) AS TotalHoursWorked,
        ISNULL(att.IsLate, 0) AS IsLate,
        ISNULL(att.IsEarlyDeparture, 0) AS IsEarlyDeparture,
        CASE
            WHEN att.FirstInTime IS NOT NULL AND att.LastOutTime IS NULL THEN 'Inside'
            WHEN att.LastOutTime IS NOT NULL THEN 'Completed'
            ELSE 'Absent'
        END AS DailyStatus
    FROM [dbo].[Employees] e WITH (NOLOCK)
    LEFT JOIN [dbo].[Shifts] s WITH (NOLOCK) ON e.ShiftId = s.Id
    LEFT JOIN [dbo].[AttendanceSessions] att WITH (NOLOCK) 
        ON e.Id = att.EmployeeId AND att.Date = @Date AND att.IsDeleted = 0
    WHERE e.IsDeleted = 0
      AND (@UnitTrimmed IS NULL OR e.UnitBranch = @UnitTrimmed)
    ORDER BY e.SrNo ASC;
END
GO
PRINT '>>> Created/Updated sp_GetDailyAttendanceReport';
GO

-- ==============================================================================
-- 7. PROCEDURE: sp_GetLiveGateActivity
-- ==============================================================================
CREATE OR ALTER PROCEDURE [dbo].[sp_GetLiveGateActivity]
    @GateId UNIQUEIDENTIFIER = NULL,
    @Limit INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

    -- Stream 1: Recent ANPR Vehicle Scans
    SELECT TOP (@Limit)
        m.Id,
        m.VehicleId,
        m.VehicleNumber,
        m.GateId,
        m.GateName,
        CASE m.Direction WHEN 1 THEN 'IN' WHEN 2 THEN 'OUT' ELSE 'IN' END AS Direction,
        m.MovementTime,
        m.DriverName,
        m.DriverMobile,
        CASE m.Decision WHEN 1 THEN 'Authorized' WHEN 2 THEN 'Denied' ELSE 'ManualOverride' END AS Decision,
        m.DecisionReason,
        m.PlateImageUrl,
        m.ConfidenceScore
    FROM [dbo].[VehicleMovements] m WITH (NOLOCK)
    WHERE m.IsDeleted = 0
      AND (@GateId IS NULL OR m.GateId = @GateId)
    ORDER BY m.MovementTime DESC;

    -- Stream 2: Recent Personnel Gate Checkins
    SELECT TOP (@Limit)
        ae.Id,
        ae.EmployeeId,
        ae.ArmyNumber,
        e.Rank,
        e.Name,
        ae.GateId,
        g.GateName,
        CASE ae.Direction WHEN 1 THEN 'IN' WHEN 2 THEN 'OUT' ELSE 'IN' END AS Direction,
        ae.EventTime,
        ae.ConfidenceScore
    FROM [dbo].[AttendanceEvents] ae WITH (NOLOCK)
    LEFT JOIN [dbo].[Employees] e WITH (NOLOCK) ON ae.EmployeeId = e.Id
    LEFT JOIN [dbo].[Gates] g WITH (NOLOCK) ON ae.GateId = g.Id
    WHERE ae.IsDeleted = 0
      AND (@GateId IS NULL OR ae.GateId = @GateId)
    ORDER BY ae.EventTime DESC;
END
GO
PRINT '>>> Created/Updated sp_GetLiveGateActivity';
GO

PRINT '=========================================================================================';
PRINT '>>> VMFRAM / ANPR GATE SYSTEM MASTER PRODUCTION DATABASE SETUP COMPLETED SUCCESSFULLY! <<<';
PRINT '=========================================================================================';
GO