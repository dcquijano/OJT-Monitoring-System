using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OjtTimeSheetMonitoringSystem.Data;
using OjtTimeSheetMonitoringSystem.ViewModels;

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

            // Get the list of all OJT students' full names
            var OjtFullNames = await _context.Ojt.Select(o => o.FullName).ToListAsync();

            // Convert nullable double? to double using GetValueOrDefault()
            var AtendancetotalHoursCount = await _context.Attendance
                .Select(h => h.TotalHours.GetValueOrDefault()) // Convert nullable to non-nullable
                .ToListAsync();

            var AtendancetotalAccumulatedHoursCount = await _context.Attendance
                .Select(a => a.TotalAccumulatedHours.GetValueOrDefault()) // Convert nullable to non-nullable
                .ToListAsync();

            // Get the count of attendance records
            var AttendanceCount = await _context.Attendance.CountAsync();


            var vieWModel = new OjtDashBoardViewModel
            {
               OjtFullNames = OjtFullNames,
               AtendancetotalHoursCount = AtendancetotalHoursCount,
                AtendancetotalAccumulatedHoursCount = AtendancetotalAccumulatedHoursCount,
                AttendanceCount = AttendanceCount,
            };
            return View(vieWModel);
        }
    }
}
