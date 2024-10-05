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
            public Ojt? Ojt { get; set; }  // Navigation property

        
            [Required]
            public int? Sub_CriteriaId { get; set; }
            [ForeignKey(nameof(Sub_CriteriaId))]
            public Sub_Criteria? Sub_Criteria { get; set; }  // Navigation property


            // Additional properties for the relationship
            public int? Score { get; set; }

            public ICollection<EvaluationCriteria>? EvaluationCriterias { get; set; } // Add this



        
        }
    }


