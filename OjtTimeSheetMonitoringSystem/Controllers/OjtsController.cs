using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OjtTimeSheetMonitoringSystem.Data;
using OjtTimeSheetMonitoringSystem.Models;
using OjtTimeSheetMonitoringSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;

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


        // GET: Ojts/Login
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(OjtLoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Query the Ojt table to find a record matching the entered OjtId
                var ojt = await _context.Ojt
                    .Include(o => o.UserRole) // Ensure the UserRole is included, if applicable
                    .FirstOrDefaultAsync(o => o.OjtId == model.OjtId);

                if (ojt != null)
                {
                    // Set up claims for the authenticated OJT user
                    var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, ojt.OjtId.ToString()), // Add OjtId as a claim
                new Claim(ClaimTypes.Name, ojt.FullName),
                new Claim(ClaimTypes.Role, "Ojt") // Hardcode "Ojt" or use ojt.UserRole.UserRoleName if it contains "Ojt"
            };

                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                    // Sign in the user with claims-based authentication
                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                    // Optionally set session variables if needed
                    HttpContext.Session.SetString("OjtLoggedIn", "true");
                    HttpContext.Session.SetInt32("OjtId", ojt.OjtId);
                    HttpContext.Session.SetString("OjtName", ojt.FullName);
                    return RedirectToAction("Ojt", "Dashboard");
                }
                else
                {
                    ModelState.AddModelError("", "Invalid login attempt.");
                }
            }
            return View(model);
        }


        // GET: Ojt/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); // Clears all session data
            return RedirectToAction("Index", "Home");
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
            return View();
        }

        // POST: Ojts/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("OjtId,FullName,Address,ContactNo,EmailAddress,SchoolId,TimeInAM,TimeOutAM,TimeInPM,TimeOutPM,TotalHours,TotalAccumulatedHours")] Ojt ojt)
        {
            if (!ModelState.IsValid)
            {
                // Set a default UserRoleId for Ojt
                ojt.UserRoleId = 2; // Replace with the actual ID for the "Ojt" role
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
            ViewData["SchoolId"] = new SelectList(_context.School, "SchoolId", "SchoolName", ojt.SchoolId);
            return View(ojt);
        }

        // POST: Ojts/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("OjtId,FullName,Address,ContactNo,EmailAddress,SchoolId,TimeInAM,TimeOutAM,TimeInPM,TimeOutPM,TotalHours,TotalAccumulatedHours")] Ojt ojt)
        {
            if (id != ojt.OjtId)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                try
                {
                    // Retrieve the existing Ojt record to get the UserRoleId
                    var existingOjt = await _context.Ojt.AsNoTracking().FirstOrDefaultAsync(o => o.OjtId == id);
                    if (existingOjt == null)
                    {
                        return NotFound();
                    }

                    // Preserve the existing UserRoleId
                    ojt.UserRoleId = existingOjt.UserRoleId;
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
        [Authorize(Roles = "Admin")]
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
        [Authorize(Roles = "Admin")]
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
