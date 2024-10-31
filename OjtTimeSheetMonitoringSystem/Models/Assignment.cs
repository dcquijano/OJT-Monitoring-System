using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OjtTimeSheetMonitoringSystem.Models
{
    public class Assignment
    {
        [Key]
        public int AssignmentId { get; set; }

        [Required]
        [Display(Name = " Task Name")]
        public int? TaskId { get; set; }

        [ForeignKey(nameof(TaskId))]
        public Tasks? Tasks { get; set; }

        public string? Description { get; set; }

        public int Status { get; set; }

        public string? ImagePath { get; set; }
        // New Navigation Property for ProgressMonitorings
        public ICollection<ProgressMonitoring> ProgressMonitorings { get; set; } = new List<ProgressMonitoring>();
    }
}
