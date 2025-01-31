using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OjtTimeSheetMonitoringSystem.Data;
using OjtTimeSheetMonitoringSystem.Helpers;
using OjtTimeSheetMonitoringSystem.ViewModels;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Identity.UI.Services;
using OjtTimeSheetMonitoringSystem.Models;

namespace OjtTimeSheetMonitoringSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly OjtTimeSheetMonitoringSystemContext _context;
        private readonly ILogger<AccountController> _logger;
        private readonly OjtTimeSheetMonitoringSystem.Services.IEmailSender _emailSender;
        public AccountController(OjtTimeSheetMonitoringSystemContext context, Services.IEmailSender emailSender, ILogger<AccountController> logger)
        {
            _context = context;
            _logger = logger;
            _emailSender = emailSender;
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
                    if (PasswordHelper.VerifyPasswordForOjt(model.Password, ojt.Password)) // Use BCrypt verification for Ojt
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
                        HttpContext.Session.SetString("OjtName", ojt.FullName);
                        return RedirectToAction("Ojt", "Dashboard"); // Redirect to OJT dashboard
                    }
                }

                // Check if user is Admin by email
                var admin = await _context.Admin.FirstOrDefaultAsync(a => a.EmailAddress == model.Email);
                if (admin != null)
                {
                    // Verify Admin password
                    if (PasswordHelper.VerifyPasswordForAdmin(model.Password, admin.Password)) // Use PasswordHasher verification for Admin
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










        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _context.Admin.FirstOrDefaultAsync(a => a.EmailAddress == model.Email)
                          ?? (dynamic)await _context.Ojt.FirstOrDefaultAsync(o => o.EmailAddress == model.Email);

                if (user == null)
                {
                    return RedirectToAction("ForgotPasswordConfirmation");
                }

                var code = Guid.NewGuid().ToString("N").Substring(0, 6);
                var emailVerification = new EmailVerification
                {
                    VerificationCode = code,
                    DateGenerated = DateTime.UtcNow,
                    Email = user.EmailAddress,
                    AdminId = user is Admin ? user.AdminId : (int?)null,
                    OjtId = user is Ojt ? user.OjtId : (int?)null
                };

                _context.EmailVerifications.Add(emailVerification);
                await _context.SaveChangesAsync();

                var emailBody = $"Your verification code is {code}.";
                await _emailSender.SendEmailAsync(user.EmailAddress, "Reset Your Password", emailBody);
                return RedirectToAction("ForgotPasswordConfirmation");
            }

            return View(model);
        }

        public IActionResult ForgotPasswordConfirmation()
        {
            return View();
        }





        public IActionResult ResetPassword()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var emailVerification = await _context.EmailVerifications
                    .FirstOrDefaultAsync(e => e.VerificationCode == model.Code);

                if (emailVerification == null || emailVerification.DateGenerated.AddHours(1) < DateTime.UtcNow)
                {
                    ModelState.AddModelError("", "Invalid or expired verification code.");
                    return View(model);
                }

                // Check for Admin first
                var admin = await _context.Admin.FirstOrDefaultAsync(a => a.EmailAddress == emailVerification.Email);
                if (admin != null)
                {
                    // Update Admin password
                    admin.Password = PasswordHelper.HashPasswordForAdmin(model.NewPassword); // Use PasswordHelper for Admin
                    _context.Update(admin);
                    await _context.SaveChangesAsync();
                }
                else
                {
                    // Check for Ojt user if Admin is not found
                    var ojt = await _context.Ojt.FirstOrDefaultAsync(o => o.EmailAddress == emailVerification.Email);
                    if (ojt != null)
                    {
                        // Update Ojt password
                        ojt.Password = PasswordHelper.HashPasswordForOjt(model.NewPassword); // Use BCrypt for Ojt
                        _context.Update(ojt);
                        await _context.SaveChangesAsync();
                    }
                    else
                    {
                        ModelState.AddModelError("", "User not found.");
                        return View(model);
                    }
                }

                // Remove the verification record
                _context.EmailVerifications.Remove(emailVerification);
                await _context.SaveChangesAsync();

                // Set success message
                TempData["SuccessMessage"] = "Your password has been successfully reset. Please log in with your new password.";
                return RedirectToAction("Login");
            }

            return View(model);
        }









    }
}
