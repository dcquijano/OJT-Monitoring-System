using System.ComponentModel.DataAnnotations;

namespace OjtTimeSheetMonitoringSystem.Models
{
    public class Criteria
    {
        [Key]
        public int? CriteriaId { get; set; }


        public string? CriteriaName { get; set; }

        public ICollection<Sub_Criteria>? Sub_Criterias { get; set; } // Navigation property for Sub_Criterias

        public ICollection<Evaluation_Criteria>? Evaluation_Criterias { get; set; }
    }



}