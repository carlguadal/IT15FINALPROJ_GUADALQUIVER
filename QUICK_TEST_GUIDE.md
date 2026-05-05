# Quick Test Guide - Archive & Restore

## 🚀 Quick Start

1. **Run your application**
2. **Login:** admin / Admin@123
3. **Follow the tests below**

---

## ✅ Test 1: Archive a Project (2 minutes)

1. Go to **Projects**
2. Click **"New Project"**
3. Fill in:
   - Project Name: "Test Archive Project"
   - Description: "Testing archive feature"
   - Manager: Select any
   - Budget: 10000
   - Status: Planning
4. Click **Save**
5. Find your project in the list
6. Click **"Delete"** (trash icon)
7. Click **"Delete"** to confirm
8. ✅ **Expected:** "Project archived successfully!" message
9. ✅ **Expected:** Project disappears from list

---

## ✅ Test 2: View Archives (1 minute)

1. On Projects page, click **"View Archives"** button
2. ✅ **Expected:** See "Archived Projects" page
3. ✅ **Expected:** See your "Test Archive Project" (slightly faded)
4. ✅ **Expected:** Shows "1 archived record(s)"

---

## ✅ Test 3: Restore a Project (1 minute)

1. On Archives page, find your project
2. Click **"Restore"** button
3. Click **OK** to confirm
4. ✅ **Expected:** "Project restored successfully!" message
5. Click **"Back to Projects"**
6. ✅ **Expected:** Your project is back in the list!

---

## ✅ Test 4: Archive a Task (2 minutes)

1. Go to **Tasks**
2. Click **"New Task"**
3. Fill in:
   - Title: "Test Archive Task"
   - Description: "Testing"
   - Project: Select any
   - Assigned To: Select any
   - Priority: Medium
   - Status: Pending
4. Click **Save**
5. Click **"Delete"** on your task
6. Confirm deletion
7. ✅ **Expected:** "Task archived successfully!"
8. Click **"View Archives"**
9. ✅ **Expected:** See your archived task
10. Click **"Restore"** and confirm
11. ✅ **Expected:** Task restored!

---

## ✅ Test 5: Archive a User (2 minutes)

1. Go to **Users**
2. Click **"Add User"**
3. Fill in:
   - First Name: "Test"
   - Last Name: "User"
   - Email: "test@test.com"
   - Username: "testuser"
   - Password: "Test@123"
   - Role: Developer
4. Click **Save**
5. Click **"Delete"** on test user
6. Confirm deletion
7. ✅ **Expected:** "User archived successfully!"
8. Click **"View Archives"**
9. ✅ **Expected:** See archived user
10. Click **"Restore"** and confirm
11. ✅ **Expected:** User restored!

---

## ✅ Test 6: Archive a Resource (2 minutes)

1. Go to **Resources**
2. Click **"Add Resource"**
3. Fill in:
   - User: Select any
   - Skill Set: "Testing"
   - Availability: Available
   - Workload: 50
4. Click **Save**
5. Click **"Delete"** on resource
6. Confirm deletion
7. ✅ **Expected:** "Resource archived successfully!"
8. Click **"View Archives"**
9. ✅ **Expected:** See archived resource
10. Click **"Restore"** and confirm
11. ✅ **Expected:** Resource restored!

---

## 🎯 What to Check

### ✅ Archive Works When:
- Item disappears from Index after delete
- Success message shows "archived successfully"
- Item appears in Archives page
- Archive count is correct

### ✅ Restore Works When:
- Item reappears in Index after restore
- Success message shows "restored successfully"
- Item disappears from Archives page
- Item is fully functional again

### ❌ Report Issues If:
- Item doesn't disappear after archive
- Item doesn't reappear after restore
- Error messages appear
- Archives page doesn't load
- Restore button doesn't work

---

## 🔍 Database Verification (Optional)

If you want to verify in the database:

```sql
USE IT15_FINALPROJ

-- Check archived projects
SELECT ProjectId, ProjectName, IsArchived FROM Projects

-- Check archived tasks
SELECT TaskId, Title, IsArchived FROM Tasks

-- Check archived users
SELECT UserId, FirstName, LastName, IsArchived FROM Users

-- Check archived resources
SELECT ResourceId, UserId, IsArchived FROM Resources
```

**Expected:**
- `IsArchived = 1` for archived items
- `IsArchived = 0` for active items

---

## ⏱️ Total Test Time: ~10 minutes

**All tests passed?** ✅ System is working perfectly!  
**Found issues?** ❌ Let me know and I'll fix them!

---

**Quick Summary:**
- Archive = Soft delete (IsArchived = 1)
- Restore = Unarchive (IsArchived = 0)
- No data is permanently deleted
- All operations are reversible
