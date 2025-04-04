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
using WebPush;
using System.Text.Json;
using OjtTimeSheetMonitoringSystem.Services; // Add missing namespace reference
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;


namespace OjtTimeSheetMonitoringSystem.Controllers
{
    public class OjtsController : Controller
    {
        private readonly OjtTimeSheetMonitoringSystemContext _context;
        private readonly EmailHelper _emailHelper;
        private readonly IConfiguration _configuration;

        public OjtsController(OjtTimeSheetMonitoringSystemContext context, EmailHelper emailHelper, IConfiguration configuration)
        {
            _context = context;
            _emailHelper = emailHelper;
            _configuration = configuration;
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

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("OjtId,FullName,Address,ContactNo,EmailAddress,Password,SchoolId,TimeInAM,TimeOutAM,TimeInPM,TimeOutPM,TotalHours,TotalAccumulatedHours,UserRoleId")] Ojt ojt)
        {
            // Check if the email is already registered
            if (_context.Ojt.Any(o => o.EmailAddress == ojt.EmailAddress))
            {
                ModelState.AddModelError("EmailAddress", "This email is already registered.");
                return View(ojt);
            }

            // Set a default role for Ojt
            ojt.UserRoleId = 2;

            // Hash the password before saving to the database
            ojt.Password = PasswordHelper.HashPassword(ojt.Password);

            // Generate a verification token
            ojt.VerificationToken = Guid.NewGuid().ToString();
            ojt.EmailStatus = EmailStatus.NotConfirmed; // Set status to NotConfirmed
            ojt.VerificationTokenExpiry = DateTime.UtcNow.AddHours(1); // Token expires in 1 hour

            // Save the Ojt object to the database
            _context.Add(ojt);
            await _context.SaveChangesAsync();

            // Generate the verification link
            var verificationLink = Url.Action("VerifyEmail", "Ojts", new { token = ojt.VerificationToken }, Request.Scheme);


            // Send email verification
            await _emailHelper.SendEmailAsync(ojt.EmailAddress, "Verify Your Email",
                 $@"
                    <html>
                    <body class='bg-gray-100 font-sans text-gray-900'>
                        <div class='max-w-xl mx-auto mt-10'>
                            <div class='bg-white rounded-xl shadow-lg overflow-hidden'>
                                <div class='bg-blue-600 text-white text-center py-6 px-4'>
                                    <h2 class='text-2xl font-bold'>Email Verification</h2>
                                </div>
                                <div class='p-6'>
                                    <p class='text-lg font-medium'>Hello {ojt.FullName},</p>
                                    <p class='mt-4 text-gray-700 leading-relaxed'>
                                        Thank you for registering with us! Please confirm your email address to complete the registration process.
                                    </p>
                                    <p class='mt-4 text-gray-700'>
                                        Click the button below to verify your email:
                                    </p>
                                    <div class='mt-6 text-center'>
                                        <a href='{verificationLink}' class='bg-blue-600 text-white text-lg font-semibold py-3 px-8 rounded-full shadow-md hover:bg-blue-700 transition duration-200 inline-block'>
                                            Verify Your Email
                                        </a>
                                    </div>
                                    <p class='mt-6 text-sm text-gray-500 text-center'>
                                        If you did not request this, please ignore this email.
                                    </p>
                                    <p class='mt-4 text-sm text-gray-500 text-center'>
                                        Best regards, <br/>
                                        <strong>The OJT Monitoring System Team</strong>
                                    </p>
                                </div>
                            </div>
                        </div>
                    </body>
                    </html>
                    ");



            // Add a success message to TempData
            TempData["Message"] = "A verification email has been sent to your account. Please check your email.";

            return RedirectToAction(nameof(Index));
        }


     
        public IActionResult EmailConfirmed()
        {
            return View();
        }

        // GET: Ojts/VerifyEmail
  
        public async Task<IActionResult> VerifyEmail(string token)
        {
            var ojt = await _context.Ojt.FirstOrDefaultAsync(o => o.VerificationToken == token);

            if (ojt == null)
            {
                TempData["ErrorMessage"] = "Invalid verification token.";
                return RedirectToAction("Login", "Account"); // Redirect to appropriate page
            }

            // Check if token is expired
            if (ojt.VerificationTokenExpiry < DateTime.UtcNow)
            {
                TempData["ErrorMessage"] = "Verification token has expired. Please request a new one.";
                return RedirectToAction("RequestNewVerification", "Ojts"); // Create this action
            }

            // Token is valid and not expired
            ojt.EmailStatus = EmailStatus.Confirmed;
            ojt.VerificationToken = null; // Clear the token
            ojt.VerificationTokenExpiry = null; // Clear the expiry

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Email verified successfully! You can now log in.";
            return RedirectToAction("Login", "Account"); // Redirect to appropriate page
        }

   
        public IActionResult RequestNewVerification()
        {
            return View();
        }

    
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RequestNewVerification(string email)
        {
            var ojt = await _context.Ojt.FirstOrDefaultAsync(o => o.EmailAddress == email);

            if (ojt == null || ojt.EmailStatus == EmailStatus.Confirmed)
            {
                // Don't reveal if the email exists or is already confirmed
                TempData["Message"] = "If your email exists in our system and is not verified, " +
                                     "a new verification email has been sent.";
                return RedirectToAction("Login", "Account");
            }

            // Generate a new token
            ojt.VerificationToken = Guid.NewGuid().ToString();
            ojt.VerificationTokenExpiry = DateTime.UtcNow.AddHours(1);

            await _context.SaveChangesAsync();

            // Generate the verification link
            var verificationLink = Url.Action("VerifyEmail", "Ojts",
                                             new { token = ojt.VerificationToken },
                                             Request.Scheme);

            // Send the email with the same content as in your Create action
            await _emailHelper.SendEmailAsync(ojt.EmailAddress, "Verify Your Email",
                $@"
                <html>
                <body class='bg-gray-100 font-sans text-gray-900'>
                    <div class='max-w-xl mx-auto mt-10'>
                        <div class='bg-white rounded-xl shadow-lg overflow-hidden'>
                            <div class='bg-blue-600 text-white text-center py-6 px-4'>
                                <h2 class='text-2xl font-bold'>Email Verification</h2>
                            </div>
                            <div class='p-6'>
                                <p class='text-lg font-medium'>Hello {ojt.FullName},</p>
                                <p class='mt-4 text-gray-700 leading-relaxed'>
                                    Thank you for registering with us! Please confirm your email address to complete the registration process.
                                </p>
                                <p class='mt-4 text-gray-700'>
                                    Click the button below to verify your email:
                                </p>
                                <div class='mt-6 text-center'>
                                    <a href='{verificationLink}' class='bg-blue-600 text-white text-lg font-semibold py-3 px-8 rounded-full shadow-md hover:bg-blue-700 transition duration-200 inline-block'>
                                        Verify Your Email
                                    </a>
                                </div>
                                <p class='mt-6 text-sm text-gray-500 text-center'>
                                    If you did not request this, please ignore this email.
                                </p>
                                <p class='mt-4 text-sm text-gray-500 text-center'>
                                    Best regards, <br/>
                                    <strong>The OJT Monitoring System Team</strong>
                                </p>
                                <p class='mt-4 text-sm text-gray-500 text-center'>
                                    This verification link will expire in 1 hour.
                                </p>
                            </div>
                        </div>
                    </div>
                </body>
                </html>
                ");

            TempData["Message"] = "A new verification email has been sent. Please check your inbox.";
            return RedirectToAction("Login", "Account");
        }



        [HttpPost]
        public async Task<IActionResult> SaveSubscription([FromBody] Models.PushSubscription sub)
        {
            _context.PushSubscriptions.Add(sub);
            await _context.SaveChangesAsync();
            return Ok();
        }

        public async Task SendPushNotification(Ojt ojt)
        {
            if (ojt.TotalAccumulatedHours <= 13)  // Example threshold
            {
                var subscriptions = _context.PushSubscriptions.Where(s => s.OjtId == ojt.OjtId).ToList();

                var vapidDetails = new VapidDetails(
                    "mailto:your@email.com",
                    _configuration["VapidKeys:PublicKey"],  // Now works!
                    _configuration["VapidKeys:PrivateKey"]  // Now works!
                );

                var webPushClient = new WebPushClient();
                var payload = JsonSerializer.Serialize(new  // Now works!
                {
                    title = "Low Hours Alert",
                    body = $"You have {ojt.TotalAccumulatedHours} hours remaining!"
                });

                foreach (var sub in subscriptions)
                {
                    var pushSubscription = new WebPush.PushSubscription(sub.Endpoint, sub.P256dh, sub.Auth);
                    await webPushClient.SendNotificationAsync(pushSubscription, payload, vapidDetails);
                }
            }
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
