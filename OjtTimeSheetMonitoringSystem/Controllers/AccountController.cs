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
                var emailBody = $"<!DOCTYPE html>\r\n<html>\r\n<head>\r\n  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\">\r\n  <meta http-equiv=\"Content-Type\" content=\"text/html; charset=UTF-8\">\r\n  <title>Email Verification</title>\r\n  <style>\r\n    @media only screen and (max-width: 620px) {{\r\n      table.body h1 {{\r\n        font-size: 28px !important;\r\n        margin-bottom: 10px !important;\r\n      }}\r\n      table.body .wrapper {{\r\n        padding: 32px !important;\r\n      }}\r\n      table.body .content {{\r\n        padding: 0 !important;\r\n      }}\r\n      table.body .container {{\r\n        padding: 0 !important;\r\n        width: 100% !important;\r\n      }}\r\n    }}\r\n    /* Base styles */\r\n    body {{\r\n      background-color: #f6f6f6;\r\n      font-family: sans-serif;\r\n      -webkit-font-smoothing: antialiased;\r\n      font-size: 14px;\r\n      line-height: 1.4;\r\n      margin: 0;\r\n      padding: 0;\r\n      -ms-text-size-adjust: 100%;\r\n      -webkit-text-size-adjust: 100%;\r\n    }}\r\n    .ExternalClass {{\r\n      width: 100%;\r\n    }}\r\n    .ExternalClass,\r\n    .ExternalClass p,\r\n    .ExternalClass span,\r\n    .ExternalClass font,\r\n    .ExternalClass td,\r\n    .ExternalClass div {{\r\n      line-height: 100%;\r\n    }}\r\n    table {{\r\n      border-collapse: separate;\r\n      mso-table-lspace: 0pt;\r\n      mso-table-rspace: 0pt;\r\n      width: 100%;\r\n    }}\r\n    table td {{\r\n      font-family: sans-serif;\r\n      font-size: 14px;\r\n      vertical-align: top;\r\n    }}\r\n    .body {{\r\n      background-color: #f6f6f6;\r\n      width: 100%;\r\n    }}\r\n    .container {{\r\n      display: block;\r\n      margin: 0 auto !important;\r\n      max-width: 580px;\r\n      padding: 10px;\r\n      width: 580px;\r\n    }}\r\n    .content {{\r\n      box-sizing: border-box;\r\n      display: block;\r\n      margin: 0 auto;\r\n      max-width: 580px;\r\n      padding: 10px;\r\n    }}\r\n    .main {{\r\n      background: #ffffff;\r\n      border-radius: 3px;\r\n      width: 100%;\r\n    }}\r\n    .wrapper {{\r\n      box-sizing: border-box;\r\n      padding: 20px;\r\n    }}\r\n    .content-block {{\r\n      padding-bottom: 10px;\r\n      padding-top: 10px;\r\n    }}\r\n    h1, h2, h3, h4 {{\r\n      color: #000000;\r\n      font-family: sans-serif;\r\n      font-weight: 400;\r\n      line-height: 1.4;\r\n      margin: 0 0 30px;\r\n    }}\r\n    h1 {{\r\n      font-size: 35px;\r\n      font-weight: 300;\r\n      text-align: center;\r\n    }}\r\n    p, ul, ol {{\r\n      font-family: sans-serif;\r\n      font-size: 14px;\r\n      font-weight: normal;\r\n      margin: 0 0 15px;\r\n    }}\r\n    .btn {{\r\n      box-sizing: border-box;\r\n      width: 100%;\r\n    }}\r\n    .btn > tbody > tr > td {{\r\n      padding-bottom: 15px;\r\n    }}\r\n    .btn table {{\r\n      width: auto;\r\n    }}\r\n    .btn table td {{\r\n      background-color: #ffffff;\r\n      border-radius: 5px;\r\n      text-align: center;\r\n    }}\r\n    .btn a {{\r\n      background-color: #3498db;\r\n      border: solid 1px #3498db;\r\n      border-radius: 5px;\r\n      box-sizing: border-box;\r\n      color: #ffffff;\r\n      cursor: pointer;\r\n      display: inline-block;\r\n      font-size: 14px;\r\n      font-weight: bold;\r\n      margin: 0;\r\n      padding: 12px 25px;\r\n      text-decoration: none;\r\n    }}\r\n    .code-box {{\r\n      background-color: #f8f8f8;\r\n      border: 1px solid #e0e0e0;\r\n      border-radius: 5px;\r\n      font-family: monospace;\r\n      font-size: 24px;\r\n      font-weight: bold;\r\n      letter-spacing: 5px;\r\n      margin: 20px 0;\r\n      padding: 15px;\r\n      text-align: center;\r\n    }}\r\n    .footer {{\r\n      clear: both;\r\n      margin-top: 10px;\r\n      text-align: center;\r\n      width: 100%;\r\n    }}\r\n    .footer td, .footer p, .footer a {{\r\n      color: #999999;\r\n      font-size: 12px;\r\n      text-align: center;\r\n    }}\r\n    .header {{\r\n      background-color: #4263eb;\r\n      color: white;\r\n      padding: 20px;\r\n      text-align: center;\r\n      border-top-left-radius: 3px;\r\n      border-top-right-radius: 3px;\r\n    }}\r\n  </style>\r\n</head>\r\n<body>\r\n  <table role=\"presentation\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"body\">\r\n    <tr>\r\n      <td>&nbsp;</td>\r\n      <td class=\"container\">\r\n        <div class=\"content\">\r\n          <!-- START MAIN CONTENT AREA -->\r\n          <table role=\"presentation\" class=\"main\">\r\n            <!-- HEADER -->\r\n            <tr>\r\n              <td class=\"header\">\r\n                <h2 style=\"color: white; margin: 0;\">Verification Required</h2>\r\n              </td>\r\n            </tr>\r\n            <!-- MAIN CONTENT -->\r\n            <tr>\r\n              <td class=\"wrapper\">\r\n                <table role=\"presentation\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\">\r\n                  <tr>\r\n                    <td>\r\n                      <p>Hello,</p>\r\n                      <p>Please enter the code below verifcation for new password:</p>\r\n                      <div class=\"code-box\">{code}</div>\r\n                      <p>This code will expire in 10 minutes. If you didn't request this verification, please ignore this message.</p>\r\n                      <table role=\"presentation\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"btn\">\r\n                        <tbody>\r\n                          <tr>\r\n                            <td align=\"center\">\r\n                              <table role=\"presentation\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\">\r\n                                                             </table>\r\n                            </td>\r\n                          </tr>\r\n                        </tbody>\r\n                      </table>\r\n                      <p>Thank you for your cooperation.</p>\r\n                    </td>\r\n                  </tr>\r\n                </table>\r\n              </td>\r\n            </tr>\r\n            <!-- END MAIN CONTENT AREA -->\r\n          </table>\r\n          <!-- START FOOTER -->\r\n          <div class=\"footer\">\r\n            <table role=\"presentation\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\">\r\n              <tr>\r\n                <td class=\"content-block\">\r\n                  <span>© 2025 OJT Monitoring System. All rights reserved.</span>\r\n                  <br>\r\n                  <a href=\"https:ojt-monitoring-system\">Visit our website</a>\r\n                </td>\r\n              </tr>\r\n            </table>\r\n          </div>\r\n          <!-- END FOOTER -->\r\n        </div>\r\n      </td>\r\n      <td>&nbsp;</td>\r\n    </tr>\r\n  </table>\r\n</body>\r\n</html>";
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
