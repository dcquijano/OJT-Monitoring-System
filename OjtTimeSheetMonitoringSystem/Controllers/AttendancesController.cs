using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.SqlServer.Server;
using OjtTimeSheetMonitoringSystem.Data;
using OjtTimeSheetMonitoringSystem.Helpers;
using OjtTimeSheetMonitoringSystem.Models;
using OjtTimeSheetMonitoringSystem.Services;

namespace OjtTimeSheetMonitoringSystem.Controllers
{
    public class AttendancesController : Controller
    {
        private readonly OjtTimeSheetMonitoringSystemContext _context;
        private readonly IAttendanceService _attendanceService;
        private decimal Totalrender = 0;

        public AttendancesController(OjtTimeSheetMonitoringSystemContext context, IAttendanceService attendanceService)
        {
            _context = context;
            _attendanceService = attendanceService ?? throw new ArgumentNullException(nameof(attendanceService));
        }

        // GET: Attendances
        [Authorize(Roles = "Admin,Ojt")]
        public async Task<IActionResult> Index()
        {
            // Retrieve the user's email from claims
            var userEmailClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            IQueryable<Attendance> attendances;

            if (User.IsInRole("Ojt") && !string.IsNullOrEmpty(userEmailClaim))
            {
                // If user is an Ojt, filter attendances for this specific OJT user's email
                var ojt = await _context.Ojt.FirstOrDefaultAsync(o => o.EmailAddress == userEmailClaim);
                if (ojt != null)
                {
                    attendances = _context.Attendance
                        .Include(a => a.Ojt)
                        .Where(a => a.OjtId == ojt.OjtId);
                }
                else
                {
                    // If the OJT user is not found, return an empty list
                    return View(new List<Attendance>());
                }
            }
            else if (User.IsInRole("Admin"))
            {
                // If user is an Admin, show all attendances
                attendances = _context.Attendance.Include(a => a.Ojt);
            }
            else
            {
                // If no role matches, return an empty list
                return View(new List<Attendance>());
            }

            return View(await attendances.ToListAsync());
        }



        // GET: Attendances/Details/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var attendance = await _context.Attendance
                .Include(a => a.Ojt)
                .FirstOrDefaultAsync(m => m.AttendanceId == id);
            if (attendance == null)
            {
                return NotFound();
            }

            return View(attendance);
        }


        public IActionResult AttendanceCheck()
        {
            return View();
        }


  

        // GET: Attendances/TimeInAM
        public IActionResult TimeInAm()
        {
            ViewData["OjtId"] = new SelectList(_context.Ojt, "OjtId", "FullName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TimeInAm(int ojtId, string password)
        {
       

            // Retrieve OJT record by ID
            var ojt = await _context.Ojt.FindAsync(ojtId);
            if (ojt == null)
            {
                TempData["ErrorMessage"] = "Invalid Student Id.";
                return RedirectToAction("AttendanceCheck");
            }

            // Check if email is confirmed using the EmailStatus enum
            if (ojt.EmailStatus != EmailStatus.Confirmed)
            {
                TempData["ErrorMessage"] = $"Student ID {ojt.OjtId} cannot time in. Please verify your email first.";
                return RedirectToAction("AttendanceCheck");
            }


            // Verify password using BCrypt
            if (!PasswordHelper.VerifyPassword(password, ojt.Password))
            {
                TempData["ErrorMessage"] = "Invalid password.";
                return RedirectToAction("AttendanceCheck");
            }

            // Return if the Ojt already has time-out data.
            var attendanceData = await _context.Attendance
                .Where(a => a.OjtId == ojtId && a.Date == DateTime.Now.Date)
                .FirstOrDefaultAsync();

            // Return if the OJT already has time-in AM data
            if (attendanceData != null && attendanceData.TimeInAM.HasValue)
            {
                TempData["ErrorMessage"] = "You have already timed in for AM today.";
                return RedirectToAction("AttendanceCheck");
            }

            // Get total remaining and OJT requirement hours
            double TotalRemainingHours = _attendanceService.GetRemainingHours(ojtId);
            double OjtRequirementsHours = ojt.TotalAccumulatedHours ?? 0;
            if (TotalRemainingHours <= 0)
            {
                TotalRemainingHours = OjtRequirementsHours;
            }
            // Create a new attendance record
            var attendance = new Attendance
            {
                Date = DateTime.Now.Date,
                TimeInAM = DateTime.Now,
                OjtId = ojtId,
                TotalHours = 0, // Initialize to 0 or empty,
                TotalAccumulatedHours = TotalRemainingHours,
            };

            // Add attendance record to the context and save changes
            _context.Add(attendance);
            await _context.SaveChangesAsync();

            // Set a success message for the time-in operation
            TempData["SuccessMessage"] = "Successfully timed in for AM.";

            //Return to Attendance Check
            return RedirectToAction("AttendanceCheck");
        }


        // GET: Attendances/TimeOutAm
        public IActionResult TimeOutAm()
        {
            ViewData["OjtId"] = new SelectList(_context.Ojt, "OjtId", "FullName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TimeOutAm(int ojtId,string password)
        {
            // Retrieve OJT record by ID
            var ojt = await _context.Ojt.FindAsync(ojtId);
            if (ojt == null)
            {
                TempData["ErrorMessage"] = "Invalid Student Id.";
                return RedirectToAction("AttendanceCheck");
            }

            // Check if email is confirmed using the EmailStatus enum
            if (ojt.EmailStatus != EmailStatus.Confirmed)
            {
                TempData["ErrorMessage"] = $"Student ID {ojt.OjtId} cannot time out. Please verify your email first.";
                return RedirectToAction("AttendanceCheck");
            }

            // Verify password using BCrypt
            if (!PasswordHelper.VerifyPassword(password, ojt.Password))
            {
                TempData["ErrorMessage"] = "Invalid password.";
                return RedirectToAction("AttendanceCheck");
            }

            // Retrieve attendance record for the specified OJT on the current date
            var attendance = await _context.Attendance
                                           .Include(a => a.Ojt) // include ojt
                                           .Where(a => a.OjtId == ojtId && a.Date == DateTime.Now.Date)
                                           .FirstOrDefaultAsync();

            // Check if attendance record exists for the given OJT
            if (attendance == null)
            {
                TempData["ErrorMessage"] = "No attendance record found for today.";
                return RedirectToAction("AttendanceCheck");
            }

            // Return if the Ojt already has time-out data.
            if (attendance.TimeOutAM.HasValue)
            {
                TempData["ErrorMessage"] = "You have already timed out for AM today.";
                return RedirectToAction("AttendanceCheck");
            }
            attendance.TimeOutAM = DateTime.Now;

            // Ensure TimeInAM is not null before calculating hours worked in the AM session
            Double TotalAmHours = 0;
            if (attendance.TimeInAM != null && attendance.TimeOutAM != null)
            {
                // Calculate the total hours between TimeInAM and TimeOutAM
                TimeSpan duration = (attendance.TimeOutAM.Value - attendance.TimeInAM.Value);
                TotalAmHours = duration.TotalHours;
            }

            var Ojt = attendance.Ojt;

            // Retrieve required and accumulated hours for OJT
            double OjtRequiredHours = Ojt?.TotalAccumulatedHours ?? 0;
            double TotalAccumulatedHours = _attendanceService.GetAccumulatedHours(ojtId);
            double TotalRemainingHours = 0;

            
            int TotalHrs = (int)TotalAmHours;

            TotalAccumulatedHours += TotalHrs;
            TotalRemainingHours = (OjtRequiredHours - TotalAccumulatedHours);

            attendance.TotalHours = TotalHrs;

            // Update Total remaining hours
            attendance.TotalAccumulatedHours = TotalRemainingHours;

            // Update the attendance record in the database
            _context.Update(attendance);
            await _context.SaveChangesAsync();

            // Set a success message for the time-out operation
            TempData["SuccessMessage"] = "Successfully timed out for AM.";

            return RedirectToAction("AttendanceCheck");
        }

        // GET: Attendances/TimeInPm
        public IActionResult TimeInPm()
        {
            ViewData["OjtId"] = new SelectList(_context.Ojt, "OjtId", "FullName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TimeInPm(int ojtId, string password)
        {
            // Retrieve OJT record by ID
            var ojt = await _context.Ojt.FindAsync(ojtId);
            if (ojt == null)
            {
                TempData["ErrorMessage"] = "Invalid Student Id.";
                return RedirectToAction("AttendanceCheck");
            }

            // Check if email is confirmed using the EmailStatus enum
            if (ojt.EmailStatus != EmailStatus.Confirmed)
            {
                TempData["ErrorMessage"] = $"Student ID {ojt.OjtId} cannot time in. Please verify your email first.";
                return RedirectToAction("AttendanceCheck");
            }

            // Verify password using BCrypt
            if (!PasswordHelper.VerifyPassword(password, ojt.Password))
            {
                TempData["ErrorMessage"] = "Invalid password.";
                return RedirectToAction("AttendanceCheck");
            }

            // Retrieve the attendance record for the specified OJT on the current date
            var attendance = await _context.Attendance
                                           .Where(a => a.OjtId == ojtId && a.Date == DateTime.Now.Date)
                                           .FirstOrDefaultAsync();

            // Check if the attendance record exists for the given OJT
            if (attendance == null)
            {
                TempData["ErrorMessage"] = "No attendance record found for today.";
                return RedirectToAction("AttendanceCheck");
            }

            // Return if the Ojt already has time-out data.
            if (attendance.TimeInPM.HasValue)
            {
                TempData["ErrorMessage"] = "You have already timed in for PM today.";
                return RedirectToAction("AttendanceCheck");
            }
            // Set the current time as the TimeInPM
            attendance.TimeInPM = DateTime.Now;

            // Update the attendance record in the database
            _context.Update(attendance);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Successfully timed in for PM.";

            return RedirectToAction("AttendanceCheck");
        }

        // GET: Attendances/TimeInPm
        public IActionResult TimeOutPm()
        {
            ViewData["OjtId"] = new SelectList(_context.Ojt, "OjtId", "FullName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TimeOutPm(int ojtId, string password)
        {
            // Retrieve OJT record by ID
            var ojt = await _context.Ojt.FindAsync(ojtId);
            if (ojt == null)
            {
                TempData["ErrorMessage"] = "Invalid Student Id.";
                return RedirectToAction("AttendanceCheck");
            }

            // Check if email is confirmed using the EmailStatus enum
            if (ojt.EmailStatus != EmailStatus.Confirmed)
            {
                TempData["ErrorMessage"] = $"Student ID {ojt.OjtId} cannot time out. Please verify your email first.";
                return RedirectToAction("AttendanceCheck");
            }

            // Verify password using BCrypt
            if (!PasswordHelper.VerifyPassword(password, ojt.Password))
            {
                TempData["ErrorMessage"] = "Invalid password.";
                return RedirectToAction("AttendanceCheck");
            }

            // Retrieve attendance record for the specified OJT on the current date
            var attendance = await _context.Attendance
                                           .Include(a => a.Ojt) // include ojt
                                           .Where(a => a.OjtId == ojtId && a.Date == DateTime.Now.Date)
                                           .FirstOrDefaultAsync();

            // Check if attendance record exists for the given OJT
            if (attendance == null)
            {
                TempData["ErrorMessage"] = "No attendance record found for today.";
                return RedirectToAction("AttendanceCheck");
            }

            // Return if the Ojt already has time-out data.
            if (attendance.TimeOutPM.HasValue)
            {
                TempData["ErrorMessage"] = "You have already timed out for PM today.";
                return RedirectToAction("AttendanceCheck");
            }

            // Set timeout data
            attendance.TimeOutPM = DateTime.Now;

            double PmTotalHours = 0;
            if (attendance.TimeInPM != null && attendance.TimeOutPM != null)
            {
                // Calculate hours worked in PM session
                TimeSpan duration = (attendance.TimeOutPM.Value - attendance.TimeInPM.Value);
                PmTotalHours = duration.TotalHours;
            }

            // Ojt entity
            var Ojt = attendance.Ojt;

            double OjtRequiredHours = Ojt?.TotalAccumulatedHours ?? 0;
            double TotalAccumulatedHours = _attendanceService.GetAccumulatedHours(ojtId);
            double TotalRemainingHours = 0;

            // Get current Am shift total hours and the total for pm shift
            double AmTotalHrs = attendance.TotalHours ?? 0;
            int TotalHours = (int)AmTotalHrs + (int)PmTotalHours;

            TotalAccumulatedHours += (int)PmTotalHours;
            TotalRemainingHours = (OjtRequiredHours - TotalAccumulatedHours);

            attendance.TotalHours = TotalHours;

            //Total check if the student will not execced to 8 hours
            if (TotalHours > 8)
            {
                TempData["ErrorMessage"] = "Cannot exceed a total of 8 hours.";
                return RedirectToAction("AttendanceCheck");
            }


            // Update remaining hours
            attendance.TotalAccumulatedHours = TotalRemainingHours;

            // Update the attendance record in the database
            _context.Update(attendance);
            await _context.SaveChangesAsync();

            // Set a success message for the time-out operation
            TempData["SuccessMessage"] = "Successfully timed out for PM.";

            return RedirectToAction("AttendanceCheck");
        }

        // GET: Attendances/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewData["OjtId"] = new SelectList(_context.Ojt, "OjtId", "FullName");
            return View();
        }

        // POST: Attendances/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("AttendanceId,OjtId,Date,TimeInAM,TimeOutAM,TimeInPM,TimeOutPM,TotalHours,TotalAccumulatedHours")] Attendance attendance)
        {
            if (ModelState.IsValid)
            {
                _context.Add(attendance);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["OjtId"] = new SelectList(_context.Ojt, "OjtId", "FullName", attendance.OjtId);
            return View(attendance);
        }

        // GET: Attendances/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var attendance = await _context.Attendance.FindAsync(id);
            if (attendance == null)
            {
                return NotFound();
            }
            ViewData["OjtId"] = new SelectList(_context.Ojt, "OjtId", "FullName", attendance.OjtId);
            return View(attendance);
        }

        // POST: Attendances/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("AttendanceId,OjtId,Date,TimeInAM,TimeOutAM,TimeInPM,TimeOutPM,TotalHours,TotalAccumulatedHours")] Attendance attendance)
        {
            if (id != attendance.AttendanceId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(attendance);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AttendanceExists(attendance.AttendanceId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["OjtId"] = new SelectList(_context.Ojt, "OjtId", "FullName", attendance.OjtId);
            return View(attendance);
        }

        // GET: Attendances/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var attendance = await _context.Attendance
                .Include(a => a.Ojt)
                .FirstOrDefaultAsync(m => m.AttendanceId == id);
            if (attendance == null)
            {
                return NotFound();
            }

            return View(attendance);
        }

        // POST: Attendances/Delete/5
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var attendance = await _context.Attendance.FindAsync(id);
            if (attendance != null)
            {
                _context.Attendance.Remove(attendance);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        private bool AttendanceExists(int id)
        {
            return _context.Attendance.Any(e => e.AttendanceId == id);
        }
    }
}