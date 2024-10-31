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

        [Required(ErrorMessage = "Task Name is required.")]
        public string? TaskName { get; set; }

        [Required(ErrorMessage = "Task Description is required.")]
        public string? TaskDescription { get; set; }

        [Required]
        [Display(Name = "Student Name")]
        public int? OjtId { get; set; }

        [Required(ErrorMessage = "Start Date is required.")]
        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }

        [Required(ErrorMessage = "Due Date is required.")]
        [DataType(DataType.Date)]
        public DateTime? DueDate { get; set; }


        public int TaskStatus { get; set; }

        // Assignment Details
        public int AssignmentId { get; set; }
 
        public string? AssignmentDescription { get; set; }

        public int AssignmentStatus { get; set; }

        // Progress Monitoring Details
        public int? ProgressMonitoringId { get; set; }

        public List<string>? ProgressComments { get; set; } = new List<string>();
        [DataType(DataType.Date)]

        public DateTime? ProgressCreatedDate { get; set; }


        // Related Lists (for dropdowns)
        public IEnumerable<Ojt>? AvailableOjts { get; set; }

   
        // List of Assignments
        public List<AssignmentViewModel> Assignments { get; set; }

        // Progress Attribute
        [Required]
        [Range(0, 100, ErrorMessage = "Progress must be between 0 and 100.")]
        [Display(Name = "Progress (%)")]
        public int Progress { get; set; }  // New Progress attribute



        // Initialize AvailableOjts to avoid null references
        public TaskAssignmentViewModel()
        {
            AvailableOjts = new List<Ojt>();
            Assignments = new List<AssignmentViewModel>();
        }
    }
    public class AssignmentViewModel
    {
        public int AssignmentId { get; set; } 

        [Required(ErrorMessage = "Assignment description is required.")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Assignment status is required.")]
        public int Status { get; set; }

        // Add this property to track if the assignment is marked for removal
        public bool IsRemoved { get; set; } = false;

        public IFormFile? ImageFile { get; set; } // File upload
        public string? ImagePath { get; set; }
        public List<string>? ProgressComments { get; set; }
    }
}
