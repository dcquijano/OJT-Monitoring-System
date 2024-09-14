using OjtTimeSheetMonitoringSystem.Data;

namespace OjtTimeSheetMonitoringSystem.Services
{
    public class AttendanceService:IAttendanceService
    {
        private readonly OjtTimeSheetMonitoringSystemContext _context;

        public AttendanceService(OjtTimeSheetMonitoringSystemContext context)
        {
            _context = context; 
        }

        public double GetAccumulatedHours(int OjtId)
        {
            var TotalHours = _context.Attendance
                 .Where(a => a.OjtId == OjtId)
                 .Sum(a => a.TotalHours);

            return TotalHours ?? 0;
        }
        
        public double GetRemainingHours(int OjtId)
        {
            double AccumulatedHours = GetAccumulatedHours(OjtId);

            var OjtRequiredHours = _context.Ojt
                .Where(o => o.OjtId == OjtId)
                .Sum(o => o.TotalAccumulatedHours);

            double remainingHours = (OjtRequiredHours ?? 0) - AccumulatedHours;
            return remainingHours;
        }

    }
}
