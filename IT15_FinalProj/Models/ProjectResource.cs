using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IT15_FinalProj.Models
{
    public class ProjectResource
    {
        [Key]
        public int ProjResId { get; set; }

        [ForeignKey("Project")]
        [Display(Name = "Project")]
        public int ProjectId { get; set; }

        [ForeignKey("Resource")]
        [Display(Name = "Resource")]
        public int ResourceId { get; set; }

        [Display(Name = "Assigned Date")]
        public DateTime AssignedDate { get; set; } = DateTime.Today;

        // Navigation
        public Project? Project { get; set; }
        public Resource? Resource { get; set; }
    }
}
