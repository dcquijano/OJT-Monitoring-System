using System.ComponentModel.DataAnnotations;

namespace OjtTimeSheetMonitoringSystem.ViewModels
{
    public class EvaluationCriteriaViewModel
    {
        [Key]
        public int SummaryId { get; set; }

        // Fields from Criteria
        public int? CriteriaId { get; set; }
        public string? CriteriaName { get; set; }

        // Fields from Sub_Criteria
        public int? Sub_CriteriaId { get; set; }
        public string? SubCriteriaDescription { get; set; }

        // Fields from Evaluation
        public int EvaluationId { get; set; }
        public int? OjtId { get; set; }
        public string? FullName { get; set; }
        public int? Score { get; set; }

        // Fields from EvaluationCriteria
        public int EvaluationCriteriaId { get; set; }
        public DateTime? EvaluationDate { get; set; }
        public float? Average { get; set; }
        public string? Comments { get; set; }
    }
}

