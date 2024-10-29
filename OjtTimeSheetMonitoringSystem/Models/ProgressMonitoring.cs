using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace OjtTimeSheetMonitoringSystem.Models
{
    public class ProgressMonitoring
    {
        [Key]
        public int ProgressMonitoringId { get; set; }

        [Required]
        [Display(Name = " Task Name")]
        public int? TaskId { get; set; }

        [ForeignKey(nameof(TaskId))]
        public Tasks? Tasks { get; set; }

        public string? Comments { get; set; }

        [DataType(DataType.Date)]
        public DateTime? CreatedDate { get; set; }
    }
}
