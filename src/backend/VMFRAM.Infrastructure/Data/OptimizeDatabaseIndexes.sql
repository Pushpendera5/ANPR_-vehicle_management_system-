-- MSSQL High Performance Indexing & Optimization Script for VMFRAM_DB
-- Designed for ultra-fast (2-4ms) response times under heavy enterprise data loads

USE [VMFRAM_DB];
GO

-- 1. Database Performance Configuration
PRINT 'Configuring Database Level Settings...';

IF EXISTS (SELECT 1 FROM sys.databases WHERE name = 'VMFRAM_DB' AND is_auto_update_stats_async_on = 0)
BEGIN
    ALTER DATABASE [VMFRAM_DB] SET AUTO_UPDATE_STATISTICS_ASYNC ON;
END
GO

-- 2. Vehicles Table Indexes
PRINT 'Creating Vehicle Table Performance Indexes...';

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Vehicles_IsDeleted_SrNo' AND object_id = OBJECT_ID('Vehicles'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Vehicles_IsDeleted_SrNo]
    ON [dbo].[Vehicles] ([IsDeleted], [SrNo])
    INCLUDE ([VehicleNumber], [OwnerOrganisation], [OwnerName], [MobileNumber], [VehicleType], [VehicleStatus], [CreatedAt]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Vehicles_Search_Composite' AND object_id = OBJECT_ID('Vehicles'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Vehicles_Search_Composite]
    ON [dbo].[Vehicles] ([IsDeleted], [VehicleNumber])
    INCLUDE ([OwnerName], [OwnerOrganisation], [MobileNumber], [SrNo], [VehicleStatus]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Vehicles_Mobile_Search' AND object_id = OBJECT_ID('Vehicles'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Vehicles_Mobile_Search]
    ON [dbo].[Vehicles] ([IsDeleted], [MobileNumber])
    INCLUDE ([VehicleNumber], [OwnerName], [SrNo]);
END
GO

-- 3. VehicleMovements Table Indexes
PRINT 'Creating VehicleMovements Table Performance Indexes...';

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_VehicleMovements_VehicleId_MovementTime' AND object_id = OBJECT_ID('VehicleMovements'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_VehicleMovements_VehicleId_MovementTime]
    ON [dbo].[VehicleMovements] ([VehicleId], [MovementTime] DESC)
    INCLUDE ([Direction], [GateId], [IsDeleted], [VehicleNumber]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_VehicleMovements_IsDeleted_MovementTime' AND object_id = OBJECT_ID('VehicleMovements'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_VehicleMovements_IsDeleted_MovementTime]
    ON [dbo].[VehicleMovements] ([IsDeleted], [MovementTime] DESC)
    INCLUDE ([VehicleId], [GateId], [Direction], [VehicleNumber], [Id]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_VehicleMovements_Gate_MovementTime' AND object_id = OBJECT_ID('VehicleMovements'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_VehicleMovements_Gate_MovementTime]
    ON [dbo].[VehicleMovements] ([GateId], [MovementTime] DESC)
    INCLUDE ([VehicleNumber], [Direction], [IsDeleted], [VehicleId]);
END
GO

-- 4. Visitors Table Indexes
PRINT 'Creating Visitors Table Performance Indexes...';

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Visitors_IsDeleted_SrNo' AND object_id = OBJECT_ID('Visitors'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Visitors_IsDeleted_SrNo]
    ON [dbo].[Visitors] ([IsDeleted], [SrNo])
    INCLUDE ([Name], [IdNumber], [MobileNumber], [Purpose], [MeetingWithWhom], [PermissionValidUntil], [AuthorizationStatus], [CreatedAt]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Visitors_Search_IdNumber' AND object_id = OBJECT_ID('Visitors'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Visitors_Search_IdNumber]
    ON [dbo].[Visitors] ([IsDeleted], [IdNumber])
    INCLUDE ([Name], [MobileNumber], [Purpose], [MeetingWithWhom], [SrNo]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Visitors_Search_Mobile' AND object_id = OBJECT_ID('Visitors'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Visitors_Search_Mobile]
    ON [dbo].[Visitors] ([IsDeleted], [MobileNumber])
    INCLUDE ([Name], [IdNumber], [SrNo]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Visitors_PermissionValidUntil' AND object_id = OBJECT_ID('Visitors'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Visitors_PermissionValidUntil]
    ON [dbo].[Visitors] ([IsDeleted], [PermissionValidUntil])
    INCLUDE ([Name], [IdNumber], [MobileNumber], [AuthorizationStatus]);
END
GO

-- 5. VisitorVisits Table Indexes
PRINT 'Creating VisitorVisits Table Performance Indexes...';

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_VisitorVisits_VisitorId_InTime' AND object_id = OBJECT_ID('VisitorVisits'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_VisitorVisits_VisitorId_InTime]
    ON [dbo].[VisitorVisits] ([VisitorId], [InTime] DESC)
    INCLUDE ([Status], [GateId], [OutTime], [IsDeleted]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_VisitorVisits_IsDeleted_InTime' AND object_id = OBJECT_ID('VisitorVisits'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_VisitorVisits_IsDeleted_InTime]
    ON [dbo].[VisitorVisits] ([IsDeleted], [InTime] DESC)
    INCLUDE ([VisitorId], [GateId], [Status], [OutTime]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_VisitorVisits_Status_InTime' AND object_id = OBJECT_ID('VisitorVisits'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_VisitorVisits_Status_InTime]
    ON [dbo].[VisitorVisits] ([Status], [InTime] DESC)
    INCLUDE ([VisitorId], [GateId], [IsDeleted], [OutTime]);
END
GO

-- 6. Employees Table Indexes
PRINT 'Creating Employees Table Performance Indexes...';

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Employees_IsDeleted_SrNo' AND object_id = OBJECT_ID('Employees'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Employees_IsDeleted_SrNo]
    ON [dbo].[Employees] ([IsDeleted], [SrNo])
    INCLUDE ([ArmyNumber], [Rank], [Name], [UnitBranch], [Appointment], [MobileNumber], [DepartmentId], [ShiftId], [AuthorizationStatus], [CreatedAt]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Employees_Search_ArmyNumber' AND object_id = OBJECT_ID('Employees'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Employees_Search_ArmyNumber]
    ON [dbo].[Employees] ([IsDeleted], [ArmyNumber])
    INCLUDE ([Rank], [Name], [UnitBranch], [Appointment], [SrNo]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Employees_Department_Covering' AND object_id = OBJECT_ID('Employees'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Employees_Department_Covering]
    ON [dbo].[Employees] ([DepartmentId], [IsDeleted])
    INCLUDE ([ArmyNumber], [Rank], [Name], [UnitBranch], [SrNo]);
END
GO

-- 7. AttendanceSessions Table Indexes
PRINT 'Creating AttendanceSessions Table Performance Indexes...';

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_AttendanceSessions_Date_Employee' AND object_id = OBJECT_ID('AttendanceSessions'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_AttendanceSessions_Date_Employee]
    ON [dbo].[AttendanceSessions] ([Date], [EmployeeId])
    INCLUDE ([FirstInTime], [LastOutTime], [TotalHoursWorked], [Status], [IsDeleted]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_AttendanceSessions_Employee_Date' AND object_id = OBJECT_ID('AttendanceSessions'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_AttendanceSessions_Employee_Date]
    ON [dbo].[AttendanceSessions] ([EmployeeId], [Date] DESC)
    INCLUDE ([FirstInTime], [LastOutTime], [TotalHoursWorked], [Status], [IsDeleted]);
END
GO

-- 8. AttendanceEvents Table Indexes
PRINT 'Creating AttendanceEvents Table Performance Indexes...';

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_AttendanceEvents_Employee_EventTime' AND object_id = OBJECT_ID('AttendanceEvents'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_AttendanceEvents_Employee_EventTime]
    ON [dbo].[AttendanceEvents] ([EmployeeId], [EventTime] DESC)
    INCLUDE ([Direction], [GateId], [IsDeleted]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_AttendanceEvents_EventTime_IsDeleted' AND object_id = OBJECT_ID('AttendanceEvents'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_AttendanceEvents_EventTime_IsDeleted]
    ON [dbo].[AttendanceEvents] ([EventTime] DESC, [IsDeleted])
    INCLUDE ([EmployeeId], [GateId], [Direction]);
END
GO

-- 9. AuditLogs Table Indexes
PRINT 'Creating AuditLogs Table Performance Indexes...';

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_AuditLogs_Timestamp_Desc' AND object_id = OBJECT_ID('AuditLogs'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_AuditLogs_Timestamp_Desc]
    ON [dbo].[AuditLogs] ([Timestamp] DESC)
    INCLUDE ([EntityName], [Action], [UserId], [UserName]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_AuditLogs_Entity_Time' AND object_id = OBJECT_ID('AuditLogs'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_AuditLogs_Entity_Time]
    ON [dbo].[AuditLogs] ([EntityName], [Timestamp] DESC)
    INCLUDE ([Action], [UserId], [UserName]);
END
GO

-- 10. Devices, Gates & Departments Indexes
PRINT 'Creating Devices, Gates & Departments Indexes...';

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Devices_IsDeleted_Gate' AND object_id = OBJECT_ID('Devices'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Devices_IsDeleted_Gate]
    ON [dbo].[Devices] ([IsDeleted], [GateId])
    INCLUDE ([DeviceCode], [DeviceName], [DeviceType], [OnlineStatus], [ConfiguredStatus], [IpAddress]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Gates_IsDeleted_Active' AND object_id = OBJECT_ID('Gates'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Gates_IsDeleted_Active]
    ON [dbo].[Gates] ([IsDeleted], [IsActive])
    INCLUDE ([GateNumber], [GateName], [Location], [GateType]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Departments_IsDeleted_Active' AND object_id = OBJECT_ID('Departments'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Departments_IsDeleted_Active]
    ON [dbo].[Departments] ([IsDeleted], [IsActive])
    INCLUDE ([UnitCode], [UnitName]);
END
GO

-- 11. Update Statistics with Fullscan for Instant Optimal Execution Plans
PRINT 'Updating Statistics with Fullscan...';
UPDATE STATISTICS [dbo].[Vehicles] WITH FULLSCAN;
UPDATE STATISTICS [dbo].[VehicleMovements] WITH FULLSCAN;
UPDATE STATISTICS [dbo].[Visitors] WITH FULLSCAN;
UPDATE STATISTICS [dbo].[VisitorVisits] WITH FULLSCAN;
UPDATE STATISTICS [dbo].[Employees] WITH FULLSCAN;
UPDATE STATISTICS [dbo].[AttendanceSessions] WITH FULLSCAN;
UPDATE STATISTICS [dbo].[AttendanceEvents] WITH FULLSCAN;
UPDATE STATISTICS [dbo].[AuditLogs] WITH FULLSCAN;
UPDATE STATISTICS [dbo].[Devices] WITH FULLSCAN;
UPDATE STATISTICS [dbo].[Gates] WITH FULLSCAN;
UPDATE STATISTICS [dbo].[Departments] WITH FULLSCAN;
GO

PRINT 'MSSQL Database Indexing and Performance Tuning Completed Successfully!';
