using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.SqlServer.Server;
using OjtTimeSheetMonitoringSystem.Data;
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
        public async Task<IActionResult> Index(Attendance attendance)
        {
            var ojtTimeSheetMonitoringSystemContext = _context.Attendance.Include(a => a.Ojt);
                return View(await ojtTimeSheetMonitoringSystemContext.ToListAsync());
        }

        // GET: Attendances/Details/5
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


        // GET: Attendances/Display
        public async Task<IActionResult> Display()
        {
            var ojtTimeSheetMonitoringSystemContext = _context.Attendance.Include(a => a.Ojt);
            return View(await ojtTimeSheetMonitoringSystemContext.ToListAsync());
        }

        // GET: Attendances/TimeInAM
        public IActionResult TimeInAm()
        {
            ViewData["OjtId"] = new SelectList(_context.Ojt, "OjtId", "FullName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TimeInAm(int ojtId)
        {
            var ojt = await _context.Ojt.FindAsync(ojtId);
            if (ojt == null)
            {
                return RedirectToAction("AttendanceCheck");
            }

            // Return if the Ojt already has time-out data.
            var attendanceData = await _context.Attendance
                .Where(a => a.OjtId == ojtId && a.Date == DateTime.Now.Date)
                .FirstOrDefaultAsync();

            if (attendanceData != null && attendanceData.TimeInAM.HasValue)
            {
                return RedirectToAction("AttendanceCheck");
            }

            // Get total remaining and OJT requirement hours
            double TotalRemainingHours = _attendanceService.GetRemainingHours(ojtId);
            double OjtRequirementsHours = ojt.TotalAccumulatedHours ?? 0;
            if (TotalRemainingHours <= 0)
            {
                TotalRemainingHours = OjtRequirementsHours;
            }

            var attendance = new Attendance
            {
                Date = DateTime.Now.Date,
                TimeInAM = DateTime.Now,
                OjtId = ojtId,
                TotalHours = 0, // Initialize to 0 or empty,
                TotalAccumulatedHours = TotalRemainingHours,
            };

            _context.Add(attendance);
            await _context.SaveChangesAsync();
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
        public async Task<IActionResult> TimeOutAm(int ojtId)
        {
            var attendance = await _context.Attendance
                                           .Include(a => a.Ojt) // include ojt
                                           .Where(a => a.OjtId == ojtId && a.Date == DateTime.Now.Date)
                                           .FirstOrDefaultAsync();

            if (attendance == null)
            {
                return RedirectToAction("AttendanceCheck");
            }

            // Return if the Ojt already has time-out data.
            if (attendance.TimeOutAM.HasValue)
            {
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

            double OjtRequiredHours = Ojt?.TotalAccumulatedHours ?? 0;
            double TotalAccumulatedHours = _attendanceService.GetAccumulatedHours(ojtId);
            double TotalRemainingHours = 0;

            int TotalHrs = (int)TotalAmHours;

            TotalAccumulatedHours += TotalHrs;
            TotalRemainingHours = (OjtRequiredHours - TotalAccumulatedHours);

            attendance.TotalHours = TotalHrs;

            // Update Total remaining hours
            attendance.TotalAccumulatedHours = TotalRemainingHours;

            _context.Update(attendance);
            await _context.SaveChangesAsync();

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
        public async Task<IActionResult> TimeInPm(int ojtId)
        {
            var attendance = await _context.Attendance
                                           .Where(a => a.OjtId == ojtId && a.Date == DateTime.Now.Date)
                                           .FirstOrDefaultAsync();

            if (attendance == null)
            {
                return RedirectToAction("AttendanceCheck");
            }

            // Return if the Ojt already AttendanceCheck time-out data.
            if (attendance.TimeInPM.HasValue)
            {
                return RedirectToAction("AttendanceCheck");
            }

            attendance.TimeInPM = DateTime.Now;

            _context.Update(attendance);
            await _context.SaveChangesAsync();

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
        public async Task<IActionResult> TimeOutPm(int ojtId)
        {
            var attendance = await _context.Attendance
                                           .Include(a => a.Ojt) // include ojt
                                           .Where(a => a.OjtId == ojtId && a.Date == DateTime.Now.Date)
                                           .FirstOrDefaultAsync();

            if (attendance == null)
            {
                return RedirectToAction("AttendanceCheck");
            }

            // Return if the Ojt already has time-out data.
            if (attendance.TimeOutPM.HasValue)
            {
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

            // Update remaining hours
            attendance.TotalAccumulatedHours = TotalRemainingHours;

            _context.Update(attendance);
            await _context.SaveChangesAsync();

            return RedirectToAction("AttendanceCheck");
        }
        
        // GET: Attendances/Create
        public IActionResult Create()
        {
            ViewData["OjtId"] = new SelectList(_context.Ojt, "OjtId", "FullName");
            return View();
        }

        // POST: Attendances/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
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

        private bool AttendanceExists(int id)
        {
            return _context.Attendance.Any(e => e.AttendanceId == id);
        }
    }
}
