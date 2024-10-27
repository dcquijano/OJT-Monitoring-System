using System.ComponentModel.DataAnnotations;

namespace OjtTimeSheetMonitoringSystem.Models
{
    public class School
    {
        [Key]
        public int SchoolId { get; set; }

        [Required]
        [Display(Name = "School Name")]
        public string? SchoolName { get; set; }

        [Required]
        [Display(Name = "Contact Person")]
        public string? ContactPerson { get; set; }

        [Required]
        [Display(Name ="Contact No")]
        public string? ContactNo { get; set; }

        [Required]
        [Display(Name = "Email Address")]
        public string? EmailAddress { get; set; }
    }
}
