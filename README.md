# 🚀 SYNCHRONO - Project & Resource Management System (PRMS)

![Status](https://img.shields.io/badge/Status-Complete-success)
![.NET](https://img.shields.io/badge/.NET-8.0-blue)
![SQL Server](https://img.shields.io/badge/Database-SQL%20Server-red)
![License](https://img.shields.io/badge/License-Educational-yellow)

## 📖 Overview

**SYNCHRONO PRMS** is a comprehensive Enterprise Resource Planning (ERP) system designed for efficient project and resource management. Built with modern web technologies and featuring a professional dark-themed UI.

### 🎯 Key Features

- ✅ **7 Complete Modules** - All ERP modules fully implemented
- ✅ **Role-Based Access** - 7 user roles with different permissions
- ✅ **Modern UI/UX** - Professional dark theme with smooth animations
- ✅ **Real-time Analytics** - Dashboard with live statistics and charts
- ✅ **Responsive Design** - Works on desktop, tablet, and mobile
- ✅ **Complete CRUD** - All create, read, update, delete operations
- ✅ **Security** - Password hashing, CSRF protection, session management

---

## 📦 System Modules

| Module | Description | Status |
|--------|-------------|--------|
| 🗂️ **Project Planning** | Create and manage projects with timelines and budgets | ✅ Complete |
| ✅ **Task & Progress Tracking** | Assign tasks, track progress, monitor deadlines | ✅ Complete |
| 👥 **Resource Management** | Manage team resources, skills, and availability | ✅ Complete |
| ⏱️ **Time Tracking** | Log work hours, track productivity | ✅ Complete |
| 💰 **Budget Monitoring** | Track budgets, expenses, and utilization | ✅ Complete |
| 📊 **Reports & Analytics** | Generate reports and view analytics | ✅ Complete |
| 🔐 **User & Role Management** | Manage users, roles, and permissions | ✅ Complete |

---

## 🚀 Quick Start

### Prerequisites
- .NET 8.0 SDK
- SQL Server (any edition)
- Visual Studio 2022 or VS Code

### Installation

1. **Clone or open the project**
   ```bash
   cd IT15_FinalProj
   ```

2. **Update connection string** in `appsettings.json`
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Data Source=YOUR_SERVER;Initial Catalog=IT15_FINALPROJ;Integrated Security=True;Trust Server Certificate=True"
   }
   ```

3. **Run the setup script** (Windows)
   ```bash
   # Option 1: Batch file
   SETUP_DATABASE.bat
   
   # Option 2: PowerShell
   .\SETUP_DATABASE.ps1
   
   # Option 3: Manual
   cd IT15_FinalProj
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

4. **Run the application**
   ```bash
   dotnet run
   ```

5. **Access the system**
   - Open browser: `https://localhost:5001`
   - Login with: `admin` / `Admin@123`

---

## 👥 User Roles

| Role | Description | Key Permissions |
|------|-------------|-----------------|
| 🔴 **Super Admin** | Full system access | All operations, user management |
| 🟠 **System Admin** | Database management | Technical operations, backups |
| 🔵 **Project Manager** | Project oversight | Create projects, assign tasks, reports |
| 🟡 **Finance Officer** | Budget tracking | Manage budgets, track expenses |
| 🟢 **Resource Manager** | Team management | Assign resources, track availability |
| 🟣 **Team Lead** | Team supervision | Assign tasks, monitor progress |
| 🔵 **Developer** | Task execution | Log time, update task status |

---

## 🎨 UI Screenshots

### Login Page
- Modern authentication with gradient background
- Clean form design with icon inputs
- Default credentials displayed

### Dashboard
- Real-time statistics cards
- Task overview with progress bars
- Recent projects and tasks tables
- Budget utilization tracking
- Quick action buttons

### Module Pages
- Consistent design across all modules
- Data tables with search and filters
- Create/Edit forms with validation
- Delete confirmations with warnings
- Detail pages with comprehensive information

---

## 🗄️ Database Schema

### Tables (10)
1. **Roles** - System roles and permissions
2. **Users** - User accounts and authentication
3. **Projects** - Project information
4. **Tasks** - Task assignments and tracking
5. **Resources** - Resource profiles and skills
6. **ProjectResources** - Resource-project assignments
7. **TimeLogs** - Time tracking records
8. **Budgets** - Project budget information
9. **Expenses** - Expense tracking
10. **Reports** - Generated reports

### Relationships
- One-to-Many: User → Projects, User → Tasks, Project → Tasks
- One-to-One: User → Resource, Project → Budget
- Many-to-Many: Projects ↔ Resources (via ProjectResources)

---

## 📁 Project Structure

```
IT15_FinalProj/
├── Controllers/          # MVC Controllers (9 files)
├── Models/              # Data Models (11 files)
├── Views/               # Razor Views (50+ files)
│   ├── Auth/           # Login, Register
│   ├── Dashboard/      # Dashboard
│   ├── Projects/       # Project CRUD
│   ├── Tasks/          # Task CRUD
│   ├── Resources/      # Resource CRUD
│   ├── TimeLogs/       # Time Log CRUD
│   ├── Budgets/        # Budget CRUD + Expenses
│   ├── Reports/        # Reports & Analytics
│   ├── Users/          # User Management + Roles
│   └── Shared/         # Layout, Partials
├── Data/                # DbContext
├── wwwroot/             # Static files (CSS, JS, libs)
├── appsettings.json     # Configuration
└── Program.cs           # Application entry point
```

---

## 🔧 Technologies Used

- **Backend:** ASP.NET Core 8.0 MVC
- **Database:** SQL Server with Entity Framework Core 8.0
- **Frontend:** Razor Pages, HTML5, CSS3, JavaScript
- **UI:** Custom CSS with Dark Theme
- **Icons:** Font Awesome 6.5.0
- **Fonts:** Google Fonts (Inter)
- **Validation:** jQuery Validation

---

## 📚 Documentation

| Document | Description |
|----------|-------------|
| 📘 **SYSTEM_DOCUMENTATION.md** | Complete system documentation |
| 🚀 **QUICK_START_GUIDE.md** | Step-by-step setup guide |
| 🔧 **CHANGES_AND_FIXES.md** | List of all changes and fixes |
| 📝 **README.md** | This file |

---

## ✨ Features Highlights

### Dashboard Analytics
- Total projects, tasks, users, resources
- Budget utilization with progress bars
- Task completion statistics
- Recent activities feed
- Quick action buttons

### Project Management
- Complete CRUD operations
- Project timeline tracking
- Budget allocation
- Team assignment
- Status monitoring (Ongoing, Completed, On Hold)

### Task Tracking
- Priority-based management (Low, Medium, High)
- Status workflow (Pending → In Progress → Done)
- Due date tracking
- Assignment to team members
- Time log integration

### Resource Optimization
- Skill-based resource profiles
- Availability tracking (Available, Busy)
- Workload monitoring (percentage)
- Project assignment history

### Financial Tracking
- Budget vs. actual expense tracking
- Expense categorization
- Budget utilization percentage
- Automatic budget updates
- Financial reports

### Reporting
- 5 report types:
  1. Project Summary Report
  2. Task Progress Report
  3. Budget & Expense Report
  4. Time Log Report
  5. Resource Utilization Report
- Real-time analytics dashboard
- Historical data tracking

---

## 🎨 Design Features

### Modern UI/UX
- **Dark Theme** - Professional dark mode interface
- **Gradient Accents** - Modern gradient colors
- **Glassmorphism** - Frosted glass effect on cards
- **Smooth Animations** - Fade-in, slide-in effects
- **Responsive Design** - Mobile-friendly layout
- **Icon Integration** - Font Awesome icons throughout

### Color Palette
```css
Primary:   #6366f1 (Indigo)
Secondary: #0ea5e9 (Sky Blue)
Success:   #10b981 (Emerald)
Warning:   #f59e0b (Amber)
Danger:    #ef4444 (Red)
Dark:      #0f172a (Slate)
```

### Components
- Sidebar navigation with collapse
- Statistics cards with icons
- Data tables with hover effects
- Progress bars with color coding
- Badge indicators for status
- Alert notifications
- Form validation
- Empty state illustrations

---

## 🔒 Security Features

- ✅ **Password Hashing** - SHA256 encryption
- ✅ **Session Management** - Secure session-based auth
- ✅ **Role-Based Access** - Permission control
- ✅ **CSRF Protection** - Anti-forgery tokens
- ✅ **SQL Injection Prevention** - EF Core parameterized queries
- ✅ **Input Validation** - Client and server-side validation

---

## 🧪 Testing

### Test Workflow
1. Login as admin
2. Create a project
3. Create users with different roles
4. Create and assign tasks
5. Add resources
6. Assign resources to projects
7. Log time for tasks
8. Set project budget
9. Add expenses
10. Generate reports

---

## 🐛 Troubleshooting

### Common Issues

**Issue:** Cannot connect to database
- **Solution:** Check SQL Server is running and connection string is correct

**Issue:** Migration errors
- **Solution:** Drop database and recreate migrations
  ```bash
  dotnet ef database drop
  dotnet ef migrations remove
  dotnet ef migrations add InitialCreate
  dotnet ef database update
  ```

**Issue:** Cannot login
- **Solution:** Verify database was seeded with admin user

**Issue:** Port already in use
- **Solution:** Change port in `launchSettings.json` or stop conflicting app

---

## 📈 System Statistics

- **Total Files:** 80+ files
- **Lines of Code:** ~8,000+ lines
- **Views:** 50+ Razor views
- **Controllers:** 9 controllers
- **Models:** 11 models
- **Modules:** 7 complete modules
- **User Roles:** 7 roles
- **Database Tables:** 10 tables

---

## 🎯 System Completeness

### ✅ 100% Complete

- [x] All 7 modules implemented
- [x] All CRUD operations functional
- [x] Complete UI for all pages
- [x] Database schema with relationships
- [x] Seed data for roles and admin
- [x] Session-based authentication
- [x] Role management system
- [x] Responsive design
- [x] Form validation
- [x] Error handling
- [x] Documentation

---

## 🚀 Future Enhancements

- [ ] Export reports to PDF/Excel
- [ ] Email notifications
- [ ] File upload for documents
- [ ] Gantt chart for timelines
- [ ] Calendar view for tasks
- [ ] Real-time notifications
- [ ] Advanced search filters
- [ ] Audit trail logging
- [ ] Two-factor authentication
- [ ] REST API for mobile app

---

## 📞 Support

For issues or questions:
1. Check the documentation files
2. Review code comments
3. Test with default admin account
4. Verify database connection
5. Check browser console for errors

---

## 📝 License

This project is developed for educational purposes as part of IT15 Final Project.

---

## 👨‍💻 Development Info

- **Framework:** ASP.NET Core 8.0
- **Pattern:** MVC (Model-View-Controller)
- **ORM:** Entity Framework Core 8.0
- **Database:** SQL Server
- **UI:** Razor Pages + Custom CSS
- **Status:** ✅ Production Ready

---

## 🎉 Acknowledgments

Built with modern web technologies and best practices for enterprise resource planning systems.

---

**System Status:** ✅ **COMPLETE & READY FOR DEPLOYMENT**

**Last Updated:** April 27, 2026

---

## 📖 Quick Links

- [System Documentation](SYSTEM_DOCUMENTATION.md)
- [Quick Start Guide](QUICK_START_GUIDE.md)
- [Changes & Fixes](CHANGES_AND_FIXES.md)

---

**Made with ❤️ for IT15 Final Project**
