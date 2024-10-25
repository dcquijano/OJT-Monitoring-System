using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace OjtTimeSheetMonitoringSystem.Models
{
    public class SubCriteria
    {
        public int SubCriteriaId { get; set; }

        [Required]
        [Display(Name = "Criteria")]
        public int? CriteriaId { get; set; }

        [ForeignKey(nameof(CriteriaId))]
        public Criteria? Criteria { get; set; }

        public string? Description { get; set; }

        public int? Score { get; set; }


        public ICollection<EvaluationCriteria> EvaluationCriteria { get; set; } 
    }
}
