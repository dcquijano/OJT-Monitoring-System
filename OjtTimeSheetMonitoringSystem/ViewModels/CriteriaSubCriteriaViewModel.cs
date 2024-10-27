using System.ComponentModel.DataAnnotations;

namespace OjtTimeSheetMonitoringSystem.ViewModels
{
    public class CriteriaSubCriteriaViewModel
    {
        // Criteria properties
        public int? CriteriaId { get; set; }

        [Required(ErrorMessage = "Criteria Name is required.")]
        public string? CriteriaName { get; set; }

        // SubCriteria properties (this assumes multiple sub-criteria are related to one criteria)
        public List<SubCriteriaDetailsViewModel> SubCriterias { get; set; } = new List<SubCriteriaDetailsViewModel>();

        // You can add additional properties here if needed
        public int EvaluationId { get; set; }

    }

    // Renamed this class to avoid conflicts
    public class SubCriteriaDetailsViewModel
    {
        public int SubCriteriaId { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        public string? Description { get; set; }
       
        public int? Score { get; set; }

        public int EvaluationId { get; set; }
    }
}
