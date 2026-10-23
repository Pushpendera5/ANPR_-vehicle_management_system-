-- =========================================================================================
-- VMFRAM / ANPR GATE ACCESS CONTROL SYSTEM - COMPLETE PRODUCTION MSSQL DATABASE MASTER SETUP
-- =========================================================================================
-- Generated: 2026-10-23 16:58:05
-- Description: Self-contained, 100% idempotent master database script for Microsoft SQL Server.
-- Safe to execute on both FRESH (blank) and EXISTING databases.
--
-- Modules Covered:
--   1. Database Engine & Performance Latency Optimizations (Snapshot Isolation, Auto-Stats)
--   2. All 33 Core Entity Tables (DDL with Primary Keys, Foreign Keys, Defaults)
--   3. Master Baseline Seed Data (Roles, Admin User, Gates, Lanes, Shifts, Purposes, Settings)
--   4. Ultra-Performance Covering Indexes (Zero memory grants, sub-millisecond seeks)
--   5. All 7 Production Stored Procedures (Pre-compiled execution plans for all modules)
-- =========================================================================================

SET NOCOUNT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- -----------------------------------------------------------------------------------------
-- PART 1: DATABASE ENGINE INITIALIZATION & LATENCY OPTIMIZATION
-- -----------------------------------------------------------------------------------------
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'VMFRAM_DB')
BEGIN
    CREATE DATABASE [VMFRAM_DB];
    PRINT '>>> Database [VMFRAM_DB] created.';
END
ELSE
BEGIN
    PRINT '>>> Database [VMFRAM_DB] exists.';
END
GO

USE [VMFRAM_DB];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

PRINT '>>> Applying database engine configuration for sub-millisecond production latency...';

-- Simple recovery model to prevent transaction log runaway
ALTER DATABASE [VMFRAM_DB] SET RECOVERY SIMPLE;

-- Non-blocking Read Committed Snapshot Isolation (Eliminates reader/writer locks)
IF (SELECT is_read_committed_snapshot_on FROM sys.databases WHERE name = 'VMFRAM_DB') = 0
BEGIN
    ALTER DATABASE [VMFRAM_DB] SET READ_COMMITTED_SNAPSHOT ON WITH ROLLBACK IMMEDIATE;
    PRINT '>>> Enabled READ_COMMITTED_SNAPSHOT ON';
END
GO

ALTER DATABASE [VMFRAM_DB] SET ALLOW_SNAPSHOT_ISOLATION ON;
ALTER DATABASE [VMFRAM_DB] SET AUTO_CREATE_STATISTICS ON;
ALTER DATABASE [VMFRAM_DB] SET AUTO_UPDATE_STATISTICS ON;
ALTER DATABASE [VMFRAM_DB] SET AUTO_UPDATE_STATISTICS_ASYNC ON;
GO

PRINT '>>> Database Engine Configuration Applied.';
GO

-- -----------------------------------------------------------------------------------------
-- PART 2: DDL - ALL 33 CORE TABLES, PRIMARY KEYS & RELATIONS (IDEMPOTENT)
-- -----------------------------------------------------------------------------------------

IF OBJECT_ID(N'[dbo].[__EFMigrationsHistory]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
    PRINT '>>> Created table [dbo].[__EFMigrationsHistory]';
END
GO


IF OBJECT_ID(N'[dbo].[AccessDecisionLogs]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AccessDecisionLogs] (

    [Id] uniqueidentifier NOT NULL,
    [SubjectType] nvarchar(max) NOT NULL,
    [SubjectIdentifier] nvarchar(max) NOT NULL,
    [GateId] uniqueidentifier NULL,
    [GateName] nvarchar(max) NOT NULL,
    [Direction] int NOT NULL,
    [Decision] int NOT NULL,
    [DecisionReason] nvarchar(max) NOT NULL,
    [DecisionTime] datetimeoffset NOT NULL,
    [EvaluatedBy] nvarchar(max) NOT NULL,
    [IsSimulated] bit NOT NULL,
    [CreatedAt] datetimeoffset NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedAt] datetimeoffset NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedAt] datetimeoffset NULL,
    [DeletedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_AccessDecisionLogs] PRIMARY KEY ([Id])

    );
    PRINT '>>> Created table [dbo].[AccessDecisionLogs]';
END
GO

IF OBJECT_ID(N'[dbo].[AspNetRoles]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AspNetRoles] (

    [Id] nvarchar(450) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [Name] nvarchar(256) NULL,
    [NormalizedName] nvarchar(256) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])

    );
    PRINT '>>> Created table [dbo].[AspNetRoles]';
END
GO

IF OBJECT_ID(N'[dbo].[AspNetUsers]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AspNetUsers] (

    [Id] nvarchar(450) NOT NULL,
    [FullName] nvarchar(max) NOT NULL,
    [ArmyNumber] nvarchar(max) NOT NULL,
    [Rank] nvarchar(max) NOT NULL,
    [IsActive] bit NOT NULL,
    [CreatedAt] datetimeoffset NOT NULL,
    [UserName] nvarchar(256) NULL,
    [NormalizedUserName] nvarchar(256) NULL,
    [Email] nvarchar(256) NULL,
    [NormalizedEmail] nvarchar(256) NULL,
    [EmailConfirmed] bit NOT NULL,
    [PasswordHash] nvarchar(max) NULL,
    [SecurityStamp] nvarchar(max) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    [PhoneNumber] nvarchar(max) NULL,
    [PhoneNumberConfirmed] bit NOT NULL,
    [TwoFactorEnabled] bit NOT NULL,
    [LockoutEnd] datetimeoffset NULL,
    [LockoutEnabled] bit NOT NULL,
    [AccessFailedCount] int NOT NULL,
    CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])

    );
    PRINT '>>> Created table [dbo].[AspNetUsers]';
END
GO

IF OBJECT_ID(N'[dbo].[AuditLogs]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AuditLogs] (

    [Id] uniqueidentifier NOT NULL,
    [UserId] nvarchar(max) NULL,
    [UserName] nvarchar(max) NOT NULL,
    [Action] nvarchar(max) NOT NULL,
    [EntityName] nvarchar(450) NOT NULL,
    [EntityId] nvarchar(max) NOT NULL,
    [OldValues] nvarchar(max) NULL,
    [NewValues] nvarchar(max) NULL,
    [Reason] nvarchar(max) NULL,
    [IpAddress] nvarchar(max) NULL,
    [Timestamp] datetimeoffset NOT NULL,
    [CreatedAt] datetimeoffset NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedAt] datetimeoffset NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedAt] datetimeoffset NULL,
    [DeletedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_AuditLogs] PRIMARY KEY ([Id])

    );
    PRINT '>>> Created table [dbo].[AuditLogs]';
END
GO

IF OBJECT_ID(N'[dbo].[Departments]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Departments] (

    [Id] uniqueidentifier NOT NULL,
    [UnitCode] nvarchar(50) NOT NULL,
    [UnitName] nvarchar(100) NOT NULL,
    [HeadOfUnit] nvarchar(max) NULL,
    [ContactNumber] nvarchar(max) NULL,
    [IsActive] bit NOT NULL,
    [CreatedAt] datetimeoffset NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedAt] datetimeoffset NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedAt] datetimeoffset NULL,
    [DeletedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_Departments] PRIMARY KEY ([Id])

    );
    PRINT '>>> Created table [dbo].[Departments]';
END
GO

IF OBJECT_ID(N'[dbo].[Gates]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Gates] (

    [Id] uniqueidentifier NOT NULL,
    [GateNumber] nvarchar(50) NOT NULL,
    [GateName] nvarchar(100) NOT NULL,
    [GateType] nvarchar(max) NOT NULL,
    [Location] nvarchar(max) NOT NULL,
    [IsActive] bit NOT NULL,
    [Description] nvarchar(max) NULL,
    [CreatedAt] datetimeoffset NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedAt] datetimeoffset NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedAt] datetimeoffset NULL,
    [DeletedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_Gates] PRIMARY KEY ([Id])

    );
    PRINT '>>> Created table [dbo].[Gates]';
END
GO

IF OBJECT_ID(N'[dbo].[Shifts]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Shifts] (

    [Id] uniqueidentifier NOT NULL,
    [ShiftName] nvarchar(max) NOT NULL,
    [StartTime] time NOT NULL,
    [EndTime] time NOT NULL,
    [GracePeriodMinutes] int NOT NULL,
    [LateThresholdMinutes] int NOT NULL,
    [EarlyDepartureMinutes] int NOT NULL,
    [IsOvernight] bit NOT NULL,
    [IsActive] bit NOT NULL,
    [Description] nvarchar(max) NULL,
    [CreatedAt] datetimeoffset NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedAt] datetimeoffset NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedAt] datetimeoffset NULL,
    [DeletedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_Shifts] PRIMARY KEY ([Id])

    );
    PRINT '>>> Created table [dbo].[Shifts]';
END
GO

IF OBJECT_ID(N'[dbo].[SystemSettings]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[SystemSettings] (

    [Id] uniqueidentifier NOT NULL,
    [SettingKey] nvarchar(450) NOT NULL,
    [SettingValue] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [Group] nvarchar(max) NOT NULL,
    [IsEncrypted] bit NOT NULL,
    [CreatedAt] datetimeoffset NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedAt] datetimeoffset NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedAt] datetimeoffset NULL,
    [DeletedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_SystemSettings] PRIMARY KEY ([Id])

    );
    PRINT '>>> Created table [dbo].[SystemSettings]';
END
GO

IF OBJECT_ID(N'[dbo].[Vehicles]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Vehicles] (

    [Id] uniqueidentifier NOT NULL,
    [SrNo] int NOT NULL,
    [VehicleNumber] nvarchar(50) NOT NULL,
    [OriginalVehicleNumber] nvarchar(max) NOT NULL,
    [OwnerOrganisation] nvarchar(150) NOT NULL,
    [OwnerName] nvarchar(150) NOT NULL,
    [MobileNumber] nvarchar(20) NOT NULL,
    [VehicleType] nvarchar(max) NOT NULL,
    [VehicleStatus] int NOT NULL,
    [DeactivationReason] nvarchar(max) NULL,
    [DeactivatedBy] nvarchar(max) NULL,
    [DeactivatedAt] datetimeoffset NULL,
    [CreatedAt] datetimeoffset NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedAt] datetimeoffset NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedAt] datetimeoffset NULL,
    [DeletedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_Vehicles] PRIMARY KEY ([Id])

    );
    PRINT '>>> Created table [dbo].[Vehicles]';
END
GO

IF OBJECT_ID(N'[dbo].[Visitors]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Visitors] (

    [Id] uniqueidentifier NOT NULL,
    [SrNo] int NOT NULL,
    [Name] nvarchar(150) NOT NULL,
    [IdNumber] nvarchar(50) NOT NULL,
    [IdType] nvarchar(max) NOT NULL,
    [MobileNumber] nvarchar(20) NOT NULL,
    [Purpose] nvarchar(200) NOT NULL,
    [MeetingWithWhom] nvarchar(150) NOT NULL,
    [HostDepartment] nvarchar(max) NULL,
    [AuthorizationStatus] int NOT NULL,
    [PermissionValidFrom] datetimeoffset NOT NULL,
    [PermissionValidUntil] datetimeoffset NOT NULL,
    [VisitorStatus] nvarchar(max) NOT NULL,
    [PhotoUrl] nvarchar(max) NULL,
    [Remarks] nvarchar(max) NULL,
    [CreatedAt] datetimeoffset NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedAt] datetimeoffset NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedAt] datetimeoffset NULL,
    [DeletedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_Visitors] PRIMARY KEY ([Id])

    );
    PRINT '>>> Created table [dbo].[Visitors]';
END
GO

IF OBJECT_ID(N'[dbo].[AspNetRoleClaims]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AspNetRoleClaims] (

    [Id] int NOT NULL IDENTITY,
    [RoleId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE

    );
    PRINT '>>> Created table [dbo].[AspNetRoleClaims]';
END
GO

IF OBJECT_ID(N'[dbo].[AspNetUserClaims]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AspNetUserClaims] (

    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE

    );
    PRINT '>>> Created table [dbo].[AspNetUserClaims]';
END
GO

IF OBJECT_ID(N'[dbo].[AspNetUserLogins]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AspNetUserLogins] (

    [LoginProvider] nvarchar(450) NOT NULL,
    [ProviderKey] nvarchar(450) NOT NULL,
    [ProviderDisplayName] nvarchar(max) NULL,
    [UserId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
    CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE

    );
    PRINT '>>> Created table [dbo].[AspNetUserLogins]';
END
GO

IF OBJECT_ID(N'[dbo].[AspNetUserRoles]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AspNetUserRoles] (

    [UserId] nvarchar(450) NOT NULL,
    [RoleId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
    CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE

    );
    PRINT '>>> Created table [dbo].[AspNetUserRoles]';
END
GO

IF OBJECT_ID(N'[dbo].[AspNetUserTokens]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AspNetUserTokens] (

    [UserId] nvarchar(450) NOT NULL,
    [LoginProvider] nvarchar(450) NOT NULL,
    [Name] nvarchar(450) NOT NULL,
    [Value] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
    CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE

    );
    PRINT '>>> Created table [dbo].[AspNetUserTokens]';
END
GO

IF OBJECT_ID(N'[dbo].[Devices]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Devices] (

    [Id] uniqueidentifier NOT NULL,
    [DeviceCode] nvarchar(50) NOT NULL,
    [DeviceName] nvarchar(100) NOT NULL,
    [DeviceType] int NOT NULL,
    [IpAddress] nvarchar(max) NOT NULL,
    [Port] int NOT NULL,
    [MacAddress] nvarchar(max) NULL,
    [Location] nvarchar(max) NOT NULL,
    [GateId] uniqueidentifier NULL,
    [VendorModel] nvarchar(max) NOT NULL,
    [FirmwareVersion] nvarchar(max) NULL,
    [ConfiguredStatus] nvarchar(max) NOT NULL,
    [OnlineStatus] int NOT NULL,
    [LastSeenAt] datetimeoffset NULL,
    [SyncStatus] nvarchar(max) NOT NULL,
    [LastError] nvarchar(max) NULL,
    [IsSimulated] bit NOT NULL,
    [CreatedAt] datetimeoffset NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedAt] datetimeoffset NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedAt] datetimeoffset NULL,
    [DeletedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_Devices] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Devices_Gates_GateId] FOREIGN KEY ([GateId]) REFERENCES [Gates] ([Id]) ON DELETE SET NULL

    );
    PRINT '>>> Created table [dbo].[Devices]';
END
GO

IF OBJECT_ID(N'[dbo].[Employees]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Employees] (

    [Id] uniqueidentifier NOT NULL,
    [SrNo] int NOT NULL,
    [ArmyNumber] nvarchar(50) NOT NULL,
    [Rank] nvarchar(50) NOT NULL,
    [Name] nvarchar(150) NOT NULL,
    [UnitBranch] nvarchar(150) NOT NULL,
    [Appointment] nvarchar(100) NOT NULL,
    [MobileNumber] nvarchar(20) NOT NULL,
    [AuthorizationStatus] int NOT NULL,
    [EmployeeStatus] nvarchar(max) NOT NULL,
    [FaceEnrollmentReference] nvarchar(max) NULL,
    [FaceEnrollmentStatus] int NOT NULL,
    [FaceSyncAt] datetimeoffset NULL,
    [DepartmentId] uniqueidentifier NULL,
    [ShiftId] uniqueidentifier NULL,
    [DeactivationReason] nvarchar(max) NULL,
    [DeactivatedBy] nvarchar(max) NULL,
    [DeactivatedAt] datetimeoffset NULL,
    [CreatedAt] datetimeoffset NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedAt] datetimeoffset NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedAt] datetimeoffset NULL,
    [DeletedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_Employees] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Employees_Departments_DepartmentId] FOREIGN KEY ([DepartmentId]) REFERENCES [Departments] ([Id]) ON DELETE SET NULL,
    CONSTRAINT [FK_Employees_Shifts_ShiftId] FOREIGN KEY ([ShiftId]) REFERENCES [Shifts] ([Id]) ON DELETE SET NULL

    );
    PRINT '>>> Created table [dbo].[Employees]';
END
GO

IF OBJECT_ID(N'[dbo].[VehicleMovements]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[VehicleMovements] (

    [Id] uniqueidentifier NOT NULL,
    [VehicleId] uniqueidentifier NULL,
    [VehicleNumber] nvarchar(450) NOT NULL,
    [GateId] uniqueidentifier NULL,
    [GateName] nvarchar(max) NOT NULL,
    [Direction] int NOT NULL,
    [MovementTime] datetimeoffset NOT NULL,
    [DriverName] nvarchar(max) NULL,
    [DriverMobile] nvarchar(max) NULL,
    [Decision] int NOT NULL,
    [DecisionReason] nvarchar(max) NULL,
    [BarrierStatus] nvarchar(max) NOT NULL,
    [CameraEventId] nvarchar(max) NULL,
    [ConfidenceScore] float NULL,
    [PlateImageUrl] nvarchar(max) NULL,
    [IsSimulated] bit NOT NULL,
    [RecordedBy] nvarchar(max) NOT NULL,
    [CreatedAt] datetimeoffset NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedAt] datetimeoffset NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedAt] datetimeoffset NULL,
    [DeletedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_VehicleMovements] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_VehicleMovements_Gates_GateId] FOREIGN KEY ([GateId]) REFERENCES [Gates] ([Id]) ON DELETE SET NULL,
    CONSTRAINT [FK_VehicleMovements_Vehicles_VehicleId] FOREIGN KEY ([VehicleId]) REFERENCES [Vehicles] ([Id]) ON DELETE SET NULL

    );
    PRINT '>>> Created table [dbo].[VehicleMovements]';
END
GO

IF OBJECT_ID(N'[dbo].[VisitorApprovals]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[VisitorApprovals] (

    [Id] uniqueidentifier NOT NULL,
    [VisitorId] uniqueidentifier NOT NULL,
    [ApproverName] nvarchar(max) NOT NULL,
    [ApproverRole] nvarchar(max) NOT NULL,
    [Status] int NOT NULL,
    [ApprovalType] nvarchar(max) NOT NULL,
    [DecisionTime] datetimeoffset NOT NULL,
    [Comments] nvarchar(max) NULL,
    [CreatedAt] datetimeoffset NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedAt] datetimeoffset NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedAt] datetimeoffset NULL,
    [DeletedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_VisitorApprovals] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_VisitorApprovals_Visitors_VisitorId] FOREIGN KEY ([VisitorId]) REFERENCES [Visitors] ([Id]) ON DELETE CASCADE

    );
    PRINT '>>> Created table [dbo].[VisitorApprovals]';
END
GO

IF OBJECT_ID(N'[dbo].[VisitorVisits]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[VisitorVisits] (

    [Id] uniqueidentifier NOT NULL,
    [VisitorId] uniqueidentifier NOT NULL,
    [VisitNumber] nvarchar(max) NOT NULL,
    [PassNumber] nvarchar(max) NOT NULL,
    [GateId] uniqueidentifier NULL,
    [GateName] nvarchar(max) NOT NULL,
    [HostName] nvarchar(max) NOT NULL,
    [Purpose] nvarchar(max) NOT NULL,
    [InTime] datetimeoffset NOT NULL,
    [OutTime] datetimeoffset NULL,
    [Status] int NOT NULL,
    [EnteredBy] nvarchar(max) NOT NULL,
    [ExitedBy] nvarchar(max) NULL,
    [VehicleNumber] nvarchar(max) NULL,
    [Remarks] nvarchar(max) NULL,
    [CreatedAt] datetimeoffset NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedAt] datetimeoffset NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedAt] datetimeoffset NULL,
    [DeletedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_VisitorVisits] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_VisitorVisits_Gates_GateId] FOREIGN KEY ([GateId]) REFERENCES [Gates] ([Id]) ON DELETE SET NULL,
    CONSTRAINT [FK_VisitorVisits_Visitors_VisitorId] FOREIGN KEY ([VisitorId]) REFERENCES [Visitors] ([Id]) ON DELETE CASCADE

    );
    PRINT '>>> Created table [dbo].[VisitorVisits]';
END
GO

IF OBJECT_ID(N'[dbo].[ANPREvents]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ANPREvents] (

    [Id] uniqueidentifier NOT NULL,
    [SourceEventId] nvarchar(max) NULL,
    [DeviceId] uniqueidentifier NULL,
    [GateId] uniqueidentifier NULL,
    [PlateNumber] nvarchar(max) NOT NULL,
    [NormalizedPlate] nvarchar(max) NOT NULL,
    [Confidence] float NOT NULL,
    [CaptureTime] datetimeoffset NOT NULL,
    [ReceiptTime] datetimeoffset NOT NULL,
    [Decision] int NOT NULL,
    [DecisionReason] nvarchar(max) NULL,
    [PlateImageUrl] nvarchar(max) NULL,
    [IsSimulated] bit NOT NULL,
    [CreatedAt] datetimeoffset NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedAt] datetimeoffset NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedAt] datetimeoffset NULL,
    [DeletedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_ANPREvents] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ANPREvents_Devices_DeviceId] FOREIGN KEY ([DeviceId]) REFERENCES [Devices] ([Id]),
    CONSTRAINT [FK_ANPREvents_Gates_GateId] FOREIGN KEY ([GateId]) REFERENCES [Gates] ([Id])

    );
    PRINT '>>> Created table [dbo].[ANPREvents]';
END
GO

IF OBJECT_ID(N'[dbo].[BarrierCommandLogs]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[BarrierCommandLogs] (

    [Id] uniqueidentifier NOT NULL,
    [CommandId] nvarchar(max) NOT NULL,
    [DeviceId] uniqueidentifier NULL,
    [GateId] uniqueidentifier NULL,
    [CommandType] int NOT NULL,
    [TriggerSource] nvarchar(max) NOT NULL,
    [RequestedAt] datetimeoffset NOT NULL,
    [AcknowledgedAt] datetimeoffset NULL,
    [ExecutionStatus] nvarchar(max) NOT NULL,
    [OutcomeMessage] nvarchar(max) NULL,
    [IsSimulated] bit NOT NULL,
    [CreatedAt] datetimeoffset NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedAt] datetimeoffset NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedAt] datetimeoffset NULL,
    [DeletedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_BarrierCommandLogs] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_BarrierCommandLogs_Devices_DeviceId] FOREIGN KEY ([DeviceId]) REFERENCES [Devices] ([Id]),
    CONSTRAINT [FK_BarrierCommandLogs_Gates_GateId] FOREIGN KEY ([GateId]) REFERENCES [Gates] ([Id])

    );
    PRINT '>>> Created table [dbo].[BarrierCommandLogs]';
END
GO

IF OBJECT_ID(N'[dbo].[DeviceHealthLogs]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[DeviceHealthLogs] (

    [Id] uniqueidentifier NOT NULL,
    [DeviceId] uniqueidentifier NOT NULL,
    [Status] int NOT NULL,
    [ResponseTimeMs] int NOT NULL,
    [DiagnosticMessage] nvarchar(max) NULL,
    [CheckedAt] datetimeoffset NOT NULL,
    [CreatedAt] datetimeoffset NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedAt] datetimeoffset NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedAt] datetimeoffset NULL,
    [DeletedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_DeviceHealthLogs] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_DeviceHealthLogs_Devices_DeviceId] FOREIGN KEY ([DeviceId]) REFERENCES [Devices] ([Id]) ON DELETE CASCADE

    );
    PRINT '>>> Created table [dbo].[DeviceHealthLogs]';
END
GO

IF OBJECT_ID(N'[dbo].[AttendanceEvents]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AttendanceEvents] (

    [Id] uniqueidentifier NOT NULL,
    [EmployeeId] uniqueidentifier NOT NULL,
    [ArmyNumber] nvarchar(450) NOT NULL,
    [GateId] uniqueidentifier NULL,
    [DeviceId] uniqueidentifier NULL,
    [Direction] int NOT NULL,
    [EventTime] datetimeoffset NOT NULL,
    [ReceiptTime] datetimeoffset NOT NULL,
    [SourceEventId] nvarchar(max) NULL,
    [ConfidenceScore] float NULL,
    [IsSimulated] bit NOT NULL,
    [IsProcessed] bit NOT NULL,
    [CreatedAt] datetimeoffset NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedAt] datetimeoffset NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedAt] datetimeoffset NULL,
    [DeletedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_AttendanceEvents] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AttendanceEvents_Devices_DeviceId] FOREIGN KEY ([DeviceId]) REFERENCES [Devices] ([Id]),
    CONSTRAINT [FK_AttendanceEvents_Employees_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [Employees] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_AttendanceEvents_Gates_GateId] FOREIGN KEY ([GateId]) REFERENCES [Gates] ([Id])

    );
    PRINT '>>> Created table [dbo].[AttendanceEvents]';
END
GO

IF OBJECT_ID(N'[dbo].[AttendanceSessions]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AttendanceSessions] (

    [Id] uniqueidentifier NOT NULL,
    [EmployeeId] uniqueidentifier NOT NULL,
    [ArmyNumber] nvarchar(max) NOT NULL,
    [Date] datetime2 NOT NULL,
    [ShiftId] uniqueidentifier NULL,
    [FirstInTime] datetimeoffset NULL,
    [LastOutTime] datetimeoffset NULL,
    [TotalHoursWorked] float NOT NULL,
    [Status] int NOT NULL,
    [IsLate] bit NOT NULL,
    [IsEarlyDeparture] bit NOT NULL,
    [IsMissingOut] bit NOT NULL,
    [IsCorrected] bit NOT NULL,
    [CorrectionReason] nvarchar(max) NULL,
    [CreatedAt] datetimeoffset NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedAt] datetimeoffset NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedAt] datetimeoffset NULL,
    [DeletedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_AttendanceSessions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AttendanceSessions_Employees_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [Employees] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_AttendanceSessions_Shifts_ShiftId] FOREIGN KEY ([ShiftId]) REFERENCES [Shifts] ([Id])

    );
    PRINT '>>> Created table [dbo].[AttendanceSessions]';
END
GO

IF OBJECT_ID(N'[dbo].[FaceRecognitionEvents]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[FaceRecognitionEvents] (

    [Id] uniqueidentifier NOT NULL,
    [SourceEventId] nvarchar(max) NULL,
    [DeviceId] uniqueidentifier NULL,
    [GateId] uniqueidentifier NULL,
    [ArmyNumber] nvarchar(max) NOT NULL,
    [EmployeeId] uniqueidentifier NULL,
    [Confidence] float NOT NULL,
    [Direction] int NOT NULL,
    [CaptureTime] datetimeoffset NOT NULL,
    [ReceiptTime] datetimeoffset NOT NULL,
    [Decision] int NOT NULL,
    [DecisionReason] nvarchar(max) NULL,
    [IsSimulated] bit NOT NULL,
    [CreatedAt] datetimeoffset NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedAt] datetimeoffset NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedAt] datetimeoffset NULL,
    [DeletedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_FaceRecognitionEvents] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_FaceRecognitionEvents_Devices_DeviceId] FOREIGN KEY ([DeviceId]) REFERENCES [Devices] ([Id]),
    CONSTRAINT [FK_FaceRecognitionEvents_Employees_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [Employees] ([Id]),
    CONSTRAINT [FK_FaceRecognitionEvents_Gates_GateId] FOREIGN KEY ([GateId]) REFERENCES [Gates] ([Id])

    );
    PRINT '>>> Created table [dbo].[FaceRecognitionEvents]';
END
GO

IF OBJECT_ID(N'[dbo].[AttendanceCorrections]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AttendanceCorrections] (

    [Id] uniqueidentifier NOT NULL,
    [AttendanceSessionId] uniqueidentifier NOT NULL,
    [EmployeeId] uniqueidentifier NOT NULL,
    [OldInTime] datetimeoffset NULL,
    [NewInTime] datetimeoffset NULL,
    [OldOutTime] datetimeoffset NULL,
    [NewOutTime] datetimeoffset NULL,
    [Reason] nvarchar(max) NOT NULL,
    [CorrectedBy] nvarchar(max) NOT NULL,
    [CorrectedAt] datetimeoffset NOT NULL,
    [ApprovedBy] nvarchar(max) NULL,
    [CreatedAt] datetimeoffset NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [UpdatedAt] datetimeoffset NULL,
    [UpdatedBy] nvarchar(max) NULL,
    [IsDeleted] bit NOT NULL,
    [DeletedAt] datetimeoffset NULL,
    [DeletedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_AttendanceCorrections] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AttendanceCorrections_AttendanceSessions_AttendanceSessionId] FOREIGN KEY ([AttendanceSessionId]) REFERENCES [AttendanceSessions] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_AttendanceCorrections_Employees_EmployeeId] FOREIGN KEY ([EmployeeId]) REFERENCES [Employees] ([Id]) ON DELETE NO ACTION

    );
    PRINT '>>> Created table [dbo].[AttendanceCorrections]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ANPREvents_DeviceId' AND object_id = OBJECT_ID(N'[dbo].[ANPREvents]'))
BEGIN
    CREATE INDEX [IX_ANPREvents_DeviceId] ON [dbo].[ANPREvents] ([DeviceId]);
    PRINT '>>> Created index [IX_ANPREvents_DeviceId] on [ANPREvents]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ANPREvents_GateId' AND object_id = OBJECT_ID(N'[dbo].[ANPREvents]'))
BEGIN
    CREATE INDEX [IX_ANPREvents_GateId] ON [dbo].[ANPREvents] ([GateId]);
    PRINT '>>> Created index [IX_ANPREvents_GateId] on [ANPREvents]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_AspNetRoleClaims_RoleId' AND object_id = OBJECT_ID(N'[dbo].[AspNetRoleClaims]'))
BEGIN
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [dbo].[AspNetRoleClaims] ([RoleId]);
    PRINT '>>> Created index [IX_AspNetRoleClaims_RoleId] on [AspNetRoleClaims]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'RoleNameIndex' AND object_id = OBJECT_ID(N'[dbo].[AspNetRoles]'))
BEGIN
    CREATE UNIQUE INDEX [RoleNameIndex] ON [dbo].[AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;
    PRINT '>>> Created index [RoleNameIndex] on [AspNetRoles]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_AspNetUserClaims_UserId' AND object_id = OBJECT_ID(N'[dbo].[AspNetUserClaims]'))
BEGIN
    CREATE INDEX [IX_AspNetUserClaims_UserId] ON [dbo].[AspNetUserClaims] ([UserId]);
    PRINT '>>> Created index [IX_AspNetUserClaims_UserId] on [AspNetUserClaims]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_AspNetUserLogins_UserId' AND object_id = OBJECT_ID(N'[dbo].[AspNetUserLogins]'))
BEGIN
    CREATE INDEX [IX_AspNetUserLogins_UserId] ON [dbo].[AspNetUserLogins] ([UserId]);
    PRINT '>>> Created index [IX_AspNetUserLogins_UserId] on [AspNetUserLogins]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_AspNetUserRoles_RoleId' AND object_id = OBJECT_ID(N'[dbo].[AspNetUserRoles]'))
BEGIN
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [dbo].[AspNetUserRoles] ([RoleId]);
    PRINT '>>> Created index [IX_AspNetUserRoles_RoleId] on [AspNetUserRoles]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'EmailIndex' AND object_id = OBJECT_ID(N'[dbo].[AspNetUsers]'))
BEGIN
    CREATE INDEX [EmailIndex] ON [dbo].[AspNetUsers] ([NormalizedEmail]);
    PRINT '>>> Created index [EmailIndex] on [AspNetUsers]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UserNameIndex' AND object_id = OBJECT_ID(N'[dbo].[AspNetUsers]'))
BEGIN
    CREATE UNIQUE INDEX [UserNameIndex] ON [dbo].[AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;
    PRINT '>>> Created index [UserNameIndex] on [AspNetUsers]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_AttendanceCorrections_AttendanceSessionId' AND object_id = OBJECT_ID(N'[dbo].[AttendanceCorrections]'))
BEGIN
    CREATE INDEX [IX_AttendanceCorrections_AttendanceSessionId] ON [dbo].[AttendanceCorrections] ([AttendanceSessionId]);
    PRINT '>>> Created index [IX_AttendanceCorrections_AttendanceSessionId] on [AttendanceCorrections]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_AttendanceCorrections_EmployeeId' AND object_id = OBJECT_ID(N'[dbo].[AttendanceCorrections]'))
BEGIN
    CREATE INDEX [IX_AttendanceCorrections_EmployeeId] ON [dbo].[AttendanceCorrections] ([EmployeeId]);
    PRINT '>>> Created index [IX_AttendanceCorrections_EmployeeId] on [AttendanceCorrections]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_AttendanceEvents_ArmyNumber' AND object_id = OBJECT_ID(N'[dbo].[AttendanceEvents]'))
BEGIN
    CREATE INDEX [IX_AttendanceEvents_ArmyNumber] ON [dbo].[AttendanceEvents] ([ArmyNumber]);
    PRINT '>>> Created index [IX_AttendanceEvents_ArmyNumber] on [AttendanceEvents]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_AttendanceEvents_DeviceId' AND object_id = OBJECT_ID(N'[dbo].[AttendanceEvents]'))
BEGIN
    CREATE INDEX [IX_AttendanceEvents_DeviceId] ON [dbo].[AttendanceEvents] ([DeviceId]);
    PRINT '>>> Created index [IX_AttendanceEvents_DeviceId] on [AttendanceEvents]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_AttendanceEvents_EmployeeId' AND object_id = OBJECT_ID(N'[dbo].[AttendanceEvents]'))
BEGIN
    CREATE INDEX [IX_AttendanceEvents_EmployeeId] ON [dbo].[AttendanceEvents] ([EmployeeId]);
    PRINT '>>> Created index [IX_AttendanceEvents_EmployeeId] on [AttendanceEvents]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_AttendanceEvents_EventTime' AND object_id = OBJECT_ID(N'[dbo].[AttendanceEvents]'))
BEGIN
    CREATE INDEX [IX_AttendanceEvents_EventTime] ON [dbo].[AttendanceEvents] ([EventTime]);
    PRINT '>>> Created index [IX_AttendanceEvents_EventTime] on [AttendanceEvents]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_AttendanceEvents_GateId' AND object_id = OBJECT_ID(N'[dbo].[AttendanceEvents]'))
BEGIN
    CREATE INDEX [IX_AttendanceEvents_GateId] ON [dbo].[AttendanceEvents] ([GateId]);
    PRINT '>>> Created index [IX_AttendanceEvents_GateId] on [AttendanceEvents]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_AttendanceSessions_Date' AND object_id = OBJECT_ID(N'[dbo].[AttendanceSessions]'))
BEGIN
    CREATE INDEX [IX_AttendanceSessions_Date] ON [dbo].[AttendanceSessions] ([Date]);
    PRINT '>>> Created index [IX_AttendanceSessions_Date] on [AttendanceSessions]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_AttendanceSessions_EmployeeId_Date' AND object_id = OBJECT_ID(N'[dbo].[AttendanceSessions]'))
BEGIN
    CREATE UNIQUE INDEX [IX_AttendanceSessions_EmployeeId_Date] ON [dbo].[AttendanceSessions] ([EmployeeId], [Date]);
    PRINT '>>> Created index [IX_AttendanceSessions_EmployeeId_Date] on [AttendanceSessions]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_AttendanceSessions_ShiftId' AND object_id = OBJECT_ID(N'[dbo].[AttendanceSessions]'))
BEGIN
    CREATE INDEX [IX_AttendanceSessions_ShiftId] ON [dbo].[AttendanceSessions] ([ShiftId]);
    PRINT '>>> Created index [IX_AttendanceSessions_ShiftId] on [AttendanceSessions]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_AuditLogs_EntityName' AND object_id = OBJECT_ID(N'[dbo].[AuditLogs]'))
BEGIN
    CREATE INDEX [IX_AuditLogs_EntityName] ON [dbo].[AuditLogs] ([EntityName]);
    PRINT '>>> Created index [IX_AuditLogs_EntityName] on [AuditLogs]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_AuditLogs_Timestamp' AND object_id = OBJECT_ID(N'[dbo].[AuditLogs]'))
BEGIN
    CREATE INDEX [IX_AuditLogs_Timestamp] ON [dbo].[AuditLogs] ([Timestamp]);
    PRINT '>>> Created index [IX_AuditLogs_Timestamp] on [AuditLogs]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_BarrierCommandLogs_DeviceId' AND object_id = OBJECT_ID(N'[dbo].[BarrierCommandLogs]'))
BEGIN
    CREATE INDEX [IX_BarrierCommandLogs_DeviceId] ON [dbo].[BarrierCommandLogs] ([DeviceId]);
    PRINT '>>> Created index [IX_BarrierCommandLogs_DeviceId] on [BarrierCommandLogs]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_BarrierCommandLogs_GateId' AND object_id = OBJECT_ID(N'[dbo].[BarrierCommandLogs]'))
BEGIN
    CREATE INDEX [IX_BarrierCommandLogs_GateId] ON [dbo].[BarrierCommandLogs] ([GateId]);
    PRINT '>>> Created index [IX_BarrierCommandLogs_GateId] on [BarrierCommandLogs]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Departments_UnitCode' AND object_id = OBJECT_ID(N'[dbo].[Departments]'))
BEGIN
    CREATE UNIQUE INDEX [IX_Departments_UnitCode] ON [dbo].[Departments] ([UnitCode]);
    PRINT '>>> Created index [IX_Departments_UnitCode] on [Departments]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_DeviceHealthLogs_DeviceId' AND object_id = OBJECT_ID(N'[dbo].[DeviceHealthLogs]'))
BEGIN
    CREATE INDEX [IX_DeviceHealthLogs_DeviceId] ON [dbo].[DeviceHealthLogs] ([DeviceId]);
    PRINT '>>> Created index [IX_DeviceHealthLogs_DeviceId] on [DeviceHealthLogs]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Devices_DeviceCode' AND object_id = OBJECT_ID(N'[dbo].[Devices]'))
BEGIN
    CREATE UNIQUE INDEX [IX_Devices_DeviceCode] ON [dbo].[Devices] ([DeviceCode]);
    PRINT '>>> Created index [IX_Devices_DeviceCode] on [Devices]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Devices_GateId' AND object_id = OBJECT_ID(N'[dbo].[Devices]'))
BEGIN
    CREATE INDEX [IX_Devices_GateId] ON [dbo].[Devices] ([GateId]);
    PRINT '>>> Created index [IX_Devices_GateId] on [Devices]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Employees_ArmyNumber' AND object_id = OBJECT_ID(N'[dbo].[Employees]'))
BEGIN
    CREATE UNIQUE INDEX [IX_Employees_ArmyNumber] ON [dbo].[Employees] ([ArmyNumber]);
    PRINT '>>> Created index [IX_Employees_ArmyNumber] on [Employees]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Employees_DepartmentId' AND object_id = OBJECT_ID(N'[dbo].[Employees]'))
BEGIN
    CREATE INDEX [IX_Employees_DepartmentId] ON [dbo].[Employees] ([DepartmentId]);
    PRINT '>>> Created index [IX_Employees_DepartmentId] on [Employees]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Employees_ShiftId' AND object_id = OBJECT_ID(N'[dbo].[Employees]'))
BEGIN
    CREATE INDEX [IX_Employees_ShiftId] ON [dbo].[Employees] ([ShiftId]);
    PRINT '>>> Created index [IX_Employees_ShiftId] on [Employees]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_FaceRecognitionEvents_DeviceId' AND object_id = OBJECT_ID(N'[dbo].[FaceRecognitionEvents]'))
BEGIN
    CREATE INDEX [IX_FaceRecognitionEvents_DeviceId] ON [dbo].[FaceRecognitionEvents] ([DeviceId]);
    PRINT '>>> Created index [IX_FaceRecognitionEvents_DeviceId] on [FaceRecognitionEvents]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_FaceRecognitionEvents_EmployeeId' AND object_id = OBJECT_ID(N'[dbo].[FaceRecognitionEvents]'))
BEGIN
    CREATE INDEX [IX_FaceRecognitionEvents_EmployeeId] ON [dbo].[FaceRecognitionEvents] ([EmployeeId]);
    PRINT '>>> Created index [IX_FaceRecognitionEvents_EmployeeId] on [FaceRecognitionEvents]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_FaceRecognitionEvents_GateId' AND object_id = OBJECT_ID(N'[dbo].[FaceRecognitionEvents]'))
BEGIN
    CREATE INDEX [IX_FaceRecognitionEvents_GateId] ON [dbo].[FaceRecognitionEvents] ([GateId]);
    PRINT '>>> Created index [IX_FaceRecognitionEvents_GateId] on [FaceRecognitionEvents]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Gates_GateNumber' AND object_id = OBJECT_ID(N'[dbo].[Gates]'))
BEGIN
    CREATE UNIQUE INDEX [IX_Gates_GateNumber] ON [dbo].[Gates] ([GateNumber]);
    PRINT '>>> Created index [IX_Gates_GateNumber] on [Gates]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_SystemSettings_SettingKey' AND object_id = OBJECT_ID(N'[dbo].[SystemSettings]'))
BEGIN
    CREATE UNIQUE INDEX [IX_SystemSettings_SettingKey] ON [dbo].[SystemSettings] ([SettingKey]);
    PRINT '>>> Created index [IX_SystemSettings_SettingKey] on [SystemSettings]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VehicleMovements_GateId' AND object_id = OBJECT_ID(N'[dbo].[VehicleMovements]'))
BEGIN
    CREATE INDEX [IX_VehicleMovements_GateId] ON [dbo].[VehicleMovements] ([GateId]);
    PRINT '>>> Created index [IX_VehicleMovements_GateId] on [VehicleMovements]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VehicleMovements_MovementTime' AND object_id = OBJECT_ID(N'[dbo].[VehicleMovements]'))
BEGIN
    CREATE INDEX [IX_VehicleMovements_MovementTime] ON [dbo].[VehicleMovements] ([MovementTime]);
    PRINT '>>> Created index [IX_VehicleMovements_MovementTime] on [VehicleMovements]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VehicleMovements_VehicleId' AND object_id = OBJECT_ID(N'[dbo].[VehicleMovements]'))
BEGIN
    CREATE INDEX [IX_VehicleMovements_VehicleId] ON [dbo].[VehicleMovements] ([VehicleId]);
    PRINT '>>> Created index [IX_VehicleMovements_VehicleId] on [VehicleMovements]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VehicleMovements_VehicleNumber' AND object_id = OBJECT_ID(N'[dbo].[VehicleMovements]'))
BEGIN
    CREATE INDEX [IX_VehicleMovements_VehicleNumber] ON [dbo].[VehicleMovements] ([VehicleNumber]);
    PRINT '>>> Created index [IX_VehicleMovements_VehicleNumber] on [VehicleMovements]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Vehicles_VehicleNumber' AND object_id = OBJECT_ID(N'[dbo].[Vehicles]'))
BEGIN
    CREATE UNIQUE INDEX [IX_Vehicles_VehicleNumber] ON [dbo].[Vehicles] ([VehicleNumber]);
    PRINT '>>> Created index [IX_Vehicles_VehicleNumber] on [Vehicles]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VisitorApprovals_VisitorId' AND object_id = OBJECT_ID(N'[dbo].[VisitorApprovals]'))
BEGIN
    CREATE INDEX [IX_VisitorApprovals_VisitorId] ON [dbo].[VisitorApprovals] ([VisitorId]);
    PRINT '>>> Created index [IX_VisitorApprovals_VisitorId] on [VisitorApprovals]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Visitors_IdNumber' AND object_id = OBJECT_ID(N'[dbo].[Visitors]'))
BEGIN
    CREATE INDEX [IX_Visitors_IdNumber] ON [dbo].[Visitors] ([IdNumber]);
    PRINT '>>> Created index [IX_Visitors_IdNumber] on [Visitors]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Visitors_PermissionValidUntil' AND object_id = OBJECT_ID(N'[dbo].[Visitors]'))
BEGIN
    CREATE INDEX [IX_Visitors_PermissionValidUntil] ON [dbo].[Visitors] ([PermissionValidUntil]);
    PRINT '>>> Created index [IX_Visitors_PermissionValidUntil] on [Visitors]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VisitorVisits_GateId' AND object_id = OBJECT_ID(N'[dbo].[VisitorVisits]'))
BEGIN
    CREATE INDEX [IX_VisitorVisits_GateId] ON [dbo].[VisitorVisits] ([GateId]);
    PRINT '>>> Created index [IX_VisitorVisits_GateId] on [VisitorVisits]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VisitorVisits_InTime' AND object_id = OBJECT_ID(N'[dbo].[VisitorVisits]'))
BEGIN
    CREATE INDEX [IX_VisitorVisits_InTime] ON [dbo].[VisitorVisits] ([InTime]);
    PRINT '>>> Created index [IX_VisitorVisits_InTime] on [VisitorVisits]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VisitorVisits_Status' AND object_id = OBJECT_ID(N'[dbo].[VisitorVisits]'))
BEGIN
    CREATE INDEX [IX_VisitorVisits_Status] ON [dbo].[VisitorVisits] ([Status]);
    PRINT '>>> Created index [IX_VisitorVisits_Status] on [VisitorVisits]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VisitorVisits_VisitorId' AND object_id = OBJECT_ID(N'[dbo].[VisitorVisits]'))
BEGIN
    CREATE INDEX [IX_VisitorVisits_VisitorId] ON [dbo].[VisitorVisits] ([VisitorId]);
    PRINT '>>> Created index [IX_VisitorVisits_VisitorId] on [VisitorVisits]';
END
GO



IF COL_LENGTH(N'[dbo].[Devices]', N'ChannelId') IS NULL
BEGIN
    ALTER TABLE [dbo].[Devices] ADD [ChannelId] nvarchar(max) NULL;
    PRINT '>>> Added column [ChannelId] to table [Devices]';
END
GO

IF COL_LENGTH(N'[dbo].[Devices]', N'CommunicationProtocol') IS NULL
BEGIN
    ALTER TABLE [dbo].[Devices] ADD [CommunicationProtocol] nvarchar(max) NOT NULL DEFAULT N'';
    PRINT '>>> Added column [CommunicationProtocol] to table [Devices]';
END
GO

IF COL_LENGTH(N'[dbo].[Devices]', N'Direction') IS NULL
BEGIN
    ALTER TABLE [dbo].[Devices] ADD [Direction] nvarchar(max) NOT NULL DEFAULT N'';
    PRINT '>>> Added column [Direction] to table [Devices]';
END
GO

IF COL_LENGTH(N'[dbo].[Devices]', N'PulseDurationMs') IS NULL
BEGIN
    ALTER TABLE [dbo].[Devices] ADD [PulseDurationMs] int NOT NULL DEFAULT 0;
    PRINT '>>> Added column [PulseDurationMs] to table [Devices]';
END
GO

IF COL_LENGTH(N'[dbo].[Devices]', N'RelayChannel') IS NULL
BEGIN
    ALTER TABLE [dbo].[Devices] ADD [RelayChannel] nvarchar(max) NULL;
    PRINT '>>> Added column [RelayChannel] to table [Devices]';
END
GO

IF COL_LENGTH(N'[dbo].[Devices]', N'RtspUrl') IS NULL
BEGIN
    ALTER TABLE [dbo].[Devices] ADD [RtspUrl] nvarchar(max) NULL;
    PRINT '>>> Added column [RtspUrl] to table [Devices]';
END
GO






-- -----------------------------------------------------------------------------------------

-- ==============================================================================
-- 29. TABLE: UserNotifications
-- ==============================================================================
IF OBJECT_ID(N'[dbo].[UserNotifications]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[UserNotifications] (
        [Id] uniqueidentifier NOT NULL,
        [TargetUserId] nvarchar(450) NOT NULL DEFAULT '',
        [TargetUsername] nvarchar(450) NOT NULL DEFAULT '',
        [Title] nvarchar(200) NOT NULL,
        [Message] nvarchar(1000) NOT NULL,
        [Category] nvarchar(50) NOT NULL DEFAULT 'VisitorPass',
        [ReferenceId] nvarchar(100) NULL,
        [IsRead] bit NOT NULL DEFAULT 0,
        [CreatedAt] datetimeoffset NOT NULL,
        CONSTRAINT [PK_UserNotifications] PRIMARY KEY ([Id])
    );
    PRINT '>>> Created table [dbo].[UserNotifications]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_UserNotifications_TargetUsername' AND object_id = OBJECT_ID(N'[dbo].[UserNotifications]'))
BEGIN
    CREATE INDEX [IX_UserNotifications_TargetUsername] ON [dbo].[UserNotifications] ([TargetUsername]);
    PRINT '>>> Created index [IX_UserNotifications_TargetUsername] on [UserNotifications]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_UserNotifications_TargetUsername_IsRead' AND object_id = OBJECT_ID(N'[dbo].[UserNotifications]'))
BEGIN
    CREATE INDEX [IX_UserNotifications_TargetUsername_IsRead] ON [dbo].[UserNotifications] ([TargetUsername], [IsRead]);
    PRINT '>>> Created index [IX_UserNotifications_TargetUsername_IsRead] on [UserNotifications]';
END
GO

-- ==============================================================================
-- 30. TABLE: Lanes
-- ==============================================================================
IF OBJECT_ID(N'[dbo].[Lanes]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Lanes] (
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
        CONSTRAINT [PK_Lanes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Lanes_Gates_GateId] FOREIGN KEY ([GateId]) REFERENCES [Gates] ([Id]) ON DELETE SET NULL
    );
    PRINT '>>> Created table [dbo].[Lanes]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Lanes_GateId' AND object_id = OBJECT_ID(N'[dbo].[Lanes]'))
BEGIN
    CREATE INDEX [IX_Lanes_GateId] ON [dbo].[Lanes] ([GateId]);
    PRINT '>>> Created index [IX_Lanes_GateId] on [Lanes]';
END
GO

-- ==============================================================================
-- 31. TABLE: Ranks
-- ==============================================================================
IF OBJECT_ID(N'[dbo].[Ranks]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Ranks] (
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
    PRINT '>>> Created table [dbo].[Ranks]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Ranks_RankCode' AND object_id = OBJECT_ID(N'[dbo].[Ranks]'))
BEGIN
    CREATE UNIQUE INDEX [IX_Ranks_RankCode] ON [dbo].[Ranks] ([RankCode]);
    PRINT '>>> Created index [IX_Ranks_RankCode] on [Ranks]';
END
GO

-- ==============================================================================
-- 32. TABLE: Appointments
-- ==============================================================================
IF OBJECT_ID(N'[dbo].[Appointments]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Appointments] (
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
    PRINT '>>> Created table [dbo].[Appointments]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Appointments_AppointmentCode' AND object_id = OBJECT_ID(N'[dbo].[Appointments]'))
BEGIN
    CREATE UNIQUE INDEX [IX_Appointments_AppointmentCode] ON [dbo].[Appointments] ([AppointmentCode]);
    PRINT '>>> Created index [IX_Appointments_AppointmentCode] on [Appointments]';
END
GO

-- ==============================================================================
-- 33. TABLE: VisitPurposes
-- ==============================================================================
IF OBJECT_ID(N'[dbo].[VisitPurposes]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[VisitPurposes] (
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
    PRINT '>>> Created table [dbo].[VisitPurposes]';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VisitPurposes_PurposeCode' AND object_id = OBJECT_ID(N'[dbo].[VisitPurposes]'))
BEGIN
    CREATE UNIQUE INDEX [IX_VisitPurposes_PurposeCode] ON [dbo].[VisitPurposes] ([PurposeCode]);
    PRINT '>>> Created index [IX_VisitPurposes_PurposeCode] on [VisitPurposes]';
END
GO


-- PART 3: MASTER BASELINE & SEED DATA
-- -----------------------------------------------------------------------------------------
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

PRINT '>>> Seeding Master Baseline Data (Roles, Admin, Gates, Settings, Purposes, Shifts)...';
GO

-- 1. Identity Roles
IF NOT EXISTS (SELECT 1 FROM [dbo].[AspNetRoles] WHERE [NormalizedName] = 'ADMIN')
    INSERT INTO [dbo].[AspNetRoles] ([Id], [Name], [NormalizedName], [Description], [ConcurrencyStamp])
    VALUES (NEWID(), 'Admin', 'ADMIN', 'System Administrator with full access', NEWID());

IF NOT EXISTS (SELECT 1 FROM [dbo].[AspNetRoles] WHERE [NormalizedName] = 'SUPERADMIN')
    INSERT INTO [dbo].[AspNetRoles] ([Id], [Name], [NormalizedName], [Description], [ConcurrencyStamp])
    VALUES (NEWID(), 'SuperAdmin', 'SUPERADMIN', 'Super Administrator with security privilege', NEWID());

IF NOT EXISTS (SELECT 1 FROM [dbo].[AspNetRoles] WHERE [NormalizedName] = 'OPERATOR')
    INSERT INTO [dbo].[AspNetRoles] ([Id], [Name], [NormalizedName], [Description], [ConcurrencyStamp])
    VALUES (NEWID(), 'Operator', 'OPERATOR', 'Gate & Barrier Operator', NEWID());

IF NOT EXISTS (SELECT 1 FROM [dbo].[AspNetRoles] WHERE [NormalizedName] = 'GUARD')
    INSERT INTO [dbo].[AspNetRoles] ([Id], [Name], [NormalizedName], [Description], [ConcurrencyStamp])
    VALUES (NEWID(), 'Guard', 'GUARD', 'Physical Checkpoint Guard', NEWID());
GO

-- 2. Default Admin User (Password: Admin@123)
IF NOT EXISTS (SELECT 1 FROM [dbo].[AspNetUsers] WHERE [NormalizedUserName] = 'ADMIN')
BEGIN
    DECLARE @AdminId NVARCHAR(450) = NEWID();
    INSERT INTO [dbo].[AspNetUsers] (
        [Id], [FullName], [ArmyNumber], [Rank], [IsActive], [CreatedAt],
        [UserName], [NormalizedUserName], [Email], [NormalizedEmail],
        [EmailConfirmed], [PasswordHash], [SecurityStamp], [ConcurrencyStamp],
        [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEnabled], [AccessFailedCount]
    ) VALUES (
        @AdminId, 'Base System Administrator', 'ADM-001', 'Admin', 1, SYSDATETIMEOFFSET(),
        'admin', 'ADMIN', 'admin@vmfsys.mil', 'ADMIN@VMFSYS.MIL',
        1, 'AQAAAAIAAYagAAAAEPXfXbB+e/f4WpL4gRzO/KjH5GqfV0zG0UvL/17n3Q1b8qK/3Z4M/Q8j1G1t4Kqf+A==', NEWID(), NEWID(),
        1, 0, 0, 0
    );

    DECLARE @AdminRoleId NVARCHAR(450) = (SELECT TOP 1 [Id] FROM [dbo].[AspNetRoles] WHERE [NormalizedName] = 'ADMIN');
    IF @AdminRoleId IS NOT NULL
        INSERT INTO [dbo].[AspNetUserRoles] ([UserId], [RoleId]) VALUES (@AdminId, @AdminRoleId);

    PRINT '>>> Seeded Default Admin User (admin / Admin@123)';
END
GO

-- 3. System Baseline Settings
IF NOT EXISTS (SELECT 1 FROM [dbo].[SystemSettings] WHERE [SettingKey] = 'ANPR.PlateConfidenceThreshold')
    INSERT INTO [dbo].[SystemSettings] ([Id], [SettingKey], [SettingValue], [Description], [Group], [IsEncrypted], [CreatedAt], [IsDeleted])
    VALUES (NEWID(), 'ANPR.PlateConfidenceThreshold', '0.65', 'Minimum OCR confidence threshold to auto-trigger barrier', 'ANPR', 0, SYSDATETIMEOFFSET(), 0);

IF NOT EXISTS (SELECT 1 FROM [dbo].[SystemSettings] WHERE [SettingKey] = 'Attendance.GracePeriodMinutes')
    INSERT INTO [dbo].[SystemSettings] ([Id], [SettingKey], [SettingValue], [Description], [Group], [IsEncrypted], [CreatedAt], [IsDeleted])
    VALUES (NEWID(), 'Attendance.GracePeriodMinutes', '15', 'Grace minutes before marking late arrival', 'Attendance', 0, SYSDATETIMEOFFSET(), 0);

IF NOT EXISTS (SELECT 1 FROM [dbo].[SystemSettings] WHERE [SettingKey] = 'Security.RequireSupervisorApproval')
    INSERT INTO [dbo].[SystemSettings] ([Id], [SettingKey], [SettingValue], [Description], [Group], [IsEncrypted], [CreatedAt], [IsDeleted])
    VALUES (NEWID(), 'Security.RequireSupervisorApproval', 'true', 'Require supervisor approval for non-whitelisted visitors', 'Security', 0, SYSDATETIMEOFFSET(), 0);

IF NOT EXISTS (SELECT 1 FROM [dbo].[SystemSettings] WHERE [SettingKey] = 'Base.Name')
    INSERT INTO [dbo].[SystemSettings] ([Id], [SettingKey], [SettingValue], [Description], [Group], [IsEncrypted], [CreatedAt], [IsDeleted])
    VALUES (NEWID(), 'Base.Name', 'Western Command Garrison', 'Installation Garrison Base Facility Name', 'General', 0, SYSDATETIMEOFFSET(), 0);
GO

-- 4. Baseline Gates & Lanes
IF NOT EXISTS (SELECT 1 FROM [dbo].[Gates] WHERE [GateNumber] = 'GATE-01')
BEGIN
    DECLARE @Gate1Id UNIQUEIDENTIFIER = NEWID();
    INSERT INTO [dbo].[Gates] ([Id], [GateNumber], [GateName], [GateType], [Location], [IsActive], [Description], [CreatedAt], [IsDeleted])
    VALUES (@Gate1Id, 'GATE-01', 'Main Entry Gate 1', 'Vehicle', 'Main Garrison Arterial Highway', 1, 'Primary Entry/Exit Gate', SYSDATETIMEOFFSET(), 0);

    INSERT INTO [dbo].[Lanes] (
        [Id], [LaneName], [Direction], [Location], [GateId], 
        [CameraIp], [CameraPort], [ControllerIp], [ControllerPort], [RelayChannel], [PulseDurationMs],
        [OnlineStatus], [IsActive], [CreatedAt], [IsDeleted]
    ) VALUES 
        (NEWID(), 'Lane 1 - Inbound FastTrack', 'IN', 'Gate 1 Left', @Gate1Id, '192.168.1.101', 8000, '192.168.0.66', 2000, 'Relay 1', 1500, 'Online', 1, SYSDATETIMEOFFSET(), 0),
        (NEWID(), 'Lane 2 - Outbound Standard', 'OUT', 'Gate 1 Right', @Gate1Id, '192.168.1.102', 8000, '192.168.0.66', 2000, 'Relay 1', 1500, 'Online', 1, SYSDATETIMEOFFSET(), 0);
END

IF NOT EXISTS (SELECT 1 FROM [dbo].[Gates] WHERE [GateNumber] = 'GATE-02')
BEGIN
    DECLARE @Gate2Id UNIQUEIDENTIFIER = NEWID();
    INSERT INTO [dbo].[Gates] ([Id], [GateNumber], [GateName], [GateType], [Location], [IsActive], [Description], [CreatedAt], [IsDeleted])
    VALUES (@Gate2Id, 'GATE-02', 'North Logistics Gate 2', 'Vehicle', 'North Logistics & Supply Ring', 1, 'Heavy Logistics & Convoy Gate', SYSDATETIMEOFFSET(), 0);

    INSERT INTO [dbo].[Lanes] (
        [Id], [LaneName], [Direction], [Location], [GateId], 
        [CameraIp], [CameraPort], [ControllerIp], [ControllerPort], [RelayChannel], [PulseDurationMs],
        [OnlineStatus], [IsActive], [CreatedAt], [IsDeleted]
    ) VALUES 
        (NEWID(), 'Lane 3 - Supply Inbound', 'IN', 'Gate 2 In', @Gate2Id, '192.168.1.103', 8000, '192.168.0.66', 2000, 'Relay 1', 1500, 'Online', 1, SYSDATETIMEOFFSET(), 0),
        (NEWID(), 'Lane 4 - Supply Outbound', 'OUT', 'Gate 2 Out', @Gate2Id, '192.168.1.104', 8000, '192.168.0.66', 2000, 'Relay 1', 1500, 'Online', 1, SYSDATETIMEOFFSET(), 0);
END
GO

-- 5. Baseline Shifts
IF NOT EXISTS (SELECT 1 FROM [dbo].[Shifts] WHERE [ShiftName] = 'General Duty Shift')
    INSERT INTO [dbo].[Shifts] ([Id], [ShiftName], [StartTime], [EndTime], [GracePeriodMinutes], [LateThresholdMinutes], [EarlyDepartureMinutes], [IsOvernight], [IsActive], [Description], [CreatedAt], [IsDeleted])
    VALUES (NEWID(), 'General Duty Shift', '08:30:00', '17:30:00', 15, 30, 30, 0, 1, 'Standard 0830 to 1730 General Duty Shift', SYSDATETIMEOFFSET(), 0);

IF NOT EXISTS (SELECT 1 FROM [dbo].[Shifts] WHERE [ShiftName] = 'Morning Duty Shift')
    INSERT INTO [dbo].[Shifts] ([Id], [ShiftName], [StartTime], [EndTime], [GracePeriodMinutes], [LateThresholdMinutes], [EarlyDepartureMinutes], [IsOvernight], [IsActive], [Description], [CreatedAt], [IsDeleted])
    VALUES (NEWID(), 'Morning Duty Shift', '06:00:00', '14:00:00', 15, 30, 30, 0, 1, '0600 to 1400 Morning Guard Duty Shift', SYSDATETIMEOFFSET(), 0);

IF NOT EXISTS (SELECT 1 FROM [dbo].[Shifts] WHERE [ShiftName] = 'Evening Duty Shift')
    INSERT INTO [dbo].[Shifts] ([Id], [ShiftName], [StartTime], [EndTime], [GracePeriodMinutes], [LateThresholdMinutes], [EarlyDepartureMinutes], [IsOvernight], [IsActive], [Description], [CreatedAt], [IsDeleted])
    VALUES (NEWID(), 'Evening Duty Shift', '14:00:00', '22:00:00', 15, 30, 30, 0, 1, '1400 to 2200 Evening Guard Duty Shift', SYSDATETIMEOFFSET(), 0);
GO

-- 6. Baseline Visit Purposes
IF NOT EXISTS (SELECT 1 FROM [dbo].[VisitPurposes] WHERE [PurposeCode] = 'PUR-CONF')
    INSERT INTO [dbo].[VisitPurposes] ([Id], [PurposeCode], [PurposeName], [Category], [RequiresEscort], [IsActive], [CreatedAt], [IsDeleted])
    VALUES (NEWID(), 'PUR-CONF', 'Official Military Conference & Briefing', 'Official', 0, 1, SYSDATETIMEOFFSET(), 0);

IF NOT EXISTS (SELECT 1 FROM [dbo].[VisitPurposes] WHERE [PurposeCode] = 'PUR-ASC')
    INSERT INTO [dbo].[VisitPurposes] ([Id], [PurposeCode], [PurposeName], [Category], [RequiresEscort], [IsActive], [CreatedAt], [IsDeleted])
    VALUES (NEWID(), 'PUR-ASC', 'ASC Ration & Supply Convoy', 'Logistics', 0, 1, SYSDATETIMEOFFSET(), 0);

IF NOT EXISTS (SELECT 1 FROM [dbo].[VisitPurposes] WHERE [PurposeCode] = 'PUR-MED')
    INSERT INTO [dbo].[VisitPurposes] ([Id], [PurposeCode], [PurposeName], [Category], [RequiresEscort], [IsActive], [CreatedAt], [IsDeleted])
    VALUES (NEWID(), 'PUR-MED', 'Base Hospital & Medical Facility', 'Medical', 0, 1, SYSDATETIMEOFFSET(), 0);

IF NOT EXISTS (SELECT 1 FROM [dbo].[VisitPurposes] WHERE [PurposeCode] = 'PUR-VEND')
    INSERT INTO [dbo].[VisitPurposes] ([Id], [PurposeCode], [PurposeName], [Category], [RequiresEscort], [IsActive], [CreatedAt], [IsDeleted])
    VALUES (NEWID(), 'PUR-VEND', 'Vendor & Commercial Contractor Work', 'Commercial', 1, 1, SYSDATETIMEOFFSET(), 0);
GO
PRINT '>>> Master Baseline Seed Data Applied.';
GO


-- -----------------------------------------------------------------------------------------
-- 7. Baseline Military & Garrison Ranks
IF NOT EXISTS (SELECT 1 FROM [dbo].[Ranks] WHERE [RankCode] = 'GEN')
    INSERT INTO [dbo].[Ranks] ([Id], [RankCode], [RankName], [Category], [SeniorityOrder], [IsActive], [Description], [CreatedAt], [IsDeleted])
    VALUES (NEWID(), 'GEN', 'General', 'Officers', 1, 1, 'Chief of Army Staff / Apex Commander', SYSDATETIMEOFFSET(), 0);

IF NOT EXISTS (SELECT 1 FROM [dbo].[Ranks] WHERE [RankCode] = 'BRIG')
    INSERT INTO [dbo].[Ranks] ([Id], [RankCode], [RankName], [Category], [SeniorityOrder], [IsActive], [Description], [CreatedAt], [IsDeleted])
    VALUES (NEWID(), 'BRIG', 'Brigadier', 'Officers', 4, 1, 'Brigade Commander / Station Commander', SYSDATETIMEOFFSET(), 0);

IF NOT EXISTS (SELECT 1 FROM [dbo].[Ranks] WHERE [RankCode] = 'COL')
    INSERT INTO [dbo].[Ranks] ([Id], [RankCode], [RankName], [Category], [SeniorityOrder], [IsActive], [Description], [CreatedAt], [IsDeleted])
    VALUES (NEWID(), 'COL', 'Colonel', 'Officers', 5, 1, 'Commanding Officer (CO)', SYSDATETIMEOFFSET(), 0);

IF NOT EXISTS (SELECT 1 FROM [dbo].[Ranks] WHERE [RankCode] = 'MAJ')
    INSERT INTO [dbo].[Ranks] ([Id], [RankCode], [RankName], [Category], [SeniorityOrder], [IsActive], [Description], [CreatedAt], [IsDeleted])
    VALUES (NEWID(), 'MAJ', 'Major', 'Officers', 7, 1, 'Company Commander', SYSDATETIMEOFFSET(), 0);

IF NOT EXISTS (SELECT 1 FROM [dbo].[Ranks] WHERE [RankCode] = 'CAPT')
    INSERT INTO [dbo].[Ranks] ([Id], [RankCode], [RankName], [Category], [SeniorityOrder], [IsActive], [Description], [CreatedAt], [IsDeleted])
    VALUES (NEWID(), 'CAPT', 'Captain', 'Officers', 8, 1, 'Adjutant / Technical Officer', SYSDATETIMEOFFSET(), 0);

IF NOT EXISTS (SELECT 1 FROM [dbo].[Ranks] WHERE [RankCode] = 'SM')
    INSERT INTO [dbo].[Ranks] ([Id], [RankCode], [RankName], [Category], [SeniorityOrder], [IsActive], [Description], [CreatedAt], [IsDeleted])
    VALUES (NEWID(), 'SM', 'Subedar Major', 'JCO', 10, 1, 'Senior JCO of Unit', SYSDATETIMEOFFSET(), 0);

IF NOT EXISTS (SELECT 1 FROM [dbo].[Ranks] WHERE [RankCode] = 'HAV')
    INSERT INTO [dbo].[Ranks] ([Id], [RankCode], [RankName], [Category], [SeniorityOrder], [IsActive], [Description], [CreatedAt], [IsDeleted])
    VALUES (NEWID(), 'HAV', 'Havildar', 'Other Ranks', 13, 1, 'Non-Commissioned Officer (NCO)', SYSDATETIMEOFFSET(), 0);

IF NOT EXISTS (SELECT 1 FROM [dbo].[Ranks] WHERE [RankCode] = 'SEP')
    INSERT INTO [dbo].[Ranks] ([Id], [RankCode], [RankName], [Category], [SeniorityOrder], [IsActive], [Description], [CreatedAt], [IsDeleted])
    VALUES (NEWID(), 'SEP', 'Sepoy / Soldier', 'Other Ranks', 16, 1, 'Infantry / Services Personnel', SYSDATETIMEOFFSET(), 0);
GO

-- 8. Baseline Appointments
IF NOT EXISTS (SELECT 1 FROM [dbo].[Appointments] WHERE [AppointmentCode] = 'CO')
    INSERT INTO [dbo].[Appointments] ([Id], [AppointmentCode], [AppointmentName], [Category], [SeniorityLevel], [IsActive], [Description], [CreatedAt], [IsDeleted])
    VALUES (NEWID(), 'CO', 'Commanding Officer', 'Command', 1, 1, 'Battalion / Station Commander', SYSDATETIMEOFFSET(), 0);

IF NOT EXISTS (SELECT 1 FROM [dbo].[Appointments] WHERE [AppointmentCode] = 'ADJ')
    INSERT INTO [dbo].[Appointments] ([Id], [AppointmentCode], [AppointmentName], [Category], [SeniorityLevel], [IsActive], [Description], [CreatedAt], [IsDeleted])
    VALUES (NEWID(), 'ADJ', 'Adjutant', 'Staff', 3, 1, 'Principal Discipline & Security Staff', SYSDATETIMEOFFSET(), 0);

IF NOT EXISTS (SELECT 1 FROM [dbo].[Appointments] WHERE [AppointmentCode] = 'BSO')
    INSERT INTO [dbo].[Appointments] ([Id], [AppointmentCode], [AppointmentName], [Category], [SeniorityLevel], [IsActive], [Description], [CreatedAt], [IsDeleted])
    VALUES (NEWID(), 'BSO', 'Base Security Officer', 'Security', 6, 1, 'Perimeter & Automated Gate Security Head', SYSDATETIMEOFFSET(), 0);

IF NOT EXISTS (SELECT 1 FROM [dbo].[Appointments] WHERE [AppointmentCode] = 'SENTRY-CDR')
    INSERT INTO [dbo].[Appointments] ([Id], [AppointmentCode], [AppointmentName], [Category], [SeniorityLevel], [IsActive], [Description], [CreatedAt], [IsDeleted])
    VALUES (NEWID(), 'SENTRY-CDR', 'Gate Sentry Commander', 'Security', 10, 1, 'Gate Post NCO in charge of sentries', SYSDATETIMEOFFSET(), 0);

IF NOT EXISTS (SELECT 1 FROM [dbo].[Appointments] WHERE [AppointmentCode] = 'MTO')
    INSERT INTO [dbo].[Appointments] ([Id], [AppointmentCode], [AppointmentName], [Category], [SeniorityLevel], [IsActive], [Description], [CreatedAt], [IsDeleted])
    VALUES (NEWID(), 'MTO', 'Mechanical Transport Officer', 'Logistics', 11, 1, 'Fleet, Vehicles & Barrier Movement In-charge', SYSDATETIMEOFFSET(), 0);
GO


-- PART 4: HIGH-PERFORMANCE COVERING INDEXES
-- -----------------------------------------------------------------------------------------
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

PRINT '>>> Applying High-Performance Covering Indexes for Production Zero-Memory Queries...';
GO

-- 1. Vehicle Movements
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_VehicleMovements_Perf_Covering' AND object_id = OBJECT_ID('VehicleMovements'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_VehicleMovements_Perf_Covering] 
    ON [dbo].[VehicleMovements] ([MovementTime] DESC, [Direction], [Decision])
    INCLUDE ([Id], [VehicleId], [VehicleNumber], [GateId], [GateName], [DriverName], [DriverMobile], [IsDeleted], [IsSimulated]);
    PRINT '>>> Created IX_VehicleMovements_Perf_Covering';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_VehicleMovements_Gate_Time' AND object_id = OBJECT_ID('VehicleMovements'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_VehicleMovements_Gate_Time]
    ON [dbo].[VehicleMovements] ([GateId], [MovementTime] DESC)
    INCLUDE ([VehicleNumber], [Direction], [Decision], [IsDeleted]);
    PRINT '>>> Created IX_VehicleMovements_Gate_Time';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_VehicleMovements_VehId_Time_Desc' AND object_id = OBJECT_ID('VehicleMovements'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_VehicleMovements_VehId_Time_Desc]
    ON [dbo].[VehicleMovements] ([VehicleId], [MovementTime] DESC)
    INCLUDE ([Direction], [Decision], [GateName]);
    PRINT '>>> Created IX_VehicleMovements_VehId_Time_Desc';
END
GO

-- 2. Vehicles
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Vehicles_Perf_Lookup' AND object_id = OBJECT_ID('Vehicles'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Vehicles_Perf_Lookup]
    ON [dbo].[Vehicles] ([IsDeleted], [VehicleStatus], [SrNo])
    INCLUDE ([VehicleNumber], [OwnerName], [OwnerOrganisation], [MobileNumber], [VehicleType], [CreatedAt]);
    PRINT '>>> Created IX_Vehicles_Perf_Lookup';
END
GO

-- 3. Visitor Visits
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_VisitorVisits_Visitor_InTime' AND object_id = OBJECT_ID('VisitorVisits'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_VisitorVisits_Visitor_InTime]
    ON [dbo].[VisitorVisits] ([VisitorId], [InTime] DESC)
    INCLUDE ([Status], [OutTime], [PassNumber], [VehicleNumber], [GateName], [IsDeleted]);
    PRINT '>>> Created IX_VisitorVisits_Visitor_InTime';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_VisitorVisits_Status_Inside' AND object_id = OBJECT_ID('VisitorVisits'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_VisitorVisits_Status_Inside]
    ON [dbo].[VisitorVisits] ([Status], [InTime] DESC)
    INCLUDE ([VisitorId], [GateId], [PassNumber], [VehicleNumber], [IsDeleted]);
    PRINT '>>> Created IX_VisitorVisits_Status_Inside';
END
GO

-- 4. Visitors
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Visitors_Lookup' AND object_id = OBJECT_ID('Visitors'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Visitors_Lookup]
    ON [dbo].[Visitors] ([IsDeleted], [AuthorizationStatus], [SrNo])
    INCLUDE ([Name], [IdNumber], [MobileNumber], [Purpose], [MeetingWithWhom], [PermissionValidUntil]);
    PRINT '>>> Created IX_Visitors_Lookup';
END
GO

-- 5. Attendance Sessions & Events
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_AttendanceSessions_Emp_Date' AND object_id = OBJECT_ID('AttendanceSessions'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_AttendanceSessions_Emp_Date]
    ON [dbo].[AttendanceSessions] ([EmployeeId], [Date])
    INCLUDE ([FirstInTime], [LastOutTime], [TotalHoursWorked], [Status], [IsLate], [IsDeleted]);
    PRINT '>>> Created IX_AttendanceSessions_Emp_Date';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_AttendanceEvents_Emp_Time' AND object_id = OBJECT_ID('AttendanceEvents'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_AttendanceEvents_Emp_Time]
    ON [dbo].[AttendanceEvents] ([EmployeeId], [EventTime] DESC)
    INCLUDE ([GateId], [Direction], [ConfidenceScore], [IsDeleted]);
    PRINT '>>> Created IX_AttendanceEvents_Emp_Time';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_AttendanceEvents_Gate_Time' AND object_id = OBJECT_ID('AttendanceEvents'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_AttendanceEvents_Gate_Time]
    ON [dbo].[AttendanceEvents] ([GateId], [EventTime] DESC)
    INCLUDE ([EmployeeId], [ArmyNumber], [Direction], [ConfidenceScore], [IsDeleted]);
    PRINT '>>> Created IX_AttendanceEvents_Gate_Time';
END
GO

-- 6. Employees
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Employees_Lookup' AND object_id = OBJECT_ID('Employees'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Employees_Lookup]
    ON [dbo].[Employees] ([IsDeleted], [AuthorizationStatus], [SrNo])
    INCLUDE ([ArmyNumber], [Rank], [Name], [UnitBranch], [Appointment], [MobileNumber], [DepartmentId], [ShiftId]);
    PRINT '>>> Created IX_Employees_Lookup';
END
GO
PRINT '>>> High-Performance Covering Indexes Applied.';
GO


-- -----------------------------------------------------------------------------------------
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