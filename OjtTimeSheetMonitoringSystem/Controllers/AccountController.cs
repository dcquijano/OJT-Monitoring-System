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
using OjtTimeSheetMonitoringSystem.Services; // Add missing namespace reference

namespace OjtTimeSheetMonitoringSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly OjtTimeSheetMonitoringSystemContext _context;
        private readonly ILogger<AccountController> _logger;
        private readonly OjtTimeSheetMonitoringSystem.Services.IEmailSender _emailSender;
        private readonly EmailHelper _emailHelper;
        public AccountController(OjtTimeSheetMonitoringSystemContext context, Services.IEmailSender emailSender, ILogger<AccountController> logger, EmailHelper emailHelper)
        {
            _context = context;
            _logger = logger;
            _emailSender = emailSender;
            _emailHelper = emailHelper;
        }


        public async Task<IActionResult> SendTestEmail()
        {
            await _emailHelper.SendEmailAsync("recipient@example.com", "Test Email", "<h1>Hello, this is a test email!</h1>");
            return Content("Email Sent!");
        }

        // GET: /Account/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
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
                        // Check if OJT's email is confirmed using the EmailStatus enum
                        if (ojt.EmailStatus == EmailStatus.NotConfirmed)
                        {
                            ModelState.AddModelError("", "Please verify your email before logging in.");
                            return View(model);
                        }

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





        //Clear Session Logout
        public async Task<IActionResult> Logout()
        {
            // Clear the session data
            HttpContext.Session.Clear();

            // Sign the user out (clear the authentication cookie)
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            // Redirect to the Login page or any other page after logout
            return RedirectToAction("Login", "Account");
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
                // Attempt to find the user by their email address
                var user = await _context.Admin.FirstOrDefaultAsync(a => a.EmailAddress == model.Email)
                             ?? (object)await _context.Ojt.FirstOrDefaultAsync(o => o.EmailAddress == model.Email);

                // If no user is found, redirect to the confirmation page
                if (user == null)
                {
                    // You might want to add some logging here if you want to track the case where no user was found
                    Console.WriteLine($"No user found with the email address: {model.Email}");
                    return RedirectToAction("ForgotPasswordConfirmation");
                }

                // Generate a verification code (you can replace this with a stronger random generator if needed)
                var code = new Random().Next(100000, 999999).ToString(); // Using a 6-digit random code

                // Create an email verification object to store the code and related details
                var emailVerification = new EmailVerification
                {
                    VerificationCode = code,
                    DateGenerated = DateTime.UtcNow,
                    Email = user is Admin ? ((Admin)user).EmailAddress : ((Ojt)user).EmailAddress,
                    AdminId = user is Admin ? ((Admin)user).AdminId : (int?)null,
                    OjtId = user is Ojt ? ((Ojt)user).OjtId : (int?)null
                };

                // Add the verification record to the database
                _context.EmailVerifications.Add(emailVerification);
                await _context.SaveChangesAsync();

                // Prepare the email body and send the email
                var emailBody = $"Your verification code is {code}.";
                await _emailSender.SendEmailAsync(user is Admin ? ((Admin)user).EmailAddress : ((Ojt)user).EmailAddress, "Reset Your Password", emailBody);

                // Redirect the user to the confirmation page after the email has been sent
                return RedirectToAction("ForgotPasswordConfirmation");
            }

            // If the model state is not valid, return the view with validation errors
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

                var user = await _context.Admin.FirstOrDefaultAsync(a => a.EmailAddress == emailVerification.Email)
                          ?? (dynamic)await _context.Ojt.FirstOrDefaultAsync(o => o.EmailAddress == emailVerification.Email);

                if (user == null)
                {
                    ModelState.AddModelError("", "User not found.");
                    return View(model);
                }

                // Update the user's password
                user.Password = PasswordHelper.HashPassword(model.NewPassword); // Ensure PasswordHelper.HashPassword() exists
                _context.Update(user);
                await _context.SaveChangesAsync();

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
