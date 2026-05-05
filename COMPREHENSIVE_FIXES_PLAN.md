# Comprehensive System Fixes - Implementation Plan

## Issues to Fix

### 1. Currency: Change $ to ₱
- ✅ Landing page pricing section
- [ ] All budget displays in views
- [ ] All currency formatting in code

### 2. Fix `.ToString("NO")` Errors
**Problem**: The error shows `₱25000.00.ToString("NO")` which is invalid
**Root Cause**: Incorrect format string - should be `"N0"` not `"NO"`
**Files to Fix**:
- Views/Budgets/Index.cshtml
- Views/Reports/Index.cshtml
- Any other budget/currency displays

### 3. Implement Archive System (Soft Delete)
**Models to Add IsArchived**:
- Project
- Task  
- User
- Resource
- Budget
- Report
- TimeLog

**New Features Needed**:
- Add `IsArchived` boolean field to all models
- Create Archive controller/views for each module
- Modify Delete actions to set IsArchived=true instead of removing
- Filter out archived items from Index views
- Create Archive Index views to show archived items
- Add Restore functionality
- Add permanent Delete in Archive views (admin only)

### 4. Add Audit Logs
**New Model**: AuditLog
- Track all CRUD operations
- Track Login/Logout
- Track Archive/Restore
- Visible only to Super Admin and System Admin

**Implementation**:
- Create AuditLog model ✅
- Add to DbContext
- Create AuditLogController
- Create logging helper service
- Add logging to all controllers
- Create Audit Log views

### 5. Fix Role-Based Access Errors
**Issues**:
- Some roles get errors when clicking sidebar items
- Need to verify permissions for each role
- Add proper error handling

**Roles to Test**:
1. Super Admin - Full access
2. System Admin - All except role management
3. Project Manager - Projects, tasks, reports
4. Finance Officer - Budgets only
5. Resource Manager - Resources only
6. Team Lead - Tasks, time logs
7. Developer - Time logs only

## Implementation Order

### Phase 1: Database Changes
1. Add IsArchived to models
2. Add AuditLog model
3. Create migration
4. Update database

### Phase 2: Fix Existing Errors
1. Fix ToString("NO") → ToString("N0")
2. Fix all currency displays to use ₱

### Phase 3: Archive System
1. Update all Delete methods to Archive
2. Create Archive controllers
3. Create Archive views
4. Add Restore functionality

### Phase 4: Audit Logging
1. Create audit logging service
2. Add logging to all controllers
3. Create audit log views
4. Restrict to admin roles

### Phase 5: Role-Based Access
1. Add permission checks to all controllers
2. Test each role
3. Fix navigation errors
4. Add proper error pages

## Files to Modify

### Models (Add IsArchived):
- Project.cs
- Task.cs
- User.cs
- Resource.cs
- Budget.cs
- Report.cs
- TimeLog.cs
- AuditLog.cs (new)

### Controllers (Add Archive + Audit):
- ProjectsController.cs
- TasksController.cs
- UsersController.cs
- ResourcesController.cs
- BudgetsController.cs
- ReportsController.cs
- TimeLogsController.cs
- AuditLogsController.cs (new)

### Views (Fix errors + Add Archive):
- All Index views (filter archived)
- All Delete views (change to Archive)
- New Archive folder for each module
- New AuditLogs views

### Database:
- ApplicationDbContext.cs
- New migration

## Estimated Changes
- 7 models modified
- 1 new model
- 7 controllers modified  
- 1 new controller
- ~30 views modified
- ~14 new views
- 1 migration
- 1 helper service

This is a large refactoring. I'll proceed step by step.
