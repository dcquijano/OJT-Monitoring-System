using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace OjtTimeSheetMonitoringSystem.Models
{
    public class Attendance
    {
        public int AttendanceId { get; set; }

        [Required]
        [Display(Name = "Full Name")]
        public int? OjtId { get; set; }

        [ForeignKey(nameof(OjtId))]
        public Ojt? Ojt { get; set; }

        [DataType(DataType.Date)]
        public DateTime? Date { get; set; }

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
