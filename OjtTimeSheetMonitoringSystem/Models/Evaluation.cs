    using System.ComponentModel.DataAnnotations.Schema;
    using System.ComponentModel.DataAnnotations;

namespace OjtTimeSheetMonitoringSystem.Models
{
    public class Evaluation
    {
        [Key]
        public int EvaluationId { get; set; }

        [Required]
        public int? OjtId { get; set; }
        [ForeignKey(nameof(OjtId))]
        public Ojt? Ojt { get; set; }  

        public float? OverAllAverage { get; set; }

        public string? Comment { get; set; }

        public virtual ICollection<EvaluationCriteria> EvaluationCriteria { get; set; }

    }

}



