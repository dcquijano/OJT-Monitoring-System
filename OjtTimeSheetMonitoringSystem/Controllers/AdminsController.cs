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
using OjtTimeSheetMonitoringSystem.Helpers;
using Microsoft.CodeAnalysis.Scripting;
using BCrypt.Net;


namespace OjtTimeSheetMonitoringSystem.Controllers
{
   
    public class AdminsController : Controller
    {
        private readonly OjtTimeSheetMonitoringSystemContext _context;

        public AdminsController(OjtTimeSheetMonitoringSystemContext context)
        {
            _context = context;
        }


        [Authorize(Roles = "Admin")]
        // GET: Admins
        public async Task<IActionResult> Index()
        {
            var ojtTimeSheetMonitoringSystemContext = _context.Admin.Include(a => a.UserRole);
            return View(await ojtTimeSheetMonitoringSystemContext.ToListAsync());
        }

        public IActionResult Login()
        {
            return View();
        }


     

            [HttpPost]
                [ValidateAntiForgeryToken]
                public async Task<IActionResult> Login(AdminLoginViewModel model)
                {
                    if (ModelState.IsValid)
                    {
                        // Retrieve the admin record by email
                        var admin = await _context.Admin
                                                  .Include(a => a.UserRole) // Ensure the UserRole is included
                                                  .FirstOrDefaultAsync(m => m.EmailAddress == model.Email);

                        // Check if admin record is found
                        if (admin != null)
                        {
                   

                    // Verify password and handle possible exceptions
                    try
                    {
                                if (PasswordHelper.VerifyPassword(model.Password, admin.Password))
                                {
                                    // Set up claims for the authenticated admin user
                                    var claims = new List<Claim>
                                {
                                    new Claim(ClaimTypes.Name, admin.FullName),
                                    new Claim(ClaimTypes.Role, "Admin") // Hardcode "Admin" or use admin.UserRole.UserRoleName if it contains "Admin"
                                };

                                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                                    // Sign in the user with claims-based authentication
                                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                                    // Optionally set session variables if needed
                                    HttpContext.Session.SetString("AdminLoggedIn", "true");
                                    HttpContext.Session.SetInt32("AdminId", admin.AdminId);
                                    HttpContext.Session.SetString("AdminName", admin.FullName);

                                    return RedirectToAction("Admin", "Dashboard");
                                }
                            }
                            catch (SaltParseException ex)
                            {
                                // Log the error message (if necessary)
                                Console.WriteLine($"Error verifying password: {ex.Message}");
                            }
                        }

                        // If we reach here, login failed
                        ModelState.AddModelError("", "Invalid login attempt.");
                    }
                    return View(model);
                }







    // GET: Admin/Logout
    public IActionResult Logout()
        {
            HttpContext.Session.Clear(); // Clears all session data
            return RedirectToAction("Index", "Home");
        }

        // GET: Admins/Details/5
        [Authorize(Roles = "Admin")]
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
        //[Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewData["UserRoleId"] = new SelectList(_context.UserRole, "UserRoleId", "UserRoleName");
            return View();
        }

        // POST: Admins/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("AdminId,FullName,EmailAddress,Password,UserRoleId")] Admin admin)
        {
            if (ModelState.IsValid)
            {
                // Use the helper to hash the password
                admin.Password = PasswordHelper.HashPassword(admin.Password);
                _context.Add(admin);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Create));
            }
            ViewData["UserRoleId"] = new SelectList(_context.UserRole, "UserRoleId", "UserRoleName", admin.UserRoleId);
            return View(admin);
        }

        // GET: Admins/Edit/5
        [Authorize(Roles = "Admin")]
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
            ViewData["UserRoleId"] = new SelectList(_context.UserRole, "UserRoleId", "UserRoleName", admin.UserRoleId);
            return View(admin);
        }

        // POST: Admins/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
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
                    // Fetch the existing admin record from the database
                    var existingAdmin = await _context.Admin.AsNoTracking().FirstOrDefaultAsync(a => a.AdminId == id);

                    if (existingAdmin == null)
                    {
                        return NotFound();
                    }

                    // Check if the password has been modified
                    if (!string.IsNullOrEmpty(admin.Password) && admin.Password != existingAdmin.Password)
                    {
                        // Hash the password if it was updated
                        admin.Password = PasswordHelper.HashPassword(admin.Password);
                    }
                    else
                    {
                        // If password wasn't changed, retain the existing hashed password
                        admin.Password = existingAdmin.Password;
                    }

                    // Update the other fields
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

            ViewData["UserRoleId"] = new SelectList(_context.UserRole, "UserRoleId", "UserRoleName", admin.UserRoleId);
            return View(admin);
        }

        // GET: Admins/Delete/5
        [Authorize(Roles = "Admin")]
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
        [Authorize(Roles = "Admin")]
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
        [Authorize(Roles = "Admin")]
        private bool AdminExists(int id)
        {
            return _context.Admin.Any(e => e.AdminId == id);
        }
    }
}
