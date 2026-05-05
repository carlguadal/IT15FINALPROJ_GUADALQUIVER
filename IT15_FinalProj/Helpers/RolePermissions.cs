namespace IT15_FinalProj.Helpers
{
    public static class RolePermissions
    {
        // Role IDs
        public const int SuperAdmin = 1;
        public const int SystemAdmin = 2;
        public const int ProjectManager = 3;
        public const int FinanceOfficer = 4;
        public const int ResourceManager = 5;
        public const int TeamLead = 6;
        public const int Developer = 7;

        // Check if user can access Projects module
        public static bool CanAccessProjects(int roleId)
        {
            return true; // All roles can access projects
        }

        // Check if user can access Tasks module
        public static bool CanAccessTasks(int roleId)
        {
            return true; // All roles can access tasks
        }

        // Check if user can access Resources module
        public static bool CanAccessResources(int roleId)
        {
            return true; // All roles can access resources
        }

        // Check if user can access Time Logs module
        public static bool CanAccessTimeLogs(int roleId)
        {
            return true; // All roles can access time logs
        }

        // Check if user can access Budgets module
        public static bool CanAccessBudgets(int roleId)
        {
            return roleId != Developer; // All except developers
        }

        // Check if user can access Reports module
        public static bool CanAccessReports(int roleId)
        {
            return roleId != Developer; // All except developers
        }

        // Check if user can access User Management
        public static bool CanAccessUserManagement(int roleId)
        {
            return roleId == SuperAdmin || roleId == SystemAdmin;
        }

        // Check if user can access Role Management
        public static bool CanAccessRoleManagement(int roleId)
        {
            return roleId == SuperAdmin;
        }

        // Check if user can access User Management
        public static bool CanManageUsers(int roleId)
        {
            return roleId == SuperAdmin || roleId == SystemAdmin;
        }

        // Check if user can access Role Management
        public static bool CanManageRoles(int roleId)
        {
            return roleId == SuperAdmin;
        }

        // Check if user can create/edit/delete projects
        public static bool CanManageProjects(int roleId)
        {
            return roleId == SuperAdmin || roleId == SystemAdmin || roleId == ProjectManager;
        }

        // Check if user can view projects
        public static bool CanViewProjects(int roleId)
        {
            return true; // All roles can view projects
        }

        // Check if user can manage tasks
        public static bool CanManageTasks(int roleId)
        {
            return roleId == SuperAdmin || roleId == SystemAdmin || 
                   roleId == ProjectManager || roleId == TeamLead;
        }

        // Check if user can view tasks
        public static bool CanViewTasks(int roleId)
        {
            return true; // All roles can view tasks
        }

        // Check if user can manage resources
        public static bool CanManageResources(int roleId)
        {
            return roleId == SuperAdmin || roleId == SystemAdmin || roleId == ResourceManager;
        }

        // Check if user can manage budgets
        public static bool CanManageBudgets(int roleId)
        {
            return roleId == SuperAdmin || roleId == SystemAdmin || 
                   roleId == ProjectManager || roleId == FinanceOfficer;
        }

        // Check if user can view budgets
        public static bool CanViewBudgets(int roleId)
        {
            return roleId != Developer; // All except developers
        }

        // Check if user can manage time logs
        public static bool CanManageTimeLogs(int roleId)
        {
            return true; // All roles can log time
        }

        // Check if user can generate reports
        public static bool CanGenerateReports(int roleId)
        {
            return roleId == SuperAdmin || roleId == SystemAdmin || 
                   roleId == ProjectManager || roleId == FinanceOfficer;
        }

        // Check if user can view reports
        public static bool CanViewReports(int roleId)
        {
            return roleId != Developer; // All except developers
        }

        // Get dashboard type based on role
        public static string GetDashboardType(int roleId)
        {
            return roleId switch
            {
                SuperAdmin => "SuperAdmin",
                SystemAdmin => "SystemAdmin",
                ProjectManager => "ProjectManager",
                FinanceOfficer => "FinanceOfficer",
                ResourceManager => "ResourceManager",
                TeamLead => "TeamLead",
                Developer => "Developer",
                _ => "Default"
            };
        }
    }
}
