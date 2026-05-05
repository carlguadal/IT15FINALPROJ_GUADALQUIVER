-- =============================================
-- SYNCHRONO PRMS Database Creation Script (SSMS Version)
-- Database: IT15_FINALPROJ
-- Run this in SQL Server Management Studio
-- =============================================

USE [master]


-- Drop database if exists
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'IT15_FINALPROJ')
BEGIN
    ALTER DATABASE [IT15_FINALPROJ] SET SINGLE_USER WITH ROLLBACK IMMEDIATE
    DROP DATABASE [IT15_FINALPROJ]
END


-- Create database
CREATE DATABASE [IT15_FINALPROJ]


USE [IT15_FINALPROJ]


-- =============================================
-- Create Tables
-- =============================================

-- Table: Roles
CREATE TABLE [dbo].[Roles] (
    [RoleId] INT IDENTITY(1,1) NOT NULL,
    [RoleName] NVARCHAR(30) NOT NULL,
    [Description] NVARCHAR(100) NULL,
    CONSTRAINT [PK_Roles] PRIMARY KEY CLUSTERED ([RoleId] ASC)
)


-- Table: Users
CREATE TABLE [dbo].[Users] (
    [UserId] INT IDENTITY(1,1) NOT NULL,
    [FirstName] NVARCHAR(50) NOT NULL,
    [LastName] NVARCHAR(50) NOT NULL,
    [Email] NVARCHAR(50) NOT NULL,
    [UserName] NVARCHAR(25) NOT NULL,
    [Password] NVARCHAR(255) NOT NULL,
    [RoleId] INT NOT NULL,
    [Status] NVARCHAR(15) NOT NULL,
    [CreatedAt] DATETIME2(7) NOT NULL,
    [IsArchived] BIT NOT NULL DEFAULT 0,
    CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED ([UserId] ASC)
)


-- Table: Projects
CREATE TABLE [dbo].[Projects] (
    [ProjectId] INT IDENTITY(1,1) NOT NULL,
    [ProjectName] NVARCHAR(30) NOT NULL,
    [Description] NVARCHAR(30) NULL,
    [StartDate] DATETIME2(7) NULL,
    [EndDate] DATETIME2(7) NULL,
    [Budget] DECIMAL(10, 2) NOT NULL,
    [Status] NVARCHAR(30) NOT NULL,
    [UserId] INT NOT NULL,
    [IsArchived] BIT NOT NULL DEFAULT 0,
    CONSTRAINT [PK_Projects] PRIMARY KEY CLUSTERED ([ProjectId] ASC)
)


-- Table: Resources
CREATE TABLE [dbo].[Resources] (
    [ResourceId] INT IDENTITY(1,1) NOT NULL,
    [UserId] INT NOT NULL,
    [SkillSet] NVARCHAR(25) NULL,
    [AvailabilityStatus] NVARCHAR(25) NOT NULL,
    [Workload] INT NOT NULL,
    [IsArchived] BIT NOT NULL DEFAULT 0,
    CONSTRAINT [PK_Resources] PRIMARY KEY CLUSTERED ([ResourceId] ASC)
)


-- Table: Tasks
CREATE TABLE [dbo].[Tasks] (
    [TaskId] INT IDENTITY(1,1) NOT NULL,
    [UserId] INT NOT NULL,
    [ProjectId] INT NOT NULL,
    [Title] NVARCHAR(30) NOT NULL,
    [Description] NVARCHAR(100) NULL,
    [Priority] NVARCHAR(30) NOT NULL,
    [Status] NVARCHAR(30) NOT NULL,
    [StartDate] DATETIME2(7) NULL,
    [DueDate] DATETIME2(7) NULL,
    [IsArchived] BIT NOT NULL DEFAULT 0,
    CONSTRAINT [PK_Tasks] PRIMARY KEY CLUSTERED ([TaskId] ASC)
)


-- Table: Budgets
CREATE TABLE [dbo].[Budgets] (
    [BudgetId] INT IDENTITY(1,1) NOT NULL,
    [ProjectId] INT NOT NULL,
    [TotalBudget] DECIMAL(10, 2) NOT NULL,
    [UsedBudget] DECIMAL(10, 2) NOT NULL,
    [RemainingBudget] DECIMAL(10, 2) NOT NULL,
    CONSTRAINT [PK_Budgets] PRIMARY KEY CLUSTERED ([BudgetId] ASC)
)


-- Table: Expenses
CREATE TABLE [dbo].[Expenses] (
    [ExpenseId] INT IDENTITY(1,1) NOT NULL,
    [ProjectId] INT NOT NULL,
    [Amount] DECIMAL(10, 2) NOT NULL,
    [Description] NVARCHAR(25) NULL,
    [Date] DATETIME2(7) NOT NULL,
    CONSTRAINT [PK_Expenses] PRIMARY KEY CLUSTERED ([ExpenseId] ASC)
)


-- Table: Reports
CREATE TABLE [dbo].[Reports] (
    [ReportId] INT IDENTITY(1,1) NOT NULL,
    [ProjectId] INT NOT NULL,
    [UserId] INT NOT NULL,
    [ReportType] INT NOT NULL,
    [GeneratedDate] DATETIME2(7) NOT NULL,
    CONSTRAINT [PK_Reports] PRIMARY KEY CLUSTERED ([ReportId] ASC)
)


-- Table: ProjectResources
CREATE TABLE [dbo].[ProjectResources] (
    [ProjResId] INT IDENTITY(1,1) NOT NULL,
    [ProjectId] INT NOT NULL,
    [ResourceId] INT NOT NULL,
    [AssignedDate] DATETIME2(7) NOT NULL,
    CONSTRAINT [PK_ProjectResources] PRIMARY KEY CLUSTERED ([ProjResId] ASC)
)


-- Table: TimeLogs
CREATE TABLE [dbo].[TimeLogs] (
    [TimeLogId] INT IDENTITY(1,1) NOT NULL,
    [TaskId] INT NOT NULL,
    [UserId] INT NOT NULL,
    [HoursWorked] DECIMAL(10, 2) NOT NULL,
    [LogDate] DATETIME2(7) NOT NULL,
    CONSTRAINT [PK_TimeLogs] PRIMARY KEY CLUSTERED ([TimeLogId] ASC)
)


-- Table: AuditLogs
CREATE TABLE [dbo].[AuditLogs] (
    [AuditLogId] INT IDENTITY(1,1) NOT NULL,
    [Action] NVARCHAR(100) NOT NULL,
    [EntityType] NVARCHAR(100) NOT NULL,
    [EntityId] INT NULL,
    [EntityName] NVARCHAR(255) NULL,
    [OldValues] NVARCHAR(MAX) NULL,
    [NewValues] NVARCHAR(MAX) NULL,
    [UserId] INT NOT NULL,
    [Timestamp] DATETIME2(7) NOT NULL DEFAULT GETDATE(),
    [IpAddress] NVARCHAR(50) NULL,
    CONSTRAINT [PK_AuditLogs] PRIMARY KEY CLUSTERED ([AuditLogId] ASC)
)


-- =============================================
-- Create Indexes
-- =============================================

CREATE INDEX [IX_Users_RoleId] ON [dbo].[Users]([RoleId] ASC)


CREATE INDEX [IX_Projects_UserId] ON [dbo].[Projects]([UserId] ASC)


CREATE UNIQUE INDEX [IX_Resources_UserId] ON [dbo].[Resources]([UserId] ASC)


CREATE INDEX [IX_Tasks_UserId] ON [dbo].[Tasks]([UserId] ASC)


CREATE INDEX [IX_Tasks_ProjectId] ON [dbo].[Tasks]([ProjectId] ASC)


CREATE UNIQUE INDEX [IX_Budgets_ProjectId] ON [dbo].[Budgets]([ProjectId] ASC)


CREATE INDEX [IX_Expenses_ProjectId] ON [dbo].[Expenses]([ProjectId] ASC)


CREATE INDEX [IX_Reports_ProjectId] ON [dbo].[Reports]([ProjectId] ASC)


CREATE INDEX [IX_Reports_UserId] ON [dbo].[Reports]([UserId] ASC)


CREATE INDEX [IX_ProjectResources_ProjectId] ON [dbo].[ProjectResources]([ProjectId] ASC)


CREATE INDEX [IX_ProjectResources_ResourceId] ON [dbo].[ProjectResources]([ResourceId] ASC)


CREATE INDEX [IX_TimeLogs_TaskId] ON [dbo].[TimeLogs]([TaskId] ASC)


CREATE INDEX [IX_TimeLogs_UserId] ON [dbo].[TimeLogs]([UserId] ASC)


CREATE INDEX [IX_AuditLogs_UserId] ON [dbo].[AuditLogs]([UserId] ASC)


CREATE INDEX [IX_AuditLogs_EntityType] ON [dbo].[AuditLogs]([EntityType] ASC)


CREATE INDEX [IX_AuditLogs_Timestamp] ON [dbo].[AuditLogs]([Timestamp] DESC)


-- =============================================
-- Create Foreign Keys
-- =============================================

ALTER TABLE [dbo].[Users]
ADD CONSTRAINT [FK_Users_Roles_RoleId] 
FOREIGN KEY([RoleId]) REFERENCES [dbo].[Roles]([RoleId]) ON DELETE CASCADE


ALTER TABLE [dbo].[Projects]
ADD CONSTRAINT [FK_Projects_Users_UserId] 
FOREIGN KEY([UserId]) REFERENCES [dbo].[Users]([UserId])


ALTER TABLE [dbo].[Resources]
ADD CONSTRAINT [FK_Resources_Users_UserId] 
FOREIGN KEY([UserId]) REFERENCES [dbo].[Users]([UserId]) ON DELETE CASCADE


ALTER TABLE [dbo].[Tasks]
ADD CONSTRAINT [FK_Tasks_Users_UserId] 
FOREIGN KEY([UserId]) REFERENCES [dbo].[Users]([UserId])


ALTER TABLE [dbo].[Tasks]
ADD CONSTRAINT [FK_Tasks_Projects_ProjectId] 
FOREIGN KEY([ProjectId]) REFERENCES [dbo].[Projects]([ProjectId]) ON DELETE CASCADE


ALTER TABLE [dbo].[Budgets]
ADD CONSTRAINT [FK_Budgets_Projects_ProjectId] 
FOREIGN KEY([ProjectId]) REFERENCES [dbo].[Projects]([ProjectId]) ON DELETE CASCADE


ALTER TABLE [dbo].[Expenses]
ADD CONSTRAINT [FK_Expenses_Projects_ProjectId] 
FOREIGN KEY([ProjectId]) REFERENCES [dbo].[Projects]([ProjectId]) ON DELETE CASCADE


ALTER TABLE [dbo].[Reports]
ADD CONSTRAINT [FK_Reports_Projects_ProjectId] 
FOREIGN KEY([ProjectId]) REFERENCES [dbo].[Projects]([ProjectId]) ON DELETE CASCADE


ALTER TABLE [dbo].[Reports]
ADD CONSTRAINT [FK_Reports_Users_UserId] 
FOREIGN KEY([UserId]) REFERENCES [dbo].[Users]([UserId])


ALTER TABLE [dbo].[ProjectResources]
ADD CONSTRAINT [FK_ProjectResources_Projects_ProjectId] 
FOREIGN KEY([ProjectId]) REFERENCES [dbo].[Projects]([ProjectId]) ON DELETE CASCADE


ALTER TABLE [dbo].[ProjectResources]
ADD CONSTRAINT [FK_ProjectResources_Resources_ResourceId] 
FOREIGN KEY([ResourceId]) REFERENCES [dbo].[Resources]([ResourceId])


ALTER TABLE [dbo].[TimeLogs]
ADD CONSTRAINT [FK_TimeLogs_Tasks_TaskId] 
FOREIGN KEY([TaskId]) REFERENCES [dbo].[Tasks]([TaskId]) ON DELETE CASCADE


ALTER TABLE [dbo].[TimeLogs]
ADD CONSTRAINT [FK_TimeLogs_Users_UserId] 
FOREIGN KEY([UserId]) REFERENCES [dbo].[Users]([UserId])


ALTER TABLE [dbo].[AuditLogs]
ADD CONSTRAINT [FK_AuditLogs_Users_UserId] 
FOREIGN KEY([UserId]) REFERENCES [dbo].[Users]([UserId])


-- =============================================
-- Insert Seed Data
-- =============================================

SET IDENTITY_INSERT [dbo].[Roles] ON

INSERT INTO [dbo].[Roles] ([RoleId], [RoleName], [Description])
VALUES 
    (1, N'Super Admin', N'Full system access'),
    (2, N'System Admin', N'DB & system management'),
    (3, N'Project Manager', N'Manages projects and reports'),
    (4, N'Finance Officer', N'Budget and expense tracking'),
    (5, N'Resource Manager', N'Manages team resources'),
    (6, N'Team Lead', N'Assigns tasks and monitors team'),
    (7, N'Developer', N'Logs time and submits outputs')

SET IDENTITY_INSERT [dbo].[Roles] OFF


SET IDENTITY_INSERT [dbo].[Users] ON

INSERT INTO [dbo].[Users] ([UserId], [FirstName], [LastName], [Email], [UserName], [Password], [RoleId], [Status], [CreatedAt])
VALUES 
    (1, N'Super', N'Admin', N'admin@synchrono.com', N'admin', N'6G94qKPK8LYNjnTllCqm2G3BUM08AzOK7yW30tfjrMc=', 1, N'Active', '2025-01-01T00:00:00.0000000')

SET IDENTITY_INSERT [dbo].[Users] OFF


-- =============================================
-- Verification
-- =============================================

PRINT 'Database IT15_FINALPROJ created successfully!'
PRINT 'Total Tables: 11'
PRINT 'Total Roles: 7'
PRINT 'Default Admin User: admin / Admin@123'
PRINT ''
PRINT 'Tables Created:'
PRINT '  1. Roles'
PRINT '  2. Users (with IsArchived)'
PRINT '  3. Projects (with IsArchived)'
PRINT '  4. Tasks (with IsArchived)'
PRINT '  5. Resources (with IsArchived)'
PRINT '  6. Budgets'
PRINT '  7. Expenses'
PRINT '  8. Reports'
PRINT '  9. ProjectResources'
PRINT ' 10. TimeLogs'
PRINT ' 11. AuditLogs'
PRINT ''
PRINT 'Archive System: ENABLED'
PRINT 'Audit Logging: ENABLED'

