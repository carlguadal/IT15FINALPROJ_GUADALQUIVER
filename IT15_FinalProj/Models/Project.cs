using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IT15_FinalProj.Models
{
    public class Project
    {
        [Key]
        public int ProjectId { get; set; }

        [Required, MaxLength(30)]
        [Display(Name = "Project Name")]
        public string ProjectName { get; set; } = string.Empty;

        [MaxLength(30)]
        public string? Description { get; set; }

        [Display(Name = "Start Date")]
        public DateTime? StartDate { get; set; }

        [Display(Name = "End Date")]
        public DateTime? EndDate { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Budget { get; set; }

        [MaxLength(30)]
        public string Status { get; set; } = "Ongoing";

        [ForeignKey("ProjectManager")]
        [Display(Name = "Project Manager")]
        public int UserId { get; set; }

        public bool IsArchived { get; set; } = false;

        // Navigation
        public User? ProjectManager { get; set; }
        public ICollection<Task> Tasks { get; set; } = new List<Task>();
        public ICollection<ProjectResource> ProjectResources { get; set; } = new List<ProjectResource>();
        public ICollection<Report> Reports { get; set; } = new List<Report>();
        public Budget? BudgetDetails { get; set; }
        public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
    }
}
