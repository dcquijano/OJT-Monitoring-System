using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OjtTimeSheetMonitoringSystem.Data;
using OjtTimeSheetMonitoringSystem.Models;
using OjtTimeSheetMonitoringSystem.ViewModels;

namespace OjtTimeSheetMonitoringSystem.Controllers
{
    public class OjtsController : Controller
    {
        private readonly OjtTimeSheetMonitoringSystemContext _context;

        public OjtsController(OjtTimeSheetMonitoringSystemContext context)
        {
            _context = context;
        }

        // GET: Ojts
        public async Task<IActionResult> Index()
        {
            var ojtTimeSheetMonitoringSystemContext = _context.Ojt.Include(o => o.School);
            return View(await ojtTimeSheetMonitoringSystemContext.ToListAsync());
        }


        // GET: Ojts/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: Ojts/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(OjtLoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Query the Ojt table to find a record matching the entered OjtId
                var ojt = await _context.Ojt
                    .FirstOrDefaultAsync(o => o.OjtId == model.OjtId);

                if (ojt != null)
                {
                    // Set session variables to mark the user as logged in
                    HttpContext.Session.SetString("OjtLoggedIn", "true");
                    HttpContext.Session.SetInt32("OjtId", ojt.OjtId);

                    // Redirect to the OJT Dashboard or another page for OJT users
                    return RedirectToAction("Ojt", "Dashboard");
                }
                else
                {
                    // If no matching OJT found, display an error message
                    ModelState.AddModelError("", "Invalid login attempt.");
                }
            }
            return View(model);
        }

        // GET: Ojt/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); // Clears all session data
            return RedirectToAction("Login", "Ojt");
        }




        // GET: Ojts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ojt = await _context.Ojt
                .Include(o => o.School)
                .FirstOrDefaultAsync(m => m.OjtId == id);
            if (ojt == null)
            {
                return NotFound();
            }

            return View(ojt);
        }

        // GET: Ojts/Create
        public IActionResult Create()
        {
            ViewData["SchoolId"] = new SelectList(_context.School, "SchoolId", "SchoolName");
            return View();
        }

        // POST: Ojts/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("OjtId,FullName,Address,ContactNo,EmailAddress,SchoolId,TimeInAM,TimeOutAM,TimeInPM,TimeOutPM,TotalHours,TotalAccumulatedHours")] Ojt ojt)
        {
            if (ModelState.IsValid)
            {
                // Check if total hours exceed 8 hours
                if (ojt.TotalHours > 8)
                {
                    // Add an error to the ModelState
                    ModelState.AddModelError("TotalHours", "Total hours cannot exceed 8 hours.");
                    ViewData["SchoolId"] = new SelectList(_context.School, "SchoolId", "SchoolName", ojt.SchoolId);
                    return View(ojt); // Return to the view with the ModelState error
                }

                _context.Add(ojt);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["SchoolId"] = new SelectList(_context.School, "SchoolId", "SchoolName", ojt.SchoolId);
            return View(ojt);
        }

        // GET: Ojts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ojt = await _context.Ojt.FindAsync(id);
            if (ojt == null)
            {
                return NotFound();
            }
            ViewData["SchoolId"] = new SelectList(_context.School, "SchoolId", "SchoolName", ojt.SchoolId);
            return View(ojt);
        }

        // POST: Ojts/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("OjtId,FullName,Address,ContactNo,EmailAddress,SchoolId,TimeInAM,TimeOutAM,TimeInPM,TimeOutPM,TotalHours,TotalAccumulatedHours")] Ojt ojt)
        {
            if (id != ojt.OjtId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ojt);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OjtExists(ojt.OjtId))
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
            ViewData["SchoolId"] = new SelectList(_context.School, "SchoolId", "SchoolName", ojt.SchoolId);
            return View(ojt);
        }

        // GET: Ojts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ojt = await _context.Ojt
                .Include(o => o.School)
                .FirstOrDefaultAsync(m => m.OjtId == id);
            if (ojt == null)
            {
                return NotFound();
            }

            return View(ojt);
        }

        // POST: Ojts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ojt = await _context.Ojt.FindAsync(id);
            if (ojt != null)
            {
                _context.Ojt.Remove(ojt);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OjtExists(int id)
        {
            return _context.Ojt.Any(e => e.OjtId == id);
        }
    }
}
