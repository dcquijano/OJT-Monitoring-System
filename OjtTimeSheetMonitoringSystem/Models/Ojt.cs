using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace OjtTimeSheetMonitoringSystem.Models
{
    public class Ojt
    {
        [Key]
        public int OjtId { get; set; }

        [Required]
        [Display(Name = "Full Name")]
        public string? FullName { get; set; }

        [Required]
        public string? Address { get; set; }

        [Required]
        [Display(Name = "Contact")]
        public string? ContactNo { get; set; }

        [Required]
        [Display(Name = "Email Address")]
        public string? EmailAddress { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        // New Fields for Email Verification
        public string? VerificationToken { get; set; }

        public EmailStatus EmailStatus { get; set; } = EmailStatus.NotConfirmed;

        public DateTime? VerificationTokenExpiry { get; set; }

        [Required]
        [Display(Name = "School Name")]
        public int? SchoolId { get; set; }

        [ForeignKey(nameof(SchoolId))]
        public School? School { get; set; }

        [Required]
        [DataType(DataType.Time)]
        public DateTime? TimeInAM { get; set; } = default(DateTime?);

        [Required]
        [DataType(DataType.Time)]
        public DateTime? TimeOutAM { get; set; } = default(DateTime?);

        [Required]
        [DataType(DataType.Time)]
        public DateTime? TimeInPM { get; set; } = default(DateTime?);

        [Required]
        [DataType(DataType.Time)]
        public DateTime? TimeOutPM { get; set; } = default(DateTime?);

        [Required]

        [Display(Name = "Total Hours")]
        public double? TotalHours { get; set; }

        [Required]
        [Display(Name = "Total Accumulated Hours")]
        public double? TotalAccumulatedHours { get; set; }

        [Required]
        [Display(Name = "Role")]
        public int? UserRoleId { get; set; }
        [ForeignKey(nameof(UserRoleId))]
        public UserRole? UserRole { get; set; }
    }

    public enum EmailStatus
    {
        NotConfirmed = 0,
        Confirmed = 1
    }
}
