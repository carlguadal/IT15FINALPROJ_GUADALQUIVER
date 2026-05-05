# SYNCHRONO - Project & Resource Management System (PRMS)

## 📋 System Overview

**SYNCHRONO PRMS** is a comprehensive Enterprise Resource Planning (ERP) system designed for efficient project and resource management. Built with ASP.NET Core 8.0 MVC and SQL Server.

### Database Information
- **Database Name:** `IT15_FINALPROJ`
- **Server:** SQL Server (EUAN\SQLEXPRESS)
- **Framework:** .NET 8.0
- **Architecture:** MVC Pattern

---

## 🎯 System Objectives

1. Develop a centralized system for managing projects, tasks, and resources efficiently
2. Improve project monitoring through real-time tracking of progress and performance
3. Optimize resource utilization by assigning tasks based on skills and availability
4. Provide accurate reporting and analytics for better decision-making
5. Ensure secure and role-based access to system data and operations

---

## 📦 System Modules

### 1. **Project Planning Module**
- Create and manage projects
- Set project timelines, budgets, and milestones
- Assign project managers
- Track project status (Ongoing, Completed, On Hold)

### 2. **Task & Progress Tracking Module**
- Create and assign tasks to team members
- Set task priorities (Low, Medium, High)
- Track task status (Pending, In Progress, Done)
- Monitor task deadlines and completion rates

### 3. **Resource Management Module**
- Manage team resources and skills
- Track resource availability and workload
- Assign resources to projects
- Monitor resource utilization

### 4. **Time Tracking Module**
- Log work hours per task
- Track time spent by team members
- Generate time reports
- Monitor productivity metrics

### 5. **Budget Monitoring Module**
- Set project budgets
- Track expenses and budget utilization
- Monitor remaining budget
- Generate financial reports

### 6. **Reports & Analytics Module**
- Project summary reports
- Task progress reports
- Budget and expense reports
- Time log reports
- Resource utilization reports

### 7. **User & Role Management**
- Manage system users
- Assign roles and permissions
- Track user activities
- Control access levels

---

## 👥 User Roles

| Role | Description | Permissions |
|------|-------------|-------------|
| **Super Admin** | Full system access | All privileges, user management, system settings |
| **System Admin** | Database & system management | Technical operations, backups, maintenance |
| **Project Manager** | Manages projects | Create projects, assign tasks, generate reports |
| **Finance Officer** | Budget tracking | Manage budgets, track expenses, financial reports |
| **Resource Manager** | Team resource management | Assign resources, track availability |
| **Team Lead** | Team supervision | Assign tasks, monitor team progress |
| **Developer** | Task execution | Log time, update task status, submit outputs |

---

## 🗄️ Database Schema

### Core Tables

1. **Roles** - System roles and permissions
2. **Users** - User accounts and authentication
3. **Projects** - Project information and details
4. **Tasks** - Task assignments and tracking
5. **Resources** - Resource profiles and skills
6. **ProjectResources** - Resource-project assignments
7. **TimeLogs** - Time tracking records
8. **Budgets** - Project budget information
9. **Expenses** - Expense tracking
10. **Reports** - Generated reports

---

## 🎨 UI Pages Implemented

### Authentication Pages
- ✅ **Login Page** - User authentication with username/password
- ✅ **Registration Page** - New user registration with role selection

### Dashboard
- ✅ **Admin Dashboard** - Comprehensive overview with statistics, charts, and recent activities
- ✅ **User Dashboard** - Personalized dashboard based on user role

### Project Management
- ✅ **Projects Index** - List all projects with search and filter
- ✅ **Create Project** - Add new project with details
- ✅ **Edit Project** - Update project information
- ✅ **Delete Project** - Remove project with confirmation
- ✅ **Project Details** - View complete project information

### Task Management
- ✅ **Tasks Index** - List all tasks with status indicators
- ✅ **Create Task** - Add new task with assignment
- ✅ **Edit Task** - Update task details
- ✅ **Delete Task** - Remove task with confirmation
- ✅ **Task Details** - View task information

### Resource Management
- ✅ **Resources Index** - List all resources
- ✅ **Create Resource** - Add new resource profile
- ✅ **Edit Resource** - Update resource information
- ✅ **Delete Resource** - Remove resource
- ✅ **Assign Resource** - Assign resources to projects

### Time Tracking
- ✅ **Time Logs Index** - View all time logs
- ✅ **Create Time Log** - Log work hours
- ✅ **Edit Time Log** - Update time entries
- ✅ **Delete Time Log** - Remove time entries

### Budget Monitoring
- ✅ **Budgets Index** - View all project budgets with utilization
- ✅ **Create Budget** - Set project budget
- ✅ **Edit Budget** - Update budget information
- ✅ **Delete Budget** - Remove budget record
- ✅ **Add Expense** - Log project expenses

### Reports & Analytics
- ✅ **Reports Index** - View analytics dashboard and generated reports
- ✅ **Generate Report** - Create new reports (5 types)
- ✅ **Delete Report** - Remove report records

### User Management
- ✅ **Users Index** - List all users with search
- ✅ **Create User** - Add new user account
- ✅ **Edit User** - Update user information
- ✅ **Delete User** - Remove user account
- ✅ **User Details** - View user profile and activities
- ✅ **Roles Management** - View and manage system roles
- ✅ **Create Role** - Add new role

---

## 🎨 Design Features

### Modern UI/UX
- **Dark Theme** - Professional dark mode interface
- **Gradient Accents** - Modern gradient colors for visual appeal
- **Glassmorphism** - Frosted glass effect on cards
- **Smooth Animations** - Fade-in, slide-in, and hover effects
- **Responsive Design** - Mobile-friendly layout
- **Icon Integration** - Font Awesome 6.5.0 icons throughout

### Color Scheme
- **Primary:** Indigo (#6366f1)
- **Secondary:** Sky Blue (#0ea5e9)
- **Success:** Emerald (#10b981)
- **Warning:** Amber (#f59e0b)
- **Danger:** Red (#ef4444)
- **Dark:** Slate (#0f172a)

### Components
- Sidebar navigation with collapse functionality
- Top bar with date display
- Statistics cards with icons
- Data tables with hover effects
- Progress bars with color coding
- Badge indicators for status
- Alert notifications (success/error)
- Form validation with error messages
- Empty state illustrations

---

## 🚀 Setup Instructions

### Prerequisites
- .NET 8.0 SDK
- SQL Server (Express or higher)
- Visual Studio 2022 or VS Code

### Installation Steps

1. **Clone/Open the Project**
   ```bash
   cd IT15_FinalProj
   ```

2. **Update Connection String**
   - Open `appsettings.json`
   - Update the connection string with your SQL Server instance:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Data Source=YOUR_SERVER;Initial Catalog=IT15_FINALPROJ;Integrated Security=True;Trust Server Certificate=True"
   }
   ```

3. **Create Database Migration**
   ```bash
   dotnet ef migrations add InitialCreate
   ```

4. **Update Database**
   ```bash
   dotnet ef database update
   ```

5. **Run the Application**
   ```bash
   dotnet run
   ```

6. **Access the System**
   - Open browser: `https://localhost:5001` or `http://localhost:5000`
   - Default login credentials:
     - **Username:** admin
     - **Password:** Admin@123

---

## 📊 Default Data (Seeded)

### Roles
1. Super Admin
2. System Admin
3. Project Manager
4. Finance Officer
5. Resource Manager
6. Team Lead
7. Developer

### Default User
- **Name:** Super Admin
- **Username:** admin
- **Password:** Admin@123
- **Email:** admin@synchrono.com
- **Role:** Super Admin

---

## 🔒 Security Features

- **Password Hashing** - SHA256 encryption for passwords
- **Session Management** - Secure session-based authentication
- **Role-Based Access** - Permission control by user role
- **CSRF Protection** - Anti-forgery tokens on forms
- **SQL Injection Prevention** - Entity Framework parameterized queries

---

## 📁 Project Structure

```
IT15_FinalProj/
├── Controllers/          # MVC Controllers
│   ├── AuthController.cs
│   ├── DashboardController.cs
│   ├── ProjectsController.cs
│   ├── TasksController.cs
│   ├── ResourcesController.cs
│   ├── TimeLogsController.cs
│   ├── BudgetsController.cs
│   ├── ReportsController.cs
│   └── UsersController.cs
├── Models/              # Data Models
│   ├── User.cs
│   ├── Role.cs
│   ├── Project.cs
│   ├── Task.cs
│   ├── Resource.cs
│   ├── TimeLog.cs
│   ├── Budget.cs
│   ├── Expense.cs
│   ├── Report.cs
│   ├── ProjectResource.cs
│   └── ViewModels/
│       └── AuthViewModels.cs
├── Views/               # Razor Views
│   ├── Auth/
│   ├── Dashboard/
│   ├── Projects/
│   ├── Tasks/
│   ├── Resources/
│   ├── TimeLogs/
│   ├── Budgets/
│   ├── Reports/
│   ├── Users/
│   └── Shared/
├── Data/                # Database Context
│   └── ApplicationDbContext.cs
├── wwwroot/             # Static Files
│   ├── css/
│   │   └── prms.css
│   ├── js/
│   └── lib/
├── appsettings.json     # Configuration
└── Program.cs           # Application Entry Point
```

---

## 🔧 Technologies Used

- **Backend:** ASP.NET Core 8.0 MVC
- **Database:** SQL Server with Entity Framework Core
- **Frontend:** Razor Pages, HTML5, CSS3, JavaScript
- **UI Framework:** Custom CSS (Dark Theme)
- **Icons:** Font Awesome 6.5.0
- **Fonts:** Google Fonts (Inter)
- **Validation:** jQuery Validation

---

## 📈 Key Features

### Dashboard Analytics
- Total projects, tasks, users, resources
- Budget utilization tracking
- Task completion statistics
- Recent activities feed
- Quick action buttons

### Project Management
- Complete CRUD operations
- Project timeline tracking
- Budget allocation
- Team assignment
- Status monitoring

### Task Tracking
- Priority-based task management
- Status workflow (Pending → In Progress → Done)
- Due date tracking
- Assignment to team members

### Resource Optimization
- Skill-based resource profiles
- Availability tracking
- Workload monitoring
- Project assignment history

### Financial Tracking
- Budget vs. actual expense tracking
- Expense categorization
- Budget utilization percentage
- Financial reports

### Reporting
- 5 report types available
- Real-time analytics
- Export capabilities
- Historical data tracking

---

## 🐛 Known Issues & Future Enhancements

### Completed ✅
- All 7 modules fully implemented
- Complete UI for all pages
- Database schema with relationships
- Seed data for roles and admin user
- Session-based authentication
- Role management system

### Future Enhancements 🚀
- Export reports to PDF/Excel
- Email notifications
- File upload for project documents
- Gantt chart for project timeline
- Calendar view for tasks
- Real-time notifications
- Advanced search and filters
- Audit trail logging
- Two-factor authentication
- API endpoints for mobile app

---

## 📞 Support

For issues or questions about the system:
- Check the documentation
- Review the code comments
- Test with default admin account
- Verify database connection

---

## 📝 License

This project is developed for educational purposes as part of IT15 Final Project.

---

## 👨‍💻 Development Notes

### Database Migrations
If you need to reset the database:
```bash
dotnet ef database drop
dotnet ef migrations remove
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### Adding New Features
1. Create model in `Models/`
2. Add DbSet in `ApplicationDbContext.cs`
3. Create migration
4. Create controller
5. Create views
6. Update navigation in `_Layout.cshtml`

---

**System Status:** ✅ COMPLETE & READY FOR DEPLOYMENT

**Last Updated:** April 27, 2026
