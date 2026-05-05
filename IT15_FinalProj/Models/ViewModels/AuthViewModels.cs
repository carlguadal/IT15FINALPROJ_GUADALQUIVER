using System.ComponentModel.DataAnnotations;

namespace IT15_FinalProj.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Username is required")]
        [Display(Name = "Username")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }

    public class RegisterViewModel
    {
        [Required, MaxLength(50)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Required, MaxLength(50), EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, MaxLength(25)]
        [Display(Name = "Username")]
        public string UserName { get; set; } = string.Empty;

        [Required, MinLength(6), MaxLength(255)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required, DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Role")]
        public int RoleId { get; set; }
    }

    public class DashboardViewModel
    {
        public int TotalProjects { get; set; }
        public int TotalTasks { get; set; }
        public int TotalUsers { get; set; }
        public int TotalResources { get; set; }
        public decimal TotalBudget { get; set; }
        public decimal TotalUsedBudget { get; set; }
        public decimal TotalExpenses { get; set; }
        public int TasksDone { get; set; }
        public int TasksInProgress { get; set; }
        public int TasksPending { get; set; }
        public int ProjectsOngoing { get; set; }
        public int ProjectsCompleted { get; set; }
        public List<Project> RecentProjects { get; set; } = new();
        public List<Task> RecentTasks { get; set; } = new();
        public List<User> RecentUsers { get; set; } = new();

        // Current logged-in user info
        public User? CurrentUser { get; set; }
    }
}
