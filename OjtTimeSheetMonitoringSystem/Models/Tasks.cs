using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OjtTimeSheetMonitoringSystem.Models
{
    public class Tasks
    {
        [Key]
        public int TaskId { get; set; }

        public string? TaskName { get; set; }

        public string? Description { get; set; }

        [Required]
        [Display(Name = "Assigned To")]
        public int? OjtId { get; set; }

        [ForeignKey(nameof(OjtId))]
        public Ojt? Ojt { get; set; }

        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DueDate { get; set; }

        public int Status { get; set; }
        // New Progress Attribute (0 to 100)
        [Range(0, 100, ErrorMessage = "Progress must be between 0 and 100.")]
        public int Progress { get; set; }

        public IEnumerable<Assignment>? Assignments { get; set; }
        public IEnumerable<ProgressMonitoring>? ProgressMonitorings { get; set; }

        //public Tasks()
        //{
        //    Assignments = new List<Assignment>(); // Initialize to avoid null references
        //    ProgressMonitorings = new List<ProgressMonitoring>(); // Initialize to avoid null references
        //}
    }
}
