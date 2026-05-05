# Before and After Comparison

## Database Schema Changes

### BEFORE (10 Tables)
```
1. Roles
2. Users
3. Projects
4. Tasks
5. Resources
6. Budgets
7. Expenses
8. Reports
9. ProjectResources
10. TimeLogs
```

### AFTER (11 Tables)
```
1. Roles
2. Users (+ IsArchived)
3. Projects (+ IsArchived)
4. Tasks (+ IsArchived)
5. Resources (+ IsArchived)
6. Budgets
7. Expenses
8. Reports
9. ProjectResources
10. TimeLogs
11. AuditLogs (NEW!)
```

---

## Users Table

### BEFORE
```sql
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
    CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED ([UserId] ASC)
)
```

### AFTER
```sql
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
    [IsArchived] BIT NOT NULL DEFAULT 0,  ← NEW!
    CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED ([UserId] ASC)
)
```

---

## Projects Table

### BEFORE
```sql
CREATE TABLE [dbo].[Projects] (
    [ProjectId] INT IDENTITY(1,1) NOT NULL,
    [ProjectName] NVARCHAR(30) NOT NULL,
    [Description] NVARCHAR(30) NULL,
    [StartDate] DATETIME2(7) NULL,
    [EndDate] DATETIME2(7) NULL,
    [Budget] DECIMAL(10, 2) NOT NULL,
    [Status] NVARCHAR(30) NOT NULL,
    [UserId] INT NOT NULL,
    CONSTRAINT [PK_Projects] PRIMARY KEY CLUSTERED ([ProjectId] ASC)
)
```

### AFTER
```sql
CREATE TABLE [dbo].[Projects] (
    [ProjectId] INT IDENTITY(1,1) NOT NULL,
    [ProjectName] NVARCHAR(30) NOT NULL,
    [Description] NVARCHAR(30) NULL,
    [StartDate] DATETIME2(7) NULL,
    [EndDate] DATETIME2(7) NULL,
    [Budget] DECIMAL(10, 2) NOT NULL,
    [Status] NVARCHAR(30) NOT NULL,
    [UserId] INT NOT NULL,
    [IsArchived] BIT NOT NULL DEFAULT 0,  ← NEW!
    CONSTRAINT [PK_Projects] PRIMARY KEY CLUSTERED ([ProjectId] ASC)
)
```

---

## NEW: AuditLogs Table

### BEFORE
```
(Did not exist)
```

### AFTER
```sql
CREATE TABLE [dbo].[AuditLogs] (
    [AuditLogId] INT IDENTITY(1,1) NOT NULL,
    [Action] NVARCHAR(100) NOT NULL,           -- What happened
    [EntityType] NVARCHAR(100) NOT NULL,       -- What was affected
    [EntityId] INT NULL,                       -- Which record
    [EntityName] NVARCHAR(255) NULL,           -- Name of record
    [OldValues] NVARCHAR(MAX) NULL,            -- Before changes
    [NewValues] NVARCHAR(MAX) NULL,            -- After changes
    [UserId] INT NOT NULL,                     -- Who did it
    [Timestamp] DATETIME2(7) NOT NULL DEFAULT GETDATE(),  -- When
    [IpAddress] NVARCHAR(50) NULL,             -- From where
    CONSTRAINT [PK_AuditLogs] PRIMARY KEY CLUSTERED ([AuditLogId] ASC)
)

-- Indexes for fast queries
CREATE INDEX [IX_AuditLogs_UserId] ON [dbo].[AuditLogs]([UserId] ASC)
CREATE INDEX [IX_AuditLogs_EntityType] ON [dbo].[AuditLogs]([EntityType] ASC)
CREATE INDEX [IX_AuditLogs_Timestamp] ON [dbo].[AuditLogs]([Timestamp] DESC)

-- Foreign key to Users
ALTER TABLE [dbo].[AuditLogs]
ADD CONSTRAINT [FK_AuditLogs_Users_UserId] 
FOREIGN KEY([UserId]) REFERENCES [dbo].[Users]([UserId])
```

---

## ApplicationDbContext.cs

### BEFORE
```csharp
public DbSet<Role> Roles { get; set; }
public DbSet<User> Users { get; set; }
public DbSet<Project> Projects { get; set; }
public DbSet<Models.Task> Tasks { get; set; }
public DbSet<Resource> Resources { get; set; }
public DbSet<ProjectResource> ProjectResources { get; set; }
public DbSet<TimeLog> TimeLogs { get; set; }
public DbSet<Budget> Budgets { get; set; }
public DbSet<Expense> Expenses { get; set; }
public DbSet<Report> Reports { get; set; }
```

### AFTER
```csharp
public DbSet<Role> Roles { get; set; }
public DbSet<User> Users { get; set; }
public DbSet<Project> Projects { get; set; }
public DbSet<Models.Task> Tasks { get; set; }
public DbSet<Resource> Resources { get; set; }
public DbSet<ProjectResource> ProjectResources { get; set; }
public DbSet<TimeLog> TimeLogs { get; set; }
public DbSet<Budget> Budgets { get; set; }
public DbSet<Expense> Expenses { get; set; }
public DbSet<Report> Reports { get; set; }
public DbSet<AuditLog> AuditLogs { get; set; }  ← NEW!
```

### NEW: AuditLog Relationship Configuration
```csharp
modelBuilder.Entity<AuditLog>()
    .HasOne(al => al.User)
    .WithMany()
    .HasForeignKey(al => al.UserId)
    .OnDelete(DeleteBehavior.Restrict);
```

---

## Delete Behavior

### BEFORE (Hard Delete)
```csharp
// ProjectsController.cs - Delete method
[HttpPost]
public IActionResult Delete(int id)
{
    var project = _db.Projects.Find(id);
    if (project == null) return NotFound();
    
    _db.Projects.Remove(project);  // Permanently deletes!
    _db.SaveChanges();
    
    TempData["success"] = "Project deleted successfully";
    return RedirectToAction("Index");
}
```

### AFTER (Soft Delete - Archive)
```csharp
// ProjectsController.cs - Delete method
[HttpPost]
public IActionResult Delete(int id)
{
    var project = _db.Projects.Find(id);
    if (project == null) return NotFound();
    
    project.IsArchived = true;  // Soft delete!
    _db.SaveChanges();
    
    TempData["success"] = "Project archived successfully";
    return RedirectToAction("Index");
}
```

---

## Index Query

### BEFORE (Shows All Records)
```csharp
// ProjectsController.cs - Index method
public IActionResult Index()
{
    var projects = _db.Projects
        .Include(p => p.ProjectManager)
        .ToList();
    
    return View(projects);
}
```

### AFTER (Hides Archived Records)
```csharp
// ProjectsController.cs - Index method
public IActionResult Index()
{
    var projects = _db.Projects
        .Where(p => !p.IsArchived)  // Filter out archived!
        .Include(p => p.ProjectManager)
        .ToList();
    
    return View(projects);
}
```

---

## Verification Message

### BEFORE
```
Database IT15_FINALPROJ created successfully!
Total Tables: 10
Total Roles: 7
Default Admin User: admin / Admin@123

Tables Created:
  1. Roles
  2. Users
  3. Projects
  4. Tasks
  5. Resources
  6. Budgets
  7. Expenses
  8. Reports
  9. ProjectResources
 10. TimeLogs
```

### AFTER
```
Database IT15_FINALPROJ created successfully!
Total Tables: 11
Total Roles: 7
Default Admin User: admin / Admin@123

Tables Created:
  1. Roles
  2. Users (with IsArchived)
  3. Projects (with IsArchived)
  4. Tasks (with IsArchived)
  5. Resources (with IsArchived)
  6. Budgets
  7. Expenses
  8. Reports
  9. ProjectResources
 10. TimeLogs
 11. AuditLogs

Archive System: ENABLED
Audit Logging: ENABLED
```

---

## Summary of Changes

| Aspect | Before | After | Impact |
|--------|--------|-------|--------|
| **Total Tables** | 10 | 11 | +1 table (AuditLogs) |
| **Users Table** | 9 columns | 10 columns | +IsArchived |
| **Projects Table** | 8 columns | 9 columns | +IsArchived |
| **Tasks Table** | 9 columns | 10 columns | +IsArchived |
| **Resources Table** | 5 columns | 6 columns | +IsArchived |
| **Delete Behavior** | Hard delete | Soft delete | Data preserved |
| **Index Queries** | Show all | Filter archived | Cleaner UI |
| **Audit Trail** | None | Full tracking | Compliance ready |
| **DbSets** | 10 | 11 | +AuditLog |
| **Indexes** | 13 | 16 | +3 for AuditLogs |
| **Foreign Keys** | 12 | 13 | +1 for AuditLogs |

---

## Key Benefits

### 1. Data Safety
- **Before:** Deleted records are gone forever
- **After:** Deleted records are archived and can be restored

### 2. Compliance
- **Before:** No audit trail of who did what
- **After:** Complete audit trail ready for implementation

### 3. User Experience
- **Before:** "Delete" is scary and permanent
- **After:** "Archive" is safe and reversible

### 4. Database Integrity
- **Before:** Deleting records can break relationships
- **After:** Archived records maintain relationships

### 5. Reporting
- **Before:** Can't report on deleted items
- **After:** Can analyze archived items and restoration patterns

---

**Last Updated:** May 1, 2026  
**Changes:** Database schema, ApplicationDbContext, Delete behavior  
**Status:** Ready for deployment
