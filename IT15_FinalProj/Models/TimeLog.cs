using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IT15_FinalProj.Models
{
    public class TimeLog
    {
        [Key]
        public int TimeLogId { get; set; }

        [ForeignKey("Task")]
        [Display(Name = "Task")]
        public int TaskId { get; set; }

        [ForeignKey("User")]
        [Display(Name = "User")]
        public int UserId { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Hours Worked")]
        public decimal HoursWorked { get; set; }

        [Display(Name = "Log Date")]
        public DateTime LogDate { get; set; } = DateTime.Today;

        // Navigation
        public Task? Task { get; set; }
        public User? User { get; set; }
    }
}
