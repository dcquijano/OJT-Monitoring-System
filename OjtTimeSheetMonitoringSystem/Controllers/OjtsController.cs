using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OjtTimeSheetMonitoringSystem.Data;
using OjtTimeSheetMonitoringSystem.Helpers;
using OjtTimeSheetMonitoringSystem.Models;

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
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            var ojtTimeSheetMonitoringSystemContext = _context.Ojt.Include(o => o.School).Include(o => o.UserRole);
            return View(await ojtTimeSheetMonitoringSystemContext.ToListAsync());
        }

        // GET: Ojts/Details/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ojt = await _context.Ojt
                .Include(o => o.School)
                .Include(o => o.UserRole)
                .FirstOrDefaultAsync(m => m.OjtId == id);
            if (ojt == null)
            {
                return NotFound();
            }

            return View(ojt);
        }

        // GET: Ojts/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewData["SchoolId"] = new SelectList(_context.School, "SchoolId", "SchoolName");
            ViewData["UserRoleId"] = new SelectList(_context.UserRole, "UserRoleId", "UserRoleName");
            return View();
        }

        // POST: Ojts/Create
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("OjtId,FullName,Address,ContactNo,EmailAddress,Password,SchoolId,TimeInAM,TimeOutAM,TimeInPM,TimeOutPM,TotalHours,TotalAccumulatedHours,UserRoleId")] Ojt ojt)
        {
            // Set a default UserRoleId for Ojt
            ojt.UserRoleId = 2; // Replace with the actual ID for the "Ojt" role

            // Check if total hours exceed 8 hours
            if (ojt.TotalHours > 8)
            {
                // Add an error to the ModelState
                ModelState.AddModelError("TotalHours", "Total hours cannot exceed 8 hours.");
                ViewData["SchoolId"] = new SelectList(_context.School, "SchoolId", "SchoolName", ojt.SchoolId);
                ViewData["UserRoleId"] = new SelectList(_context.UserRole, "UserRoleId", "UserRoleName", ojt.UserRoleId);
                return View(ojt); // Return to the view with the ModelState error
            }


            // Hash the password before saving to the database

            ojt.Password = PasswordHelper.HashPassword(ojt.Password);
            _context.Add(ojt);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        // GET: Ojts/Edit/5
        [Authorize(Roles = "Admin")]    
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

            ViewData["SchoolId"] = new SelectList(_context.School, "SchoolId", "SchoolName", ojt.SchoolId); // Adjusted to use SchoolName
            ViewData["UserRoleId"] = new SelectList(_context.UserRole, "UserRoleId", "UserRoleName", ojt.UserRoleId); // Added UserRoleId
            return View(ojt);
        }

        // POST: Ojts/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        // POST: Ojts/Edit/5
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("OjtId,FullName,Address,ContactNo,EmailAddress,Password,SchoolId,TimeInAM,TimeOutAM,TimeInPM,TimeOutPM,TotalHours,TotalAccumulatedHours,UserRoleId")] Ojt ojt)
        {
            if (id != ojt.OjtId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Retrieve the existing Ojt record to preserve UserRoleId and Password if needed
                    var existingOjt = await _context.Ojt.AsNoTracking().FirstOrDefaultAsync(o => o.OjtId == id);
                    if (existingOjt == null)
                    {
                        return NotFound();
                    }

                    // Preserve the existing UserRoleId
                    ojt.UserRoleId = existingOjt.UserRoleId;

                    // Check if the password field has been modified
                    if (!string.IsNullOrEmpty(ojt.Password))
                    {
                        // Hash the password before saving to the database
                        ojt.Password = PasswordHelper.HashPassword(ojt.Password);
                    }
                    else
                    {
                        // If the password field is empty, retain the existing password
                        ojt.Password = existingOjt.Password;
                    }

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

            // If we get here, something failed; redisplay the form
            ViewData["SchoolId"] = new SelectList(_context.School, "SchoolId", "SchoolName", ojt.SchoolId);
            ViewData["UserRoleId"] = new SelectList(_context.UserRole, "UserRoleId", "UserRoleName", ojt.UserRoleId);
            return View(ojt);
        }



        // GET: Ojts/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ojt = await _context.Ojt
                .Include(o => o.School)
                .Include(o => o.UserRole)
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

        [Authorize(Roles = "Admin")]
        private bool OjtExists(int id)
        {
            return _context.Ojt.Any(e => e.OjtId == id);
        }
    }
}
