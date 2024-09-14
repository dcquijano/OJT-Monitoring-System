using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace OjtTimeSheetMonitoringSystem.Models
{
    public class Ojt
    {
        public int OjtId { get; set; }

        public string? FullName { get; set; }

        public string? Address { get; set; }

        public string? ContactNo { get; set; }

        public string? EmailAddress { get; set; }

        [Required]
        [Display(Name = "School Name")]
        public int? SchoolId { get; set; }

        [ForeignKey(nameof(SchoolId))]
        public School? School { get; set; }


        [DataType(DataType.Time)]
        public DateTime? TimeInAM { get; set; } = default(DateTime?);

        [DataType(DataType.Time)]
        public DateTime? TimeOutAM { get; set; } = default(DateTime?);

        [DataType(DataType.Time)]
        public DateTime? TimeInPM { get; set; } = default(DateTime?);

        [DataType(DataType.Time)]
        public DateTime? TimeOutPM { get; set; } = default(DateTime?);

        public double? TotalHours { get; set; }
         
        public double? TotalAccumulatedHours { get; set; }
    }
}
