using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OjtTimeSheetMonitoringSystem.Models
{
    public class Admin
    {
        [Key]
        public int AdminId { get; set; }

        [Required]
        [Display(Name ="Full Name")]
        public string? FullName { get; set; }

        [Required]
        [Display(Name = "Email Address")]
        public string? EmailAddress { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [Required]
        [Display(Name ="Role")]
        public int? UserRoleId { get; set; }
        [ForeignKey(nameof(UserRoleId))]
        public UserRole? UserRole { get; set; }
    }
}
