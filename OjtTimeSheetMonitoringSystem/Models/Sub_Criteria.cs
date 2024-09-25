using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace OjtTimeSheetMonitoringSystem.Models
{
    public class Sub_Criteria
    {
        public int Sub_CriteriaId { get; set; }

        [Required]
        [Display(Name = " Criteria Name")]
        public int? CriteriaId { get; set; }

        [ForeignKey(nameof(CriteriaId))]
        public Criteria? Criteria { get; set; }

        public string? Description { get; set; }
    }
}
