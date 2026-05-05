using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IT15_FinalProj.Models
{
    public class Resource
    {
        [Key]
        public int ResourceId { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }

        [MaxLength(25)]
        [Display(Name = "Skill Set")]
        public string? SkillSet { get; set; }

        [MaxLength(25)]
        [Display(Name = "Availability")]
        public string AvailabilityStatus { get; set; } = "Available"; // Available / Busy

        [Display(Name = "Workload %")]
        public int Workload { get; set; } = 0;

        public bool IsArchived { get; set; } = false;

        // Navigation
        public User? User { get; set; }
        public ICollection<ProjectResource> ProjectResources { get; set; } = new List<ProjectResource>();
    }
}
