using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OjtTimeSheetMonitoringSystem.Models
{
    public class SubCriteriaScore
    {
        [Key]
        public int SubCriteriaScoreId { get; set; }

        [Required]
        public int? EvaluationCriteriaId { get; set; }
        [ForeignKey(nameof(EvaluationCriteriaId))]
        public EvaluationCriteria? EvaluationCriteria { get; set; }


        [Required]
        public int? SubCriteriaId { get; set; }
        [ForeignKey(nameof(SubCriteriaId))]
        public SubCriteria? SubCriteria { get; set; }

        public int? Score { get; set; }

        

    }
}
