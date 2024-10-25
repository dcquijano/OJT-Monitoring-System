using Microsoft.AspNetCore.Mvc.Rendering;
using OjtTimeSheetMonitoringSystem.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OjtTimeSheetMonitoringSystem.ViewModels
{
    public class EvaluationCriteriaViewModel
    {
        [Display(Name = "OJT ID")]
        [Required(ErrorMessage = "Selecting an OJT Student is required.")]
        public int? OjtId { get; set; }

        [Display(Name = "Full Name")]
        public string? FullName { get; set; }

        // This should be IEnumerable<SelectListItem>
        [Display(Name = "Select OJT Student")]
        public IEnumerable<SelectListItem> OjtList { get; set; } = new List<SelectListItem>();

        public List<CriteriaViewModel> CriteriaList { get; set; } = new List<CriteriaViewModel>();

        [Display(Name = "Evaluation ID")]
        public int EvaluationId { get; set; }

        [Display(Name = "Overall Average")]
        public float? OverAllAverage { get; set; }

        [Display(Name = "Evaluation Criteria ID")]
        public int EvaluationCriteriaId { get; set; }

        [Display(Name = "Total Score")]
        public int? TotalScore { get; set; }

        [Display(Name = "Average Score")]
        public float? Average { get; set; }

        [Display(Name = "Comments")]
        [StringLength(500, ErrorMessage = "Comments cannot exceed 500 characters.")]
        public string? Comment { get; set; }

        public int CriteriaId { get; set; }

    }

    public class CriteriaViewModel
    {
        public int CriteriaId { get; set; }

        [Display(Name = "Criteria Name")]
        [Required(ErrorMessage = "Criteria name is required.")]
        public string CriteriaName { get; set; }

        public List<SubCriteriaViewModel> SubCriteriaList { get; set; } = new List<SubCriteriaViewModel>();

        [Display(Name = "Comment")]
        public string? Comment { get; set; } // Add comment here
    }

    public class SubCriteriaViewModel
    {
        public int SubCriteriaId { get; set; }

        [Display(Name = "Description")]
        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; }



        // Added SubCriteriaScore ViewModel inside SubCriteriaViewModel
        public List<SubCriteriaScoreViewModel> SubCriteriaScores { get; set; } = new List<SubCriteriaScoreViewModel>();
    }

    public class SubCriteriaScoreViewModel
    {
        [Display(Name = "SubCriteriaScore ID")]
        public int SubCriteriaScoreId { get; set; }

        [Display(Name = "Evaluation Criteria ID")]
        [Required(ErrorMessage = "Evaluation Criteria is required.")]
        public int? EvaluationCriteriaId { get; set; }

        [Display(Name = "Sub Criteria ID")]
        [Required(ErrorMessage = "Sub Criteria is required.")]
        public int? SubCriteriaId { get; set; }

        [Display(Name = "Score")]
        [Range(1, 4, ErrorMessage = "Score must be between 1 and 4")]
        public int? Score { get; set; }
    }
}
