using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace OjtTimeSheetMonitoringSystem.Models
{
    public class SubCriteria
    {
        [Key]
        public int SubCriteriaId { get; set; }

        [Required]
        [Display(Name = "Criteria")]
        public int? CriteriaId { get; set; }

        [ForeignKey(nameof(CriteriaId))]
        public Criteria? Criteria { get; set; }
        [Required]
        public string? Description { get; set; }



    }
}
