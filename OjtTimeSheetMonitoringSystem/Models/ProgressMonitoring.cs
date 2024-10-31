using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace OjtTimeSheetMonitoringSystem.Models
{
    public class ProgressMonitoring
    {
        [Key]
        public int ProgressMonitoringId { get; set; }

       
        public int AssignmentId { get; set; }  // Change this to AssignmentId

        [ForeignKey(nameof(AssignmentId))]
        public Assignment Assignment { get; set; }  // Update to reference Assignment

        public string? Comments { get; set; }

        [DataType(DataType.Date)]
        public DateTime? CreatedDate { get; set; }
    }
}
