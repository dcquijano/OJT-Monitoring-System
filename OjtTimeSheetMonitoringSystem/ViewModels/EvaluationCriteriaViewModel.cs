using Microsoft.AspNetCore.Mvc.Rendering;
using OjtTimeSheetMonitoringSystem.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OjtTimeSheetMonitoringSystem.ViewModels
{
    public class EvaluationCriteriaViewModel
    {
        // Evaluation Fields
        [Required(ErrorMessage = "Evaluation Criteria ID is required.")]
        public int EvaluationCriteriaId { get; set; } // Primary key for evaluation criteria

        [Required(ErrorMessage = "Evaluation ID is required.")]
        public int EvaluationId { get; set; } // Primary key for the evaluation

        public int? OjtId { get; set; } // OJT ID (Nullable to allow for unselected state)

        [Display(Name = "Full Name")]
        public string? FullName { get; set; } // Full name of the OJT

        // List for populating OJT dropdown in views
        public IEnumerable<SelectListItem>? OjtList { get; set; }

        // Score field for editing and displaying scores
        [Range(1, 4, ErrorMessage = "Score must be between 1 and 4.")]
        public int? Score { get; set; } // Keep this for view model usage

        // Evaluation Criteria-specific fields
        [StringLength(500, ErrorMessage = "Comment cannot exceed 500 characters.")]
        public string? Comment { get; set; } // Optional field for comments about the evaluation

        public float? Average { get; set; } // Nullable because it may not be calculated immediately

        // Fields related to Criteria
        public int? CriteriaId { get; set; } // Nullable because it might not be selected initially

        [Display(Name = "Criteria Name")]
        public string? CriteriaName { get; set; } // Nullable in case no criteria name is set

        // List of Criteria for dropdowns or multi-selection in views
        public List<CriteriaViewModel>? CriteriaList { get; set; }

        public IEnumerable<SelectListItem>? CriteriaSelectList { get; set; } // SelectList for dropdowns

        // Fields related to Sub-Criteria
        public int? SubCriteriaId { get; set; } // Nullable because it might not be selected initially

        [Display(Name = "Description")]
        public string? Description { get; set; } // Description of the selected Sub-Criteria

        // List of Sub-Criteria for dropdowns or multi-selection in views
        public IEnumerable<SelectListItem>? SubCriteriaList { get; set; }

        // Navigation properties (for relationships)
        public virtual ICollection<EvaluationCriteria>? EvaluationCriterias { get; set; } // Related evaluations
    }

    public class SubCriteriaViewModel
    {
        public int SubCriteriaId { get; set; } // Unique ID for sub-criteria

        [StringLength(200, ErrorMessage = "Description cannot exceed 200 characters.")]
        public string? Description { get; set; } // Description for this sub-criteria

    }

    public class CriteriaViewModel
    {
        public int CriteriaId { get; set; } // Unique ID for criteria

        [Required(ErrorMessage = "Criteria Name is required.")]
        [StringLength(100, ErrorMessage = "Criteria Name cannot exceed 100 characters.")]
        public string? CriteriaName { get; set; } // Name of the criteria (e.g., "Work Skills")

        [StringLength(200, ErrorMessage = "Description cannot exceed 200 characters.")]
        public string? Description { get; set; } // Description of the criteria

        // Score field for editing and displaying scores
        [Range(1, 4, ErrorMessage = "Score must be between 1 and 4.")]
        public int? Score { get; set; } // Keep this for view model usage


        public float? Average { get; set; } // Nullable, average score for this criteria

        // Evaluation Criteria-specific fields
        [StringLength(500, ErrorMessage = "Comment cannot exceed 500 characters.")]
        public string? Comment { get; set; } // Optional field for comments about the evaluation


        // List of related sub-criteria for this particular criteria
        public List<SubCriteriaViewModel>? SubCriteriaList { get; set; }
    }
}
