using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IT15_FinalProj.Models
{
    public class AuditLog
    {
        [Key]
        public int AuditLogId { get; set; }

        [Required, MaxLength(100)]
        public string Action { get; set; } = string.Empty; // Create, Update, Delete, Archive, Restore, Login, Logout

        [Required, MaxLength(100)]
        public string EntityType { get; set; } = string.Empty; // Project, Task, User, etc.

        public int? EntityId { get; set; }

        [MaxLength(255)]
        public string EntityName { get; set; } = string.Empty;

        public string? OldValues { get; set; } // JSON string of old values

        public string? NewValues { get; set; } // JSON string of new values

        [ForeignKey("User")]
        public int UserId { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.Now;

        [MaxLength(50)]
        public string IpAddress { get; set; } = string.Empty;

        // Navigation
        public User? User { get; set; }
    }
}
