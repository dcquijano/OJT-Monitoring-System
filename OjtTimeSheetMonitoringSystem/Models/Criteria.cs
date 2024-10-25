using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OjtTimeSheetMonitoringSystem.Models
{
    public class Criteria
    {
        [Key]
        public int CriteriaId { get; set; }

        public string? CriteriaName { get; set; }

        // navigation property
        public ICollection<SubCriteria> SubCriteria { get; set; } 

        public  ICollection<EvaluationCriteria> EvaluationCriteria { get; set; } 
    }
}

