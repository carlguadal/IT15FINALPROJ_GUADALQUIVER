# 🚀 SYNCHRONO PRMS - Quick Start Guide

## Step-by-Step Setup

### 1️⃣ Verify Prerequisites
Make sure you have installed:
- ✅ .NET 8.0 SDK
- ✅ SQL Server (any edition)
- ✅ Visual Studio 2022 or VS Code

### 2️⃣ Configure Database Connection

Open `IT15_FinalProj/appsettings.json` and update the connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=YOUR_SERVER_NAME;Initial Catalog=IT15_FINALPROJ;Integrated Security=True;Trust Server Certificate=True"
  }
}
```

**Replace `YOUR_SERVER_NAME` with your SQL Server instance name.**

Common examples:
- `localhost` or `.` (local default instance)
- `localhost\\SQLEXPRESS` (SQL Server Express)
- `YOUR_PC_NAME\\SQLEXPRESS`

### 3️⃣ Create Database

Open terminal in the project folder and run:

```bash
# Navigate to project directory
cd IT15_FinalProj

# Create migration
dotnet ef migrations add InitialCreate

# Apply migration to database
dotnet ef database update
```

This will:
- Create the `IT15_FINALPROJ` database
- Create all 10 tables with relationships
- Seed 7 default roles
- Create default admin user

### 4️⃣ Run the Application

```bash
dotnet run
```

Or press **F5** in Visual Studio.

### 5️⃣ Access the System

Open your browser and navigate to:
- **HTTPS:** `https://localhost:5001`
- **HTTP:** `http://localhost:5000`

### 6️⃣ Login

Use the default admin credentials:
- **Username:** `admin`
- **Password:** `Admin@123`

---

## 🎯 What to Do After Login

### First Steps:
1. **Explore the Dashboard** - See system overview and statistics
2. **Create Users** - Go to User Management → Add User
3. **Create Projects** - Go to Projects → Create Project
4. **Assign Tasks** - Go to Tasks → Create Task
5. **Add Resources** - Go to Resources → Create Resource
6. **Set Budgets** - Go to Budget Monitor → Create Budget
7. **Log Time** - Go to Time Tracking → Create Time Log
8. **Generate Reports** - Go to Reports & Analytics → Generate Report

---

## 🔧 Troubleshooting

### Issue: Migration Error
**Solution:** Make sure SQL Server is running and connection string is correct.

```bash
# Check if SQL Server is running
# Open SQL Server Configuration Manager
# Ensure SQL Server service is started
```

### Issue: Database Already Exists
**Solution:** Drop and recreate the database.

```bash
dotnet ef database drop
dotnet ef migrations remove
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### Issue: Port Already in Use
**Solution:** Change the port in `Properties/launchSettings.json` or stop the conflicting application.

### Issue: Cannot Login
**Solution:** Verify the database was seeded correctly. Check the Users table for the admin account.

---

## 📊 System Features Overview

### ✅ Completed Modules (7/7)
1. **Project Planning** - Full CRUD for projects
2. **Task & Progress Tracking** - Task management with status
3. **Resource Management** - Resource profiles and assignments
4. **Time Tracking** - Work hour logging
5. **Budget Monitoring** - Budget and expense tracking
6. **Reports & Analytics** - 5 report types with analytics
7. **User & Role Management** - User accounts and 7 roles

### ✅ All Pages Implemented
- Login & Registration
- Admin Dashboard
- Projects (Index, Create, Edit, Delete, Details)
- Tasks (Index, Create, Edit, Delete, Details)
- Resources (Index, Create, Edit, Delete, Assign)
- Time Logs (Index, Create, Edit, Delete)
- Budgets (Index, Create, Edit, Delete, Add Expense)
- Reports (Index, Generate, Delete)
- Users (Index, Create, Edit, Delete, Details, Roles)

---

## 🎨 UI Features

- **Modern Dark Theme** with gradient accents
- **Responsive Design** - Works on desktop, tablet, mobile
- **Sidebar Navigation** with collapse functionality
- **Statistics Cards** with real-time data
- **Data Tables** with search and filters
- **Progress Bars** for budget and task tracking
- **Status Badges** with color coding
- **Alert Notifications** for success/error messages
- **Form Validation** with error highlighting
- **Empty States** with helpful messages

---

## 👥 Default Roles

After setup, these roles are available:

1. **Super Admin** - Full system access
2. **System Admin** - Database management
3. **Project Manager** - Project oversight
4. **Finance Officer** - Budget tracking
5. **Resource Manager** - Team management
6. **Team Lead** - Task assignment
7. **Developer** - Task execution

---

## 📱 Navigation Guide

### Sidebar Menu Structure:
```
MAIN
├── Dashboard

MODULES
├── Projects
├── Tasks & Progress
├── Resources
├── Time Tracking
├── Budget Monitor
└── Reports & Analytics

ADMIN
├── User Management
└── Role Management
```

---

## 🔐 Security Notes

- Passwords are hashed using SHA256
- Session-based authentication
- CSRF protection on all forms
- Role-based access control
- SQL injection prevention via EF Core

---

## 📈 Testing the System

### Test Workflow:
1. **Login** as admin
2. **Create a Project** (e.g., "Website Redesign")
3. **Create Users** with different roles
4. **Create Tasks** and assign to users
5. **Add Resources** (team members)
6. **Assign Resources** to the project
7. **Log Time** for tasks
8. **Set Budget** for the project
9. **Add Expenses** to track spending
10. **Generate Reports** to view analytics

---

## 💡 Tips

- Use the **search functionality** in tables to find records quickly
- Check the **Dashboard** for system overview
- **Status badges** use color coding (Green=Success, Yellow=Warning, Red=Danger)
- **Progress bars** show budget utilization and task completion
- **Quick Actions** panel on dashboard for common tasks
- **Sidebar can collapse** for more screen space

---

## 🆘 Need Help?

1. Check `SYSTEM_DOCUMENTATION.md` for detailed information
2. Review the code comments in controllers and models
3. Verify database connection in `appsettings.json`
4. Ensure all migrations are applied
5. Check browser console for JavaScript errors

---

## ✅ System Checklist

Before considering the system complete, verify:

- [ ] Database created successfully
- [ ] All 10 tables exist with data
- [ ] Can login with admin account
- [ ] Dashboard displays statistics
- [ ] Can create projects
- [ ] Can create and assign tasks
- [ ] Can manage users and roles
- [ ] Can track time logs
- [ ] Can monitor budgets
- [ ] Can generate reports
- [ ] All navigation links work
- [ ] Forms validate correctly
- [ ] Alerts show on success/error
- [ ] UI is responsive

---

**🎉 You're all set! Enjoy using SYNCHRONO PRMS!**

For detailed documentation, see `SYSTEM_DOCUMENTATION.md`
