using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OjtTimeSheetMonitoringSystem.Models
{
    public class EvaluationCriteria
    {
        [Key]
        public int EvaluationCriteriaId { get; set; }

        [Required]
        public int? CriteriaId { get; set; }
        [ForeignKey(nameof(CriteriaId))]
        public Criteria? Criteria { get; set; }  // Navigation property

        [Required]
        public int? SubCriteriaId { get; set; }
        [ForeignKey(nameof(SubCriteriaId))]
        public SubCriteria? SubCriteria { get; set; }  // Navigation property


        [Required]
        public int? EvaluationId { get; set; }
        [ForeignKey(nameof(EvaluationId))]
        public Evaluation? Evaluation { get; set; }  // Navigation property

        // Additional properties for the relationship
        public int? TotalScore { get; set; }

        public float? Average { get; set; }

        public string? Comment { get; set; }

        
    }

}

