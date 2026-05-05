using System.ComponentModel.DataAnnotations;

namespace IT15_FinalProj.Models
{
    public class Role
    {
        [Key]
        public int RoleId { get; set; }

        [Required, MaxLength(30)]
        [Display(Name = "Role Name")]
        public string RoleName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Description { get; set; }

        // Navigation
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
