using System.ComponentModel.DataAnnotations;

namespace OjtTimeSheetMonitoringSystem.ViewModels
{
    public class EvaluationViewModel
    {
        [DataType(DataType.Date)]
        public DateTime EvaluationDate { get; set; }
        public int? OjtId { get; set; }

        // List to store scores for each criteria
        public List<int> Scores { get; set; } = new List<int>();

        // List to store criteria IDs
        public List<int>? CriteriaIds { get; set; }

       
    }
}

