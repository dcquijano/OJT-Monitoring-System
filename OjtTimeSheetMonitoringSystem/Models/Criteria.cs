using System.ComponentModel.DataAnnotations;

namespace OjtTimeSheetMonitoringSystem.Models
{
    public class Criteria
    {
        [Key]
        public int CriteriaId { get; set; }


        public string? CriteriaName { get; set; }

        public ICollection<SubCriteria>? SubCriterias { get; set; } // Navigation property for Sub_Criterias

        public ICollection<EvaluationCriteria>? EvaluationCriterias { get; set; }

  
    }

}