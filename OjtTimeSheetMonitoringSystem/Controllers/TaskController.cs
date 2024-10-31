using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OjtTimeSheetMonitoringSystem.Data;
using OjtTimeSheetMonitoringSystem.Models;
using OjtTimeSheetMonitoringSystem.ViewModels;
using System.Security.Claims;
using System.Security.Cryptography;

namespace OjtTimeSheetMonitoringSystem.Controllers
{
    public class TaskController : Controller
    {
        private readonly OjtTimeSheetMonitoringSystemContext _context;
        private readonly IWebHostEnvironment _hostingEnvironment;
        public TaskController(OjtTimeSheetMonitoringSystemContext context, IWebHostEnvironment hostingEnvironment)
        {
            _context = context;
            _hostingEnvironment = hostingEnvironment;
        }

        // GET: Task/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            var ojts = _context.Ojt?.ToList(); // Safe navigation to prevent null reference
            if (ojts == null || !ojts.Any())
            {
                // Log or throw an error if necessary
                //throw new Exception("No OJT entries found or Ojt table not initialized.");
                // Instead of throwing an exception, add a ModelState error
                ModelState.AddModelError(string.Empty, "No OJT entries found or Ojt table not initialized.");

            }

            var viewModel = new TaskAssignmentViewModel
            {
                AvailableOjts = ojts
            };

            return View(viewModel);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TaskAssignmentViewModel viewModel)
        {
            // Remove ProgressComments from ModelState validation as it is not needed during creation
            ModelState.Remove("ProgressComments");
            ModelState.Remove("viewModel.ProgressComments");
            // Set ProgressComments to an empty list to avoid validation issues
            viewModel.ProgressComments = new List<string>();

           

            // Create the task and include the Progress field
            var task = new Tasks
            {
                TaskName = viewModel.TaskName,
                Description = viewModel.TaskDescription,
                OjtId = viewModel.OjtId,
                StartDate = viewModel.StartDate,
                DueDate = viewModel.DueDate,
                Status = viewModel.TaskStatus,
                Progress = viewModel.Progress // Assign Progress from viewModel
            };
          

            // Ensure model state is valid
            if (!ModelState.IsValid)
            {
                // Repopulate available OJTs in case of form validation failure
                viewModel.AvailableOjts = _context.Ojt.ToList();
                viewModel.OjtId = task?.OjtId;
                return View(viewModel);
            }
            _context.Tasks.Add(task);
            _context.SaveChanges();

            // Save the assignments related to the task
            foreach (var assignmentViewModel in viewModel.Assignments)
            {
                var assignment = new Assignment
                {
                    TaskId = task.TaskId,
                    Description = assignmentViewModel.Description,
                    Status = assignmentViewModel.Status
                };
                if (assignmentViewModel.ImageFile != null)
                {
                    var imagePath = Path.Combine("uploads", assignmentViewModel.ImageFile.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", imagePath);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await assignmentViewModel.ImageFile.CopyToAsync(stream);
                    }

                    assignment.ImagePath = imagePath; // Save the path to the image
                }
                _context.Assignment.Add(assignment);
            }

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }


        // GET: Task/Edit/5
        [Authorize(Roles = "Admin,Ojt")]
        public IActionResult Edit(int id)
        {
            var task = _context.Tasks
                               .Include(t => t.Assignments)
                               .ThenInclude(a => a.ProgressMonitorings) // Ensure this navigation property is properly included
                               .Include(t => t.Ojt)
                               .FirstOrDefault(t => t.TaskId == id);

            if (task == null)
            {
                return NotFound(); // Task must exist
            }

            // Collect comments from ProgressMonitorings within each assignment
            var progressComments = task.Assignments
                                       .SelectMany(a => a.ProgressMonitorings)
                                       .Select(pm => pm.Comments)
                                       .ToList();

            var viewModel = new TaskAssignmentViewModel
            {
                TaskId = task.TaskId,
                TaskName = task.TaskName,
                TaskDescription = task.Description,
                OjtId = task.OjtId,
                StartDate = task.StartDate,
                DueDate = task.DueDate,
                TaskStatus = task.Status,
                Progress = task.Progress,
                ProgressComments = progressComments,  // Use the collected comments here

                AvailableOjts = _context.Ojt.ToList(),
                Assignments = task.Assignments.Select(a => new AssignmentViewModel
                {
                    AssignmentId = a.AssignmentId,
                    Description = a.Description,
                    ProgressComments = a.ProgressMonitorings.Select(pm => pm.Comments).ToList(),
                    ImagePath = a.ImagePath,
                    Status = a.Status
                }).ToList()
            };

            return View(viewModel);
        }



        [Authorize(Roles = "Admin,Ojt")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, TaskAssignmentViewModel viewModel)
         {


            var task = _context.Tasks
                  .Include(t => t.Assignments)
                  .ThenInclude(a => a.ProgressMonitorings) // Access ProgressMonitorings through Assignments
                  .Include(t => t.Ojt)
                  .FirstOrDefault(t => t.TaskId == id); ;

            if (!ModelState.IsValid)
            {
                viewModel.AvailableOjts = _context.Ojt.ToList();
                viewModel.OjtId = task?.OjtId;
                return View(viewModel);
            }
            if (task == null)
            {
                return NotFound();
            }

            task.TaskName = viewModel.TaskName;
            task.Description = viewModel.TaskDescription;
            task.OjtId = viewModel.OjtId;
            task.StartDate = viewModel.StartDate;
            task.DueDate = viewModel.DueDate;
            task.Status = viewModel.TaskStatus;
            task.Progress = viewModel.Progress;

            // Update each assignment's progress monitoring
            foreach (var assignment in viewModel.Assignments)
            {
                var assignmentEntity = _context.Assignments
                    .Include(a => a.ProgressMonitorings)
                    .FirstOrDefault(a => a.AssignmentId == assignment.AssignmentId);

                if (assignmentEntity == null)
                {
                    continue;
                }

                // Get the existing progress monitoring or create a new one
                var progressMonitoring = assignmentEntity.ProgressMonitorings.FirstOrDefault();
                if (progressMonitoring == null)
                {
                    progressMonitoring = new ProgressMonitoring
                    {
                        AssignmentId = assignment.AssignmentId,
                        Comments = assignment.ProgressComments != null
                 ? string.Join("; ", assignment.ProgressComments)
                 : string.Empty, // Default to an empty string if null
                        CreatedDate = DateTime.Now
                    };
                    _context.ProgressMonitoring.Add(progressMonitoring);

                }
                else
                {
                    // Ensure assignment.ProgressComments is not null
                    if (assignment.ProgressComments != null)
                    {
                        progressMonitoring.Comments = string.Join("; ", assignment.ProgressComments);
                    }
                    else
                    {
                        // Set to an empty string or a default message if ProgressComments is null
                        progressMonitoring.Comments = string.Empty; // or "No comments available."
                    }

                    progressMonitoring.CreatedDate = DateTime.Now;
                    _context.ProgressMonitoring.Update(progressMonitoring);
                }
            }

            foreach (var assignment in viewModel.Assignments)
            {
                if (assignment.IsRemoved)
                {
                    var assignmentToRemove = _context.Assignments.Find(assignment.AssignmentId);
                    if (assignmentToRemove != null)
                    {
                        _context.Assignments.Remove(assignmentToRemove);
                    }
                }
                else if (assignment.AssignmentId == 0)
                {
                    // New assignment: Save immediately to get a valid AssignmentId
                    var newAssignment = new Assignment
                    {
                        TaskId = task.TaskId,
                        Description = assignment.Description,
                        Status = assignment.Status
                    };
                    // Check if there's an image file to upload
                    if (assignment.ImageFile != null && assignment.ImageFile.Length > 0)
                    {
                        var fileName = Path.GetFileNameWithoutExtension(assignment.ImageFile.FileName);
                        var extension = Path.GetExtension(assignment.ImageFile.FileName);
                        var filePath = Path.Combine(_hostingEnvironment.WebRootPath, "uploads", fileName + DateTime.Now.ToString("yyyyMMddHHmmss") + extension);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            assignment.ImageFile.CopyTo(stream);
                        }

                        // Update the ImagePath with the new file path
                        newAssignment.ImagePath = Path.Combine("uploads", fileName + DateTime.Now.ToString("yyyyMMddHHmmss") + extension);
                    }

                    _context.Assignments.Add(newAssignment);
                    _context.SaveChanges();  // Save to generate AssignmentId

                    // Update AssignmentId in the viewModel to reflect the saved value
                    assignment.AssignmentId = newAssignment.AssignmentId;
                }
                else
                {
                    var existingAssignment = _context.Assignments.FirstOrDefault(a => a.AssignmentId == assignment.AssignmentId);
                    if (existingAssignment != null)
                    {
                        existingAssignment.Description = assignment.Description;
                        existingAssignment.Status = assignment.Status;
                        // Handle image file upload
                        if (assignment.ImageFile != null && assignment.ImageFile.Length > 0)
                        {
                            // Define a unique file name for the image
                            var fileName = Path.GetFileNameWithoutExtension(assignment.ImageFile.FileName);
                            var extension = Path.GetExtension(assignment.ImageFile.FileName);
                            var filePath = Path.Combine(_hostingEnvironment.WebRootPath, "uploads", fileName + DateTime.Now.ToString("yyyyMMddHHmmss") + extension);

                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                assignment.ImageFile.CopyTo(stream);
                            }

                            // Update the image path in the database to reflect the new image
                            existingAssignment.ImagePath = Path.Combine("uploads", fileName + DateTime.Now.ToString("yyyyMMddHHmmss") + extension);
                        }
                        _context.Assignments.Update(existingAssignment);
                    }
                }
            }

            _context.Tasks.Update(task);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }



  
        //COMPLETE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Complete(int id)
        {
            var assignment = await _context.Assignments.FindAsync(id);
            if (assignment != null)
            {
                assignment.Status = 100; // Assuming 100% is the 'Complete' status
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index)); // Adjust as necessary
        }

        //INCOMPLETE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Incomplete(int id)
        {
            var assignment = await _context.Assignments.FindAsync(id);
            if (assignment != null)
            {
                assignment.Status = 0; // Assuming 0% is the 'Incomplete' status
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index)); // Adjust as necessary
        }


        [Authorize(Roles = "Admin")]
        private bool AssignmentExists(int id)
        {
            return _context.Assignment.Any(e => e.AssignmentId == id);
        }



        [Authorize(Roles = "Admin,Ojt")]
        public IActionResult Index()
        {
            // Get the current user's email address from claims
            var emailAddress = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Initialize a list to store tasks based on role
            List<OjtTimeSheetMonitoringSystem.Models.Tasks> tasks;

            if (User.IsInRole("Ojt") && !string.IsNullOrEmpty(emailAddress))
            {
                // Filter tasks for this specific OJT user by email
                var ojt = _context.Ojt.FirstOrDefault(o => o.EmailAddress == emailAddress); // Synchronous call

                if (ojt != null)
                {
                    // Use the retrieved OjtId to filter tasks
                    tasks = _context.Tasks
                        .Include(t => t.Assignments)
                        .ThenInclude(a => a.ProgressMonitorings)  // Access ProgressMonitorings through Assignments
                        .Include(t => t.Ojt)
                        .Where(t => t.OjtId == ojt.OjtId) // Now correctly using the OjtId from the retrieved OJT
                        .ToList(); // Synchronous call
                }
                else
                {
                    // If no OJT found, return an empty list
                    tasks = new List<OjtTimeSheetMonitoringSystem.Models.Tasks>();
                }
            }
            else if (User.IsInRole("Admin"))
            {
                // Admin can see all tasks
                tasks = _context.Tasks
                    .Include(t => t.Assignments)
                    .ThenInclude(a => a.ProgressMonitorings)  // Access ProgressMonitorings through Assignments
                    .Include(t => t.Ojt)
                    .ToList(); // Synchronous call
            }
            else
            {
                tasks = new List<OjtTimeSheetMonitoringSystem.Models.Tasks>();
            }




            // The rest of your code to calculate progress and update tasks remains the same
            foreach (var task in tasks)
            {
                decimal completedAssignments = 0;
                int totalAssignments = task.Assignments.Count(); // Count total assignments for the task

                foreach (var assignment in task.Assignments)
                {
                    if (assignment.Status == 100) // Assignment is completed
                    {
                        completedAssignments += 1; // Add 1 for each completed assignment
                    }
                }

                if (totalAssignments > 0)
                {
                    decimal progressPerTask = (completedAssignments / totalAssignments) * 100;
                    task.Progress = Convert.ToInt32(progressPerTask); // Update progress as an integer

                    if (progressPerTask == 0)
                        task.Status = 0; // New
                    else if (progressPerTask > 0 && progressPerTask < 100)
                        task.Status = 1; // In Progress
                    else if (progressPerTask == 100)
                        task.Status = 2; // Completed
                }
                else
                {
                    task.Progress = 0; // No assignments means 0% progress
                    task.Status = 0; // New
                }

                _context.Tasks.Update(task);
            }

            _context.SaveChanges();

            return View(tasks);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Details(int id)
        {
            var task = _context.Tasks
                               .Include(t => t.Assignments)
                               .ThenInclude(a => a.ProgressMonitorings) // Access ProgressMonitorings through Assignments
                               .FirstOrDefault(t => t.TaskId == id);

            if (task == null)
            {
                return NotFound();  // Task must exist
            }

            // Gather all comments from ProgressMonitorings across all assignments
            var progressComments = task.Assignments
                                       .SelectMany(a => a.ProgressMonitorings)
                                       .Select(pm => pm.Comments)
                                       .ToList();

            // Get the latest CreatedDate from ProgressMonitorings, if available
            var progressCreatedDate = task.Assignments
                                          .SelectMany(a => a.ProgressMonitorings)
                                          .OrderByDescending(pm => pm.CreatedDate)
                                          .FirstOrDefault()?.CreatedDate;

            var viewModel = new TaskAssignmentViewModel
            {
                TaskId = task.TaskId,
                TaskName = task.TaskName,
                TaskDescription = task.Description,

                OjtId = task.OjtId,
                StartDate = task.StartDate,
                DueDate = task.DueDate,
                TaskStatus = task.Status,
                Progress = task.Progress,
                ProgressComments = progressComments,
                ProgressCreatedDate = progressCreatedDate,
                AvailableOjts = _context.Ojt.ToList(),
                Assignments = task.Assignments.Select(a => new AssignmentViewModel
                {
                    AssignmentId = a.AssignmentId,
                    Description = a.Description,
                    ImagePath = a.ImagePath,
                    Status = a.Status
                }).ToList()
            };

            return View(viewModel);
        }



        // GET: Task/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Load the task with related assignments and progress monitoring through assignments
            var task = await _context.Tasks
                .Include(t => t.Assignments)
                .ThenInclude(a => a.ProgressMonitorings)  // Access ProgressMonitorings through Assignments
                .FirstOrDefaultAsync(t => t.TaskId == id);

            if (task == null)
            {
                return NotFound();
            }

            // Pass the task to the view
            return View(task);
        }

        // POST: Task/Delete/5
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                // Load the task with related assignments and progress monitoring through assignments
                var task = await _context.Tasks
                    .Include(t => t.Assignments)
                    .ThenInclude(a => a.ProgressMonitorings)  // Access ProgressMonitorings through Assignments
                    .FirstOrDefaultAsync(t => t.TaskId == id);

                if (task == null)
                {
                    return NotFound();
                }

                // Remove related progress monitorings
                foreach (var assignment in task.Assignments)
                {
                    if (assignment.ProgressMonitorings != null && assignment.ProgressMonitorings.Any())
                    {
                        _context.ProgressMonitoring.RemoveRange(assignment.ProgressMonitorings);
                    }
                }

                // Remove related assignments
                if (task.Assignments != null && task.Assignments.Any())
                {
                    _context.Assignments.RemoveRange(task.Assignments);
                }

                // Remove the task itself
                _context.Tasks.Remove(task);

                // Save changes to the database
                await _context.SaveChangesAsync();

                // Redirect back to the index or another page after successful deletion
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // Handle exceptions and display a user-friendly message
                TempData["Error"] = "An error occurred while trying to delete the task.";
                return RedirectToAction(nameof(Delete), new { id });
            }
        }


    }
}