using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OjtTimeSheetMonitoringSystem.Models
{
    public class EvaluationCriteria
    {
        [Key]
        
        public int EvaluationCriteriaId { get; set; }

        [DataType(DataType.Date)]
        public DateTime? EvaluationDate { get; set; }


        [Required]
        public int? CriteriaId { get; set; }
        [ForeignKey(nameof(CriteriaId))]
        public Criteria? Criteria { get; set; }  // Navigation property


        public float? Average { get; set; }

        public string? Comments { get; set; }

        // Navigation property
        public Evaluation? Evaluation { get; set; }
    }
}
