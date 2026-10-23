USE [VMFRAM_DB];
GO

PRINT '>>> Applying Database Engine Optimizations for Sub-Millisecond Latency...';

-- 1. Enable Non-Blocking Read Committed Snapshot Isolation (No lock contention)
IF (SELECT is_read_committed_snapshot_on FROM sys.databases WHERE name = 'VMFRAM_DB') = 0
BEGIN
    ALTER DATABASE [VMFRAM_DB] SET READ_COMMITTED_SNAPSHOT ON WITH ROLLBACK IMMEDIATE;
    PRINT 'Enabled READ_COMMITTED_SNAPSHOT ON';
END
ELSE
BEGIN
    PRINT 'READ_COMMITTED_SNAPSHOT is already ON';
END
GO

-- 2. Optimize Auto Statistics
ALTER DATABASE [VMFRAM_DB] SET AUTO_CREATE_STATISTICS ON;
ALTER DATABASE [VMFRAM_DB] SET AUTO_UPDATE_STATISTICS ON;
ALTER DATABASE [VMFRAM_DB] SET AUTO_UPDATE_STATISTICS_ASYNC ON;
GO

PRINT '>>> Creating High-Performance Covering Indexes...';

-- Table: VehicleMovements
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_VehicleMovements_Perf_Covering' AND object_id = OBJECT_ID('VehicleMovements'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_VehicleMovements_Perf_Covering] 
    ON [dbo].[VehicleMovements] ([MovementTime] DESC, [Direction], [Decision])
    INCLUDE ([Id], [VehicleId], [VehicleNumber], [GateId], [GateName], [DriverName], [DriverMobile], [IsDeleted], [IsSimulated]);
    PRINT 'Created IX_VehicleMovements_Perf_Covering';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_VehicleMovements_Gate_Time' AND object_id = OBJECT_ID('VehicleMovements'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_VehicleMovements_Gate_Time]
    ON [dbo].[VehicleMovements] ([GateId], [MovementTime] DESC)
    INCLUDE ([VehicleNumber], [Direction], [Decision], [IsDeleted]);
    PRINT 'Created IX_VehicleMovements_Gate_Time';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_VehicleMovements_VehId_Time_Desc' AND object_id = OBJECT_ID('VehicleMovements'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_VehicleMovements_VehId_Time_Desc]
    ON [dbo].[VehicleMovements] ([VehicleId], [MovementTime] DESC)
    INCLUDE ([Direction], [Decision], [GateName]);
    PRINT 'Created IX_VehicleMovements_VehId_Time_Desc';
END
GO

-- Table: Vehicles
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Vehicles_Perf_Lookup' AND object_id = OBJECT_ID('Vehicles'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Vehicles_Perf_Lookup]
    ON [dbo].[Vehicles] ([IsDeleted], [VehicleStatus], [SrNo])
    INCLUDE ([VehicleNumber], [OwnerName], [OwnerOrganisation], [MobileNumber], [VehicleType], [CreatedAt]);
    PRINT 'Created IX_Vehicles_Perf_Lookup';
END
GO

-- Table: VisitorVisits
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_VisitorVisits_Perf_Covering' AND object_id = OBJECT_ID('VisitorVisits'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_VisitorVisits_Perf_Covering]
    ON [dbo].[VisitorVisits] ([InTime] DESC, [Status])
    INCLUDE ([Id], [VisitorId], [GateId], [GateName], [PassNumber], [HostName], [IsDeleted]);
    PRINT 'Created IX_VisitorVisits_Perf_Covering';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_VisitorVisits_Gate_InTime' AND object_id = OBJECT_ID('VisitorVisits'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_VisitorVisits_Gate_InTime]
    ON [dbo].[VisitorVisits] ([GateId], [InTime] DESC)
    INCLUDE ([Status], [VisitorId], [IsDeleted]);
    PRINT 'Created IX_VisitorVisits_Gate_InTime';
END
GO

-- Table: Visitors
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Visitors_Perf_Covering' AND object_id = OBJECT_ID('Visitors'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Visitors_Perf_Covering]
    ON [dbo].[Visitors] ([IsDeleted], [AuthorizationStatus], [PermissionValidUntil])
    INCLUDE ([Id], [SrNo], [Name], [IdNumber], [MobileNumber], [Purpose], [MeetingWithWhom], [CreatedAt]);
    PRINT 'Created IX_Visitors_Perf_Covering';
END
GO

-- Table: AttendanceEvents
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_AttendanceEvents_Perf_Covering' AND object_id = OBJECT_ID('AttendanceEvents'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_AttendanceEvents_Perf_Covering]
    ON [dbo].[AttendanceEvents] ([EventTime] DESC, [GateId])
    INCLUDE ([EmployeeId], [ArmyNumber], [Direction], [Decision], [IsDeleted]);
    PRINT 'Created IX_AttendanceEvents_Perf_Covering';
END
GO

-- Table: AttendanceSessions
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_AttendanceSessions_Perf_Covering' AND object_id = OBJECT_ID('AttendanceSessions'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_AttendanceSessions_Perf_Covering]
    ON [dbo].[AttendanceSessions] ([Date] DESC)
    INCLUDE ([EmployeeId], [FirstInTime], [LastOutTime], [IsLate], [IsMissingOut], [IsDeleted]);
    PRINT 'Created IX_AttendanceSessions_Perf_Covering';
END
GO

-- Table: Employees
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Employees_Perf_Covering' AND object_id = OBJECT_ID('Employees'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Employees_Perf_Covering]
    ON [dbo].[Employees] ([IsDeleted], [SrNo])
    INCLUDE ([ArmyNumber], [Name], [Rank], [UnitBranch], [Appointment], [DepartmentId], [ShiftId]);
    PRINT 'Created IX_Employees_Perf_Covering';
END
GO

-- Table: Gates
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Gates_Perf_Active' AND object_id = OBJECT_ID('Gates'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Gates_Perf_Active]
    ON [dbo].[Gates] ([IsDeleted], [IsActive], [GateNumber])
    INCLUDE ([GateName], [GateType], [Location]);
    PRINT 'Created IX_Gates_Perf_Active';
END
GO

-- Table: Devices
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Devices_Perf_Covering' AND object_id = OBJECT_ID('Devices'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Devices_Perf_Covering]
    ON [dbo].[Devices] ([GateId], [DeviceType], [IsDeleted])
    INCLUDE ([DeviceCode], [DeviceName], [IpAddress], [Port], [RelayChannel], [PulseDurationMs], [OnlineStatus], [SyncStatus]);
    PRINT 'Created IX_Devices_Perf_Covering';
END
GO

PRINT '>>> Updating All Table Statistics for Optimizer Efficiency...';
EXEC sp_updatestats;
GO

PRINT '>>> MSSQL Indexing & Engine Optimization Complete! <<<';
