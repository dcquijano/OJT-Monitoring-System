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

            // Count different entities for dashboard display
            var SchoolCount = await _context.School.CountAsync();
            var OjtCount = await _context.Ojt.CountAsync();
            var AttendanceCount = await _context.Attendance.CountAsync();
            var TaskCount = await _context.Tasks.CountAsync();
            //var AssignmentCount = await _context.Assignments.CountAsync();
            //var ProgressCount = await _context.ProgressMonitoring.CountAsync();
            //var EvaluationCount = await _context.Evaluation.CountAsync();
            //var ReportTaskAssignmentCount = await _context.Tasks.CountAsync();
            //var ReportAttendanceCount = await _context.Attendance.CountAsync();
            //var ReportEvaluationCount = await _context.Evaluation.CountAsync();

            var viewModel = new AdminDashBoardViewModel
            {
                SchoolCount = SchoolCount,
                OjtCount = OjtCount,
                AttendanceCount = AttendanceCount,
                TaskCount = TaskCount,
                //AssignmentCount = AssignmentCount,
                //ProgressCount = ProgressCount,
                //EvaluationCount = EvaluationCount,
                //ReportTaskAssignmentCount = ReportTaskAssignmentCount,
                //ReportAttendanceCount = ReportAttendanceCount,
                //ReportEvaluationCount = ReportEvaluationCount
            };

            return View(viewModel);
        }


        [Authorize(Roles = "Ojt")]
        public async Task<IActionResult> Ojt()
        {
            // Retrieve the logged-in user's email from claims
            var userEmailClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            string ojtFullName;

            // Check if the user is logged in as OJT
            if (!string.IsNullOrEmpty(userEmailClaim))
            {
                // Get the logged-in OJT user's full name using the email
                var ojt = await _context.Ojt.FirstOrDefaultAsync(o => o.EmailAddress == userEmailClaim);
                if (ojt != null)
                {
                    ojtFullName = ojt.FullName;
                    ViewBag.OjtName = ojtFullName; // Pass the name to ViewBag

                    // Get the attendance details specific to the logged-in OJT user
                    var AtendancetotalHoursCount = await _context.Attendance
                        .Where(a => a.OjtId == ojt.OjtId)
                        .Select(h => h.TotalHours.GetValueOrDefault())
                        .ToListAsync();

                    var AtendancetotalAccumulatedHoursCount = await _context.Attendance
                        .Where(a => a.OjtId == ojt.OjtId)
                        .Select(a => a.TotalAccumulatedHours.GetValueOrDefault())
                        .ToListAsync();

                    // Get the count of attendance records specific to the logged-in OJT user
                    var AttendanceCount = await _context.Attendance
                        .Where(a => a.OjtId == ojt.OjtId)
                        .CountAsync();

                    // Populate the ViewModel with the specific data for the logged-in OJT user
                    var viewModel = new OjtDashBoardViewModel
                    {
                        AtendancetotalHoursCount = AtendancetotalHoursCount,
                        AtendancetotalAccumulatedHoursCount = AtendancetotalAccumulatedHoursCount,
                    };

                    return View(viewModel);
                }
            }

            // If we reach here, return an empty dashboard or handle as needed
            return View(new OjtDashBoardViewModel());
        }

    }
}
