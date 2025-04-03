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
        private readonly EmailHelper _emailHelper;

        public OjtsController(OjtTimeSheetMonitoringSystemContext context, EmailHelper emailHelper)
        {
            _context = context;
            _emailHelper = emailHelper;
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
            ojt.EmailConfirmed = false;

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



        public async Task<IActionResult> VerifyEmail(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                return BadRequest("Invalid verification token.");
            }

            var ojt = await _context.Ojt.FirstOrDefaultAsync(o => o.VerificationToken == token);
            if (ojt == null)
            {
                return BadRequest("Invalid token.");
            }

            // Mark email as confirmed
            ojt.EmailConfirmed = true;
            ojt.VerificationToken = null;  // Optionally, clear the verification token
            _context.Update(ojt);
            await _context.SaveChangesAsync();

            return RedirectToAction("EmailConfirmed");  // Redirect to a confirmation page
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
