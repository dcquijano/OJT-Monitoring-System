using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OjtTimeSheetMonitoringSystem.Models
{
    public class Evaluation_Criteria
    {
        [Key]
        
        public int Evaluation_CriteriaId { get; set; }

        [Required]
        public int? EvaluationId { get; set; }
        [ForeignKey(nameof(EvaluationId))]
        public Evaluation? Evaluation { get; set; }  // Navigation property


        public float? Average { get; set; }

        public string? Comments { get; set; }

    }
}
