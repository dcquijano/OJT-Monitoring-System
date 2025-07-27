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
       <!DOCTYPE html>
       <html lang='en'>
       <head>
           <meta charset='UTF-8'>
           <meta name='viewport' content='width=device-width, initial-scale=1.0'>
           <title>Email Verification</title>
           <link href='https://cdnjs.cloudflare.com/ajax/libs/bootstrap/5.3.0/css/bootstrap.min.css' rel='stylesheet'>
           <link href='https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css' rel='stylesheet'>
           <style>
               body {{
                   background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
                   font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
                   min-height: 100vh;
                   padding: 20px 0;
               }}
               .email-container {{
                   max-width: 600px;
                   margin: 0 auto;
                   background: white;
                   border-radius: 20px;
                   box-shadow: 0 20px 40px rgba(0,0,0,0.1);
                   overflow: hidden;
               }}
               .header-section {{
                   background: linear-gradient(135deg, #4f46e5 0%, #7c3aed 100%);
                   color: white;
                   padding: 40px 30px;
                   text-align: center;
                   position: relative;
               }}
               .header-section::before {{
                   content: '';
                   position: absolute;
                   top: 0;
                   left: 0;
                   right: 0;
                   bottom: 0;
                   background: url('data:image/svg+xml,<svg xmlns=""http://www.w3.org/2000/svg"" viewBox=""0 0 100 100""><defs><pattern id=""grain"" width=""100"" height=""100"" patternUnits=""userSpaceOnUse""><circle cx=""50"" cy=""50"" r=""1"" fill=""white"" opacity=""0.1""/></pattern></defs><rect width=""100"" height=""100"" fill=""url(%23grain)""/></svg>');
               }}
               .header-icon {{
                   font-size: 3rem;
                   margin-bottom: 15px;
                   opacity: 0.9;
               }}
               .content-section {{
                   padding: 40px 30px;
               }}
               .verify-btn {{
                   background: linear-gradient(135deg, #4f46e5 0%, #7c3aed 100%);
                   border: none;
                   padding: 15px 40px;
                   border-radius: 50px;
                   color: white;
                   text-decoration: none;
                   font-weight: 600;
                   font-size: 1.1rem;
                   display: inline-block;
                   transition: all 0.3s ease;
                   box-shadow: 0 8px 25px rgba(79, 70, 229, 0.3);
               }}
               .verify-btn:hover {{
                   transform: translateY(-2px);
                   box-shadow: 0 12px 35px rgba(79, 70, 229, 0.4);
                   color: white;
               }}
               .footer-section {{
                   background: #f8fafc;
                   padding: 30px;
                   text-align: center;
                   border-top: 1px solid #e2e8f0;
               }}
               .divider {{
                   height: 2px;
                   background: linear-gradient(90deg, transparent, #e2e8f0, transparent);
                   margin: 30px 0;
               }}
               .greeting {{
                   font-size: 1.3rem;
                   font-weight: 600;
                   color: #1e293b;
                   margin-bottom: 20px;
               }}
               .message-text {{
                   color: #475569;
                   line-height: 1.7;
                   font-size: 1rem;
               }}
           </style>
       </head>
       <body>
           <div class='container-fluid'>
               <div class='row justify-content-center'>
                   <div class='col-12'>
                       <div class='email-container'>
                           <!-- Header Section -->
                           <div class='header-section'>
                               <div class='header-icon'>
                                   <i class='fas fa-envelope-circle-check'></i>
                               </div>
                               <h1 class='h2 mb-0 fw-bold'>Email Verification</h1>
                               <p class='mb-0 mt-2 opacity-75'>Secure your account with email confirmation</p>
                           </div>
                           
                           <!-- Content Section -->
                           <div class='content-section'>
                               <div class='greeting'>
                                   <i class='fas fa-user-circle text-primary me-2'></i>
                                   Hello {ojt.FullName}!
                               </div>
                               
                               <div class='message-text mb-4'>
                                   <p class='mb-3'>
                                       <strong>Welcome to our platform!</strong> Thank you for registering with the OJT Monitoring System. 
                                       We're excited to have you on board.
                                   </p>
                                   <p class='mb-4'>
                                       To ensure the security of your account and complete your registration, 
                                       please verify your email address by clicking the button below:
                                   </p>
                               </div>
                               
                                
                                <center>
                               <div class='text-center mb-4 white-text'>
                                   <a href='{verificationLink}' class='verify-btn'>
                                       <i class='fas fa-shield-check me-2'></i>
                                       Verify Your Email
                                   </a>
                               </div>
                                </center>
                               
                               <div class='divider'></div>
                               
                               <div class='row'>
                                   <div class='col-md-6 mb-3'>
                                       <div class='d-flex align-items-center'>
                                           <i class='fas fa-clock text-warning me-2'></i>
                                           <small class='text-muted'>Link expires in 24 hours</small>
                                       </div>
                                   </div>
                                   <div class='col-md-6 mb-3'>
                                       <div class='d-flex align-items-center'>
                                           <i class='fas fa-lock text-success me-2'></i>
                                           <small class='text-muted'>Secure verification process</small>
                                       </div>
                                   </div>
                               </div>
                           </div>
                           
                           <!-- Footer Section -->
                           <div class='footer-section'>
                               <div class='alert alert-light border-0 mb-3' role='alert'>
                                   <i class='fas fa-info-circle text-info me-2'></i>
                                   <small>
                                       If you didn't create this account, please ignore this email. 
                                       Your email address will not be added to our system.
                                   </small>
                               </div>
                               
                               <div class='mt-4'>
                                   <p class='mb-2 text-muted'>
                                       <small>Best regards,</small>
                                   </p>
                                   <p class='mb-0 fw-bold text-primary'>
                                       <i class='fas fa-graduation-cap me-2'></i>
                                       The OJT Monitoring System Team
                                   </p>
                               </div>
                               
                               <div class='mt-4 pt-3 border-top'>
                                   <small class='text-muted'>
                                       <i class='fas fa-question-circle me-1'></i>
                                       Need help? Contact our support team for assistance.
                                   </small>
                               </div>
                           </div>
                       </div>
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
       <!DOCTYPE html>
       <html lang='en'>
       <head>
           <meta charset='UTF-8'>
           <meta name='viewport' content='width=device-width, initial-scale=1.0'>
           <title>Email Verification</title>
           <link href='https://cdnjs.cloudflare.com/ajax/libs/bootstrap/5.3.0/css/bootstrap.min.css' rel='stylesheet'>
           <link href='https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css' rel='stylesheet'>
           <style>
               body {{
                   background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
                   font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
                   min-height: 100vh;
                   padding: 20px 0;
               }}
               .email-container {{
                   max-width: 600px;
                   margin: 0 auto;
                   background: white;
                   border-radius: 20px;
                   box-shadow: 0 20px 40px rgba(0,0,0,0.1);
                   overflow: hidden;
               }}
               .header-section {{
                   background: linear-gradient(135deg, #4f46e5 0%, #7c3aed 100%);
                   color: white;
                   padding: 40px 30px;
                   text-align: center;
                   position: relative;
               }}
               .header-section::before {{
                   content: '';
                   position: absolute;
                   top: 0;
                   left: 0;
                   right: 0;
                   bottom: 0;
                   background: url('data:image/svg+xml,<svg xmlns=""http://www.w3.org/2000/svg"" viewBox=""0 0 100 100""><defs><pattern id=""grain"" width=""100"" height=""100"" patternUnits=""userSpaceOnUse""><circle cx=""50"" cy=""50"" r=""1"" fill=""white"" opacity=""0.1""/></pattern></defs><rect width=""100"" height=""100"" fill=""url(%23grain)""/></svg>');
               }}
               .header-icon {{
                   font-size: 3rem;
                   margin-bottom: 15px;
                   opacity: 0.9;
               }}
               .content-section {{
                   padding: 40px 30px;
               }}
               .verify-btn {{
                   background: linear-gradient(135deg, #4f46e5 0%, #7c3aed 100%);
                   border: none;
                   padding: 15px 40px;
                   border-radius: 50px;
                   color: white;
                   text-decoration: none;
                   font-weight: 600;
                   font-size: 1.1rem;
                   display: inline-block;
                   transition: all 0.3s ease;
                   box-shadow: 0 8px 25px rgba(79, 70, 229, 0.3);
               }}
               .verify-btn:hover {{
                   transform: translateY(-2px);
                   box-shadow: 0 12px 35px rgba(79, 70, 229, 0.4);
                   color: white;
               }}
               .footer-section {{
                   background: #f8fafc;
                   padding: 30px;
                   text-align: center;
                   border-top: 1px solid #e2e8f0;
               }}
               .divider {{
                   height: 2px;
                   background: linear-gradient(90deg, transparent, #e2e8f0, transparent);
                   margin: 30px 0;
               }}
               .greeting {{
                   font-size: 1.3rem;
                   font-weight: 600;
                   color: #1e293b;
                   margin-bottom: 20px;
               }}
               .message-text {{
                   color: #475569;
                   line-height: 1.7;
                   font-size: 1rem;
               }}
           </style>
       </head>
       <body>
           <div class='container-fluid'>
               <div class='row justify-content-center'>
                   <div class='col-12'>
                       <div class='email-container'>
                           <!-- Header Section -->
                           <div class='header-section'>
                               <div class='header-icon'>
                                   <i class='fas fa-envelope-circle-check'></i>
                               </div>
                               <h1 class='h2 mb-0 fw-bold'>Email Verification</h1>
                               <p class='mb-0 mt-2 opacity-75'>Secure your account with email confirmation</p>
                           </div>
                           
                           <!-- Content Section -->
                           <div class='content-section'>
                               <div class='greeting'>
                                   <i class='fas fa-user-circle text-primary me-2'></i>
                                   Hello {ojt.FullName}!
                               </div>
                               
                               <div class='message-text mb-4'>
                                   <p class='mb-3'>
                                       <strong>Welcome to our platform!</strong> Thank you for registering with the OJT Monitoring System. 
                                       We're excited to have you on board.
                                   </p>
                                   <p class='mb-4'>
                                       To ensure the security of your account and complete your registration, 
                                       please verify your email address by clicking the button below:
                                   </p>
                               </div>
                               
                                
                                <center>
                               <div class='text-center mb-4 white-text'>
                                   <a href='{verificationLink}' class='verify-btn'>
                                       <i class='fas fa-shield-check me-2'></i>
                                       Verify Your Email
                                   </a>
                               </div>
                                </center>
                               
                               <div class='divider'></div>
                               
                               <div class='row'>
                                   <div class='col-md-6 mb-3'>
                                       <div class='d-flex align-items-center'>
                                           <i class='fas fa-clock text-warning me-2'></i>
                                           <small class='text-muted'>Link expires in 24 hours</small>
                                       </div>
                                   </div>
                                   <div class='col-md-6 mb-3'>
                                       <div class='d-flex align-items-center'>
                                           <i class='fas fa-lock text-success me-2'></i>
                                           <small class='text-muted'>Secure verification process</small>
                                       </div>
                                   </div>
                               </div>
                           </div>
                           
                           <!-- Footer Section -->
                           <div class='footer-section'>
                               <div class='alert alert-light border-0 mb-3' role='alert'>
                                   <i class='fas fa-info-circle text-info me-2'></i>
                                   <small>
                                       If you didn't create this account, please ignore this email. 
                                       Your email address will not be added to our system.
                                   </small>
                               </div>
                               
                               <div class='mt-4'>
                                   <p class='mb-2 text-muted'>
                                       <small>Best regards,</small>
                                   </p>
                                   <p class='mb-0 fw-bold text-primary'>
                                       <i class='fas fa-graduation-cap me-2'></i>
                                       The OJT Monitoring System Team
                                   </p>
                               </div>
                               
                               <div class='mt-4 pt-3 border-top'>
                                   <small class='text-muted'>
                                       <i class='fas fa-question-circle me-1'></i>
                                       Need help? Contact our support team for assistance.
                                   </small>
                               </div>
                           </div>
                       </div>
                   </div>
               </div>
           </div>
       </body>
       </html>
       ");

            TempData["Message"] = "A new verification email has been sent. Please check your inbox.";
            return RedirectToAction("Login", "Account");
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
