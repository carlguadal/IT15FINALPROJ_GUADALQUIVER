using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IT15_FinalProj.Models
{
    public class Budget
    {
        [Key]
        public int BudgetId { get; set; }

        [ForeignKey("Project")]
        [Display(Name = "Project")]
        public int ProjectId { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Total Budget")]
        public decimal TotalBudget { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Used Budget")]
        public decimal UsedBudget { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Remaining Budget")]
        public decimal RemainingBudget { get; set; }

        // Navigation
        public Project? Project { get; set; }
    }
}
