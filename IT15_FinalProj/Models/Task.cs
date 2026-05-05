using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IT15_FinalProj.Models
{
    public class Task
    {
        [Key]
        public int TaskId { get; set; }

        [ForeignKey("AssignedUser")]
        [Display(Name = "Assigned To")]
        public int UserId { get; set; }

        [ForeignKey("Project")]
        [Display(Name = "Project")]
        public int ProjectId { get; set; }

        [Required, MaxLength(30)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Description { get; set; }

        [MaxLength(30)]
        public string Priority { get; set; } = "Medium"; // Low / Medium / High

        [MaxLength(30)]
        public string Status { get; set; } = "Pending"; // Pending / In Progress / Done

        [Display(Name = "Start Date")]
        public DateTime? StartDate { get; set; }

        [Display(Name = "Due Date")]
        public DateTime? DueDate { get; set; }

        public bool IsArchived { get; set; } = false;

        // Navigation
        public User? AssignedUser { get; set; }
        public Project? Project { get; set; }
        public ICollection<TimeLog> TimeLogs { get; set; } = new List<TimeLog>();
    }
}
