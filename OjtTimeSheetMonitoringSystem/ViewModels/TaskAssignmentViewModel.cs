using OjtTimeSheetMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OjtTimeSheetMonitoringSystem.ViewModels
{
    public class TaskAssignmentViewModel
    {
        // Task Details
        public int TaskId { get; set; }

        [Required]
        public string? TaskName { get; set; }

        public string? TaskDescription { get; set; }

        [Required]
        [Display(Name = "Assigned To")]
        public int? OjtId { get; set; }

        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DueDate { get; set; }

        public int TaskStatus { get; set; }

        // Assignment Details
        public int AssignmentId { get; set; }
        public string? AssignmentDescription { get; set; }
        public int AssignmentStatus { get; set; }

        // Progress Monitoring Details
        public int ProgressMonitoringId { get; set; }
        public string? ProgressComments { get; set; }
        [DataType(DataType.Date)]
        public DateTime? ProgressCreatedDate { get; set; }

        // Related Lists (for dropdowns)
        public IEnumerable<Ojt>? AvailableOjts { get; set; }

        // Initialize AvailableOjts to avoid null references
        public TaskAssignmentViewModel()
        {
            AvailableOjts = new List<Ojt>();
        }
    }
}
