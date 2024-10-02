using OjtTimeSheetMonitoringSystem.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OjtTimeSheetMonitoringSystem.ViewModels
{
    public class EvaluationViewModel
    {
        [Key]
        public int EvaluationId { get; set; }

        [DataType(DataType.Date)]
        public DateTime? EvaluationDate { get; set; }

        [Required]
        public int? OjtId { get; set; }

        public string? OjtFullName { get; set; } // Ensure this property is defined

        [Required]
        public int? CriteriaId { get; set; }

        public string? CriteriaName { get; set; }

        [Required]
        public int? Sub_CriteriaId { get; set; } // Ensure this property is defined

        public string? SubCriteriaDescription { get; set; } // Ensure this property is defined

        public int? Score { get; set; }

        public float? Average { get; set; } // Ensure this property is defined

        public string? Comments { get; set; }

        public ICollection<Evaluation_Criteria>? Evaluation_Criterias { get; set; } // Include this if necessary
    }
}
