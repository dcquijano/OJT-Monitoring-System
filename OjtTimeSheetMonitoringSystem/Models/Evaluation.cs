    using System.ComponentModel.DataAnnotations.Schema;
    using System.ComponentModel.DataAnnotations;

namespace OjtTimeSheetMonitoringSystem.Models
{
    public class Evaluation
    {
        [Key]
        public int EvaluationId { get; set; }

        [Required]
        public int? OjtId { get; set; }
        [ForeignKey(nameof(OjtId))]
        public Ojt? Ojt { get; set; }  // Navigation property


        [Required]
        public int? SubCriteriaId { get; set; }
        [ForeignKey(nameof(SubCriteriaId))]
        public SubCriteria? SubCriteria { get; set; }  // Navigation property


        // Additional properties for the relationship
        public int? Score { get; set; }

        public virtual ICollection<EvaluationCriteria>? EvaluationCriterias { get; set; }

    }
}


