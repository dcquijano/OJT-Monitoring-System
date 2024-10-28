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
    public class AdminsController : Controller
    {
        private readonly OjtTimeSheetMonitoringSystemContext _context;

        public AdminsController(OjtTimeSheetMonitoringSystemContext context)
        {
            _context = context;
        }
        // GET: Admin/Login
        public IActionResult Login()
        {
            return View();
        }
        // POST: Admin/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var admin = await _context.Admin
                                          .FirstOrDefaultAsync(m => m.EmailAddress == model.Email && m.Password == model.Password); // Insecure; use hashed passwords in production!

                if (admin != null)
                {
                    // Implement your session or authentication logic here
                    // For example, using ASP.NET Core Identity or similar
                    // Set session variable
                    HttpContext.Session.SetString("AdminLoggedIn", "true");
                    HttpContext.Session.SetInt32("AdminId", admin.AdminId);
                    return RedirectToAction("Admin", "Dashboard"); // Redirect to the home page or dashboard
                }
                else
                {
                    ModelState.AddModelError("", "Invalid login attempt.");
                }
            }
            return View(model);
        }


        // GET: Admin/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); // Clears all session data
            return RedirectToAction("Login", "Admin");
        }

        // GET: Admins
        public async Task<IActionResult> Index()
        {
            var ojtTimeSheetMonitoringSystemContext = _context.Admin.Include(a => a.UserRole);
            return View(await ojtTimeSheetMonitoringSystemContext.ToListAsync());
        }

        // GET: Admins/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var admin = await _context.Admin
                .Include(a => a.UserRole)
                .FirstOrDefaultAsync(m => m.AdminId == id);
            if (admin == null)
            {
                return NotFound();
            }

            return View(admin);
        }

        // GET: Admins/Create
        public IActionResult Create()
        {
            ViewData["UserRoleId"] = new SelectList(_context.Set<UserRole>(), "UserRoleId", "UserRoleName");
            return View();
        }

        // POST: Admins/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("AdminId,FullName,EmailAddress,Password,UserRoleId")] Admin admin)
        {
            if (ModelState.IsValid)
            {
                _context.Add(admin);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["UserRoleId"] = new SelectList(_context.Set<UserRole>(), "UserRoleId", "UserRoleName", admin.UserRoleId);
            return View(admin);
        }

        // GET: Admins/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var admin = await _context.Admin.FindAsync(id);
            if (admin == null)
            {
                return NotFound();
            }
            ViewData["UserRoleId"] = new SelectList(_context.Set<UserRole>(), "UserRoleId", "UserRoleName", admin.UserRoleId);
            return View(admin);
        }

        // POST: Admins/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("AdminId,FullName,EmailAddress,Password,UserRoleId")] Admin admin)
        {
            if (id != admin.AdminId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(admin);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AdminExists(admin.AdminId))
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
            ViewData["UserRoleId"] = new SelectList(_context.Set<UserRole>(), "UserRoleId", "UserRoleName", admin.UserRoleId);
            return View(admin);
        }

        // GET: Admins/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var admin = await _context.Admin
                .Include(a => a.UserRole)
                .FirstOrDefaultAsync(m => m.AdminId == id);
            if (admin == null)
            {
                return NotFound();
            }

            return View(admin);
        }

        // POST: Admins/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var admin = await _context.Admin.FindAsync(id);
            if (admin != null)
            {
                _context.Admin.Remove(admin);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AdminExists(int id)
        {
            return _context.Admin.Any(e => e.AdminId == id);
        }
    }
}
