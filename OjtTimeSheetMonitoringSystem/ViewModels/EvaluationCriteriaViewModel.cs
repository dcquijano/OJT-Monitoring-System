using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace OjtTimeSheetMonitoringSystem.ViewModels
{
    public class EvaluationCriteriaViewModel
    {
        [Key]
        public int SummaryId { get; set; }

        // Fields from Criteria
        public int? CriteriaId { get; set; }  // Nullable because it may not be initially set
        public string? CriteriaName { get; set; } // Nullable if it might not have a value

        public List<CriteriaViewModel>? CriteriaList { get; set; }
        // If it's a dropdown, use SelectListItem
        public IEnumerable<SelectListItem>? CriteriaSelectList { get; set; }

        // Fields from Sub_Criteria
        public int? Sub_CriteriaId { get; set; }
        public string? Description { get; set; }

        public IEnumerable<SelectListItem>? SubCriteriaList { get; set; }  // SelectList for dropdown


        // Fields from Evaluation
        public int EvaluationId { get; set; }
        public int? OjtId { get; set; }  // Nullable to allow for unselected state
        public IEnumerable<SelectListItem>? OjtList { get; set; }  // SelectList for OJTs
        public string? FullName { get; set; } // Assuming this might not always be set

        // Score field which may or may not have a value initially
        public int? Score { get; set; }

        // Fields from EvaluationCriteria
        public int EvaluationCriteriaId { get; set; }
        public DateTime? EvaluationDate { get; set; }  // Nullable for flexibility
        public float? Average { get; set; }  // Nullable as it might not be calculated immediately
        public string? Comment { get; set; }
    }

    public class SubCriteriaViewModel
    {
        public int SubCriteriaId { get; set; }  // Unique ID for sub-criteria
        public string? Description { get; set; }  // Sub-criteria description
    }

    public class CriteriaViewModel
    {
        public int CriteriaId { get; set; }  // Unique ID for criteria
        public string? CriteriaName { get; set; }  // Criteria name (like "Work Skills", etc.)
        public float Average { get; set; }  // Average score for this criteria

        public string? Description { get; set; }  // Sub-criteria description
        // SubCriteriaList will contain related sub-criteria for this particular criteria
        public List<SubCriteriaViewModel>? SubCriteriaList { get; set; }
    }
}
