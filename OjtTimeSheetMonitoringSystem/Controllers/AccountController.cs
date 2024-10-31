using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OjtTimeSheetMonitoringSystem.Data;
using OjtTimeSheetMonitoringSystem.Helpers;
using OjtTimeSheetMonitoringSystem.ViewModels;
using System.Security.Claims;

namespace OjtTimeSheetMonitoringSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly OjtTimeSheetMonitoringSystemContext _context;

        public AccountController(OjtTimeSheetMonitoringSystemContext context)
        {
            _context = context;
        }
        // GET: /Account/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model) // Use a unified LoginViewModel
        {
            if (ModelState.IsValid)
            {
                // Check if user is OJT by email
                var ojt = await _context.Ojt.FirstOrDefaultAsync(o => o.EmailAddress == model.Email);
                if (ojt != null)
                {
                    // Verify OJT password
                    if (PasswordHelper.VerifyPassword(model.Password, ojt.Password)) // Assuming you have a method to verify password
                    {
                        var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, ojt.FullName),
                        new Claim(ClaimTypes.NameIdentifier, ojt.EmailAddress), // Using email instead of OjtId
                        new Claim(ClaimTypes.Role, "Ojt")
                    };
                        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                        // Store OJT full name in session
                        HttpContext.Session.SetString("OjtName", ojt.FullName);S
                        return RedirectToAction("Ojt", "Dashboard"); // Redirect to OJT dashboard
                    }
                }

                // Check if user is Admin by email
                var admin = await _context.Admin.FirstOrDefaultAsync(a => a.EmailAddress == model.Email);
                if (admin != null)
                {
                    // Verify Admin password
                    if (PasswordHelper.VerifyPassword(model.Password, admin.Password)) // Assuming you have a method to verify password
                    {
                        var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, admin.FullName),
                        new Claim(ClaimTypes.NameIdentifier, admin.EmailAddress),
                        new Claim(ClaimTypes.Role, "Admin")
                    };
                        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                        // Store Admin full name in session
                        HttpContext.Session.SetString("AdminName", admin.FullName);

                        return RedirectToAction("Admin", "Dashboard"); // Redirect to Admin dashboard
                    }
                }

                ModelState.AddModelError("", "Invalid login attempt.");
            }
            return View(model);
        }

    }
}
