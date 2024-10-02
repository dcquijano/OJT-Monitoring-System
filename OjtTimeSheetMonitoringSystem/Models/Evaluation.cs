    using System.ComponentModel.DataAnnotations.Schema;
    using System.ComponentModel.DataAnnotations;

    namespace OjtTimeSheetMonitoringSystem.Models
    {
        public class Evaluation
        {
            [Key]
            public int EvaluationId { get; set; }

            [DataType(DataType.Date)]
            public DateTime? EvaluationDate { get; set; }


            [Required]
            public int? OjtId { get; set; }
            [ForeignKey(nameof(OjtId))]
            public Ojt? Ojt { get; set; }  // Navigation property

        
            [Required]
            public int? CriteriaId { get; set; }
            [ForeignKey(nameof(CriteriaId))]
            public Criteria? Criteria { get; set; }  // Navigation property

            // Additional properties for the relationship
            public int? Score { get; set; }

            public ICollection<Evaluation_Criteria>? Evaluation_Criterias { get; set; } // Add this



        
        }
    }


