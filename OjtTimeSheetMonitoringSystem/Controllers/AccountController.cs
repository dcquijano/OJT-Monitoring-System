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

                // Get the user's full name
                string greeting = "Hello,";
                if (user is Ojt ojtUser && !string.IsNullOrEmpty(ojtUser.FullName))
                {
                    greeting = $"Hello {ojtUser.FullName},";
                }
                else if (user is Admin adminUser && !string.IsNullOrEmpty(adminUser.FullName))
                {
                    greeting = $"Hello {adminUser.FullName},";
                }

                // Prepare the email body with the user's name
                var emailBody = $@"<!DOCTYPE html>
                <html>
                <head>
                  <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
                  <meta http-equiv=""Content-Type"" content=""text/html; charset=UTF-8"">
                  <title>Email Verification</title>
                  <style>
                    @media only screen and (max-width: 620px) {{
                      table.body h1 {{
                        font-size: 28px !important;
                        margin-bottom: 10px !important;
                      }}
                      table.body .wrapper {{
                        padding: 32px !important;
                      }}
                      table.body .content {{
                        padding: 0 !important;
                      }}
                      table.body .container {{
                        padding: 0 !important;
                        width: 100% !important;
                      }}
                    }}
                    /* Base styles */
                    body {{
                      background-color: #f6f6f6;
                      font-family: sans-serif;
                      -webkit-font-smoothing: antialiased;
                      font-size: 14px;
                      line-height: 1.4;
                      margin: 0;
                      padding: 0;
                      -ms-text-size-adjust: 100%;
                      -webkit-text-size-adjust: 100%;
                    }}
                    .ExternalClass {{
                      width: 100%;
                    }}
                    .ExternalClass,
                    .ExternalClass p,
                    .ExternalClass span,
                    .ExternalClass font,
                    .ExternalClass td,
                    .ExternalClass div {{
                      line-height: 100%;
                    }}
                    table {{
                      border-collapse: separate;
                      mso-table-lspace: 0pt;
                      mso-table-rspace: 0pt;
                      width: 100%;
                    }}
                    table td {{
                      font-family: sans-serif;
                      font-size: 14px;
                      vertical-align: top;
                    }}
                    .body {{
                      background-color: #f6f6f6;
                      width: 100%;
                    }}
                    .container {{
                      display: block;
                      margin: 0 auto !important;
                      max-width: 580px;
                      padding: 10px;
                      width: 580px;
                    }}
                    .content {{
                      box-sizing: border-box;
                      display: block;
                      margin: 0 auto;
                      max-width: 580px;
                      padding: 10px;
                    }}
                    .main {{
                      background: #ffffff;
                      border-radius: 3px;
                      width: 100%;
                    }}
                    .wrapper {{
                      box-sizing: border-box;
                      padding: 20px;
                    }}
                    .content-block {{
                      padding-bottom: 10px;
                      padding-top: 10px;
                    }}
                    h1, h2, h3, h4 {{
                      color: #000000;
                      font-family: sans-serif;
                      font-weight: 400;
                      line-height: 1.4;
                      margin: 0 0 30px;
                    }}
                    h1 {{
                      font-size: 35px;
                      font-weight: 300;
                      text-align: center;
                    }}
                    p, ul, ol {{
                      font-family: sans-serif;
                      font-size: 14px;
                      font-weight: normal;
                      margin: 0 0 15px;
                    }}
                    .btn {{
                      box-sizing: border-box;
                      width: 100%;
                    }}
                    .btn > tbody > tr > td {{
                      padding-bottom: 15px;
                    }}
                    .btn table {{
                      width: auto;
                    }}
                    .btn table td {{
                      background-color: #ffffff;
                      border-radius: 5px;
                      text-align: center;
                    }}
                    .btn a {{
                      background-color: #3498db;
                      border: solid 1px #3498db;
                      border-radius: 5px;
                      box-sizing: border-box;
                      color: #ffffff;
                      cursor: pointer;
                      display: inline-block;
                      font-size: 14px;
                      font-weight: bold;
                      margin: 0;
                      padding: 12px 25px;
                      text-decoration: none;
                    }}
                    .code-box {{
                      background-color: #f8f8f8;
                      border: 1px solid #e0e0e0;
                      border-radius: 5px;
                      font-family: monospace;
                      font-size: 24px;
                      font-weight: bold;
                      letter-spacing: 5px;
                      margin: 20px 0;
                      padding: 15px;
                      text-align: center;
                    }}
                    .footer {{
                      clear: both;
                      margin-top: 10px;
                      text-align: center;
                      width: 100%;
                    }}
                    .footer td, .footer p, .footer a {{
                      color: #999999;
                      font-size: 12px;
                      text-align: center;
                    }}
                    .header {{
                      background-color: #4263eb;
                      color: white;
                      padding: 20px;
                      text-align: center;
                      border-top-left-radius: 3px;
                      border-top-right-radius: 3px;
                    }}
                  </style>
                </head>
                <body>
                  <table role=""presentation"" border=""0"" cellpadding=""0"" cellspacing=""0"" class=""body"">
                    <tr>
                      <td>&nbsp;</td>
                      <td class=""container"">
                        <div class=""content"">
                          <!-- START MAIN CONTENT AREA -->
                          <table role=""presentation"" class=""main"">
                            <!-- HEADER -->
                            <tr>
                              <td class=""header"">
                                <h2 style=""color: white; margin: 0;"">Verification Code</h2>
                              </td>
                            </tr>
                            <!-- MAIN CONTENT -->
                            <tr>
                              <td class=""wrapper"">
                                <table role=""presentation"" border=""0"" cellpadding=""0"" cellspacing=""0"">
                                  <tr>
                                    <td>
                                      <p>{greeting}</p>
                                      <p>Please copy the verification code</p>
                                      <div class=""code-box"">{code}</div>
                                      <p>This code will expire in 10 minutes. If you didn't request this verification, please ignore this message.</p>
                                      <table role=""presentation"" border=""0"" cellpadding=""0"" cellspacing=""0"" class=""btn"">
                                        <tbody>
                                          <tr>
                                            <td align=""center"">
                                              <table role=""presentation"" border=""0"" cellpadding=""0"" cellspacing=""0"">
                                                                             </table>
                                            </td>
                                          </tr>
                                        </tbody>
                                      </table>
                                      <p>Thank you for your cooperation.</p>
                                    </td>
                                  </tr>
                                </table>
                              </td>
                            </tr>
                            <!-- END MAIN CONTENT AREA -->
                          </table>
                          <!-- START FOOTER -->
                          <div class=""footer"">
                            <table role=""presentation"" border=""0"" cellpadding=""0"" cellspacing=""0"">
                              <tr>
                                <td class=""content-block"">
                                  <span>© 2025 OJT Monitoring System. All rights reserved.</span>
                                  <br>
                                  <a href=""https:ojt-monitoring-system"">Visit our website</a>
                                </td>
                              </tr>
                            </table>
                          </div>
                          <!-- END FOOTER -->
                        </div>
                      </td>
                      <td>&nbsp;</td>
                    </tr>
                  </table>
                </body>
                </html>";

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
