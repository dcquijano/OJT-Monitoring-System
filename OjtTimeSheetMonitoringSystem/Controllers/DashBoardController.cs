using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OjtTimeSheetMonitoringSystem.Data;
using OjtTimeSheetMonitoringSystem.ViewModels;
using System.Security.Claims;

namespace OjtTimeSheetMonitoringSystem.Controllers
{
    public class DashboardController : Controller
    {
        private readonly OjtTimeSheetMonitoringSystemContext _context;

        public DashboardController(OjtTimeSheetMonitoringSystemContext context)
        {
            _context = context;
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Admin()
        {
            // Retrieve the logged-in user's name from the session
            var adminName = HttpContext.Session.GetString("AdminName");
            ViewBag.AdminName = adminName; // Pass the name to ViewBag

            var SchoolCount = await _context.School.CountAsync();
            var OjtCount = await _context.Ojt.CountAsync();
            var AttendanceCount = await _context.Attendance.CountAsync();
            var TaskCount = await _context.Tasks.CountAsync();
            var AssignmentCount = await _context.Assignments.CountAsync();
            var ProgressCount = await _context.ProgressMonitoring.CountAsync();
            var EvaluationCount = await _context.Evaluation.CountAsync();
            var ReportTaskAssignmentCount = await _context.Tasks.CountAsync();
            var ReportAttendanceCount = await _context.Attendance.CountAsync();
            var ReportEvaluationCount = await _context.Evaluation.CountAsync();

            var viewModel = new AdminDashBoardViewModel
            {
                SchoolCount = SchoolCount,
                OjtCount = OjtCount,
                AttendanceCount = AttendanceCount,
                TaskCount = TaskCount,
                AssignmentCount = AssignmentCount,
                ProgressCount = ProgressCount,
                EvaluationCount = EvaluationCount,
                ReportTaskAssignmentCount = ReportTaskAssignmentCount,
                ReportAttendanceCount = ReportAttendanceCount,
                ReportEvaluationCount = ReportEvaluationCount
            };

            return View(viewModel);
        }

        [Authorize(Roles = "Ojt")]
        public async Task<IActionResult> Ojt()
        {
            // Retrieve the OjtName from the session
            ViewBag.OjtName = HttpContext.Session.GetString("OjtName");
            // Retrieve the logged-in user's OjtId from claims
            var userOjtIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int ojtId;
            if (!int.TryParse(userOjtIdClaim, out ojtId) || ojtId == 0)
            {
                // If OjtId is not valid, return an empty dashboard or handle as needed
                return View(new OjtDashBoardViewModel());
            }

            // Get the logged-in OJT user's full name
            var OjtFullName = await _context.Ojt
                .Where(o => o.OjtId == ojtId)
                .Select(o => o.FullName)
                .FirstOrDefaultAsync();

            // Get the attendance details specific to the logged-in OJT user
            var AtendancetotalHoursCount = await _context.Attendance
                .Where(a => a.OjtId == ojtId)
                .Select(h => h.TotalHours.GetValueOrDefault())
                .ToListAsync();

            var AtendancetotalAccumulatedHoursCount = await _context.Attendance
                .Where(a => a.OjtId == ojtId)
                .Select(a => a.TotalAccumulatedHours.GetValueOrDefault())
                .ToListAsync();

            // Get the count of attendance records specific to the logged-in OJT user
            var AttendanceCount = await _context.Attendance
                .Where(a => a.OjtId == ojtId)
                .CountAsync();

            // Populate the ViewModel with the specific data for the logged-in OJT user
            var viewModel = new OjtDashBoardViewModel
            {
                OjtFullNames = new List<string> { OjtFullName },
                AtendancetotalHoursCount = AtendancetotalHoursCount,
                AtendancetotalAccumulatedHoursCount = AtendancetotalAccumulatedHoursCount,
                AttendanceCount = AttendanceCount,
            };

            return View(viewModel);
        }

    }
}
