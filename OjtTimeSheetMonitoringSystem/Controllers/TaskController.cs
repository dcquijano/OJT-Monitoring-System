using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OjtTimeSheetMonitoringSystem.Data;
using OjtTimeSheetMonitoringSystem.Models;
using OjtTimeSheetMonitoringSystem.ViewModels;

namespace OjtTimeSheetMonitoringSystem.Controllers
{
    public class TaskController : Controller
    {
        private readonly OjtTimeSheetMonitoringSystemContext _context;

        public TaskController(OjtTimeSheetMonitoringSystemContext context)
        {
            _context = context;
        }

        // GET: Task/Create
        public IActionResult Create()
        {
            var ojts = _context.Ojt?.ToList(); // Safe navigation to prevent null reference
            if (ojts == null || !ojts.Any())
            {
                // Log or throw an error if necessary
                throw new Exception("No OJT entries found or Ojt table not initialized.");
            }

            var viewModel = new TaskAssignmentViewModel
            {
                AvailableOjts = ojts
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(TaskAssignmentViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                // Log or inspect ModelState errors
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                foreach (var error in errors)
                {
                    Console.WriteLine(error);
                }

                viewModel.AvailableOjts = _context.Ojt.ToList();
                return View(viewModel);
            }

            // Create the task
            var task = new Tasks
            {
                TaskName = viewModel.TaskName,
                Description = viewModel.TaskDescription,
                OjtId = viewModel.OjtId,
                StartDate = viewModel.StartDate,
                DueDate = viewModel.DueDate,
                Status = viewModel.TaskStatus
            };

            _context.Tasks.Add(task);
            _context.SaveChanges();

            // Loop through the assignments and create them
            foreach (var assignmentViewModel in viewModel.Assignments)
            {
                var assignment = new Assignment
                {
                    TaskId = task.TaskId,
                    Description = assignmentViewModel.Description,
                    Status = assignmentViewModel.Status
                };

                _context.Assignment.Add(assignment);
            }

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }




        // GET: Task/Edit/5
        public IActionResult Edit(int id)
        {
            var task = _context.Tasks
                               .Include(t => t.Assignments)
                               .Include(t => t.ProgressMonitorings)
                               .FirstOrDefault(t => t.TaskId == id);

            if (task == null)
            {
                return NotFound();  // Task must exist
            }

            var viewModel = new TaskAssignmentViewModel
            {
                TaskId = task.TaskId,
                TaskName = task.TaskName,
                TaskDescription = task.Description,
                OjtId = task.OjtId,
                StartDate = task.StartDate,
                DueDate = task.DueDate,
                TaskStatus = task.Status,
                ProgressComments = task.ProgressMonitorings?.FirstOrDefault()?.Comments,
                ProgressCreatedDate = task.ProgressMonitorings?.FirstOrDefault()?.CreatedDate,
                AvailableOjts = _context.Ojt.ToList(),
                Assignments = task.Assignments.Select(a => new AssignmentViewModel
                {
                    AssignmentId = a.AssignmentId,
                    Description = a.Description,
                    Status = a.Status
                }).ToList()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, TaskAssignmentViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                viewModel.AvailableOjts = _context.Ojt.ToList(); // Repopulate OJTs on failure
                return View(viewModel);
            }

            var task = _context.Tasks.Include(t => t.Assignments).FirstOrDefault(t => t.TaskId == id);
            if (task == null)
            {
                return NotFound(); // Return 404 if task not found
            }

            // Update task
            task.TaskName = viewModel.TaskName;
            task.Description = viewModel.TaskDescription;
            task.OjtId = viewModel.OjtId;
            task.StartDate = viewModel.StartDate;
            task.DueDate = viewModel.DueDate;
            task.Status = viewModel.TaskStatus;
            _context.Tasks.Update(task);

            // Handle assignments (update existing and add new ones)
            foreach (var assignment in viewModel.Assignments)
            {
                if (assignment.AssignmentId == 0)
                {
                    // New assignment
                    var newAssignment = new Assignment
                    {
                        TaskId = task.TaskId,
                        Description = assignment.Description,
                        Status = assignment.Status
                    };
                    // Set the assignment status to 100% (completed)
                   
                    _context.Assignment.Add(newAssignment);
                }
                else
                {
                    // Update existing assignment
                    var existingAssignment = _context.Assignment.FirstOrDefault(a => a.AssignmentId == assignment.AssignmentId);
                    if (existingAssignment != null)
                    {
                        existingAssignment.Description = assignment.Description;
                        existingAssignment.Status = assignment.Status;
                        // Set the assignment status to 100% (completed)
                       
                        _context.Assignment.Update(existingAssignment);
                    }
                }
            }

            // Handle progress monitoring (update or add new)
            var progressMonitoring = _context.ProgressMonitoring.FirstOrDefault(p => p.TaskId == id);
            if (progressMonitoring == null)
            {
                progressMonitoring = new ProgressMonitoring
                {
                    TaskId = task.TaskId,
                    Comments = viewModel.ProgressComments,
                    CreatedDate = viewModel.ProgressCreatedDate
                };
                _context.ProgressMonitoring.Add(progressMonitoring);
            }
            else
            {
                progressMonitoring.Comments = viewModel.ProgressComments;
                progressMonitoring.CreatedDate = viewModel.ProgressCreatedDate;
                _context.ProgressMonitoring.Update(progressMonitoring);
            }

            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Complete(int id)
        {
            var assignment = await _context.Assignment.FindAsync(id);
            if (assignment == null)
            {
                return NotFound();
            }

            // Set the assignment status to 100% (completed)
            assignment.Status = 100;

            try
            {
                _context.Update(assignment);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AssignmentExists(assignment.AssignmentId))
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



        //INCOMPLETE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Incomplete(int id)
        {
            var assignment = await _context.Assignment.FindAsync(id);
            if (assignment == null)
            {
                return NotFound();
            }

            // Set the assignment status to 0% (incompleted)
            assignment.Status = 0;

            try
            {
                _context.Update(assignment);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AssignmentExists(assignment.AssignmentId))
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
        private bool AssignmentExists(int id)
        {
            return _context.Assignment.Any(e => e.AssignmentId == id);
        }
        public IActionResult Index()
        {
            // Eager load Assignments and ProgressMonitorings using Include and ThenInclude
            var tasks = _context.Tasks
                .Include(t => t.Assignments)
                .Include(t => t.Ojt)
                .Include(t => t.ProgressMonitorings)
                .ToList();

            // Update progress and status for each task
            foreach (var task in tasks)
            {
                decimal completedAssignments = 0;
                int totalAssignments = task.Assignments.Count(); // Count total assignments for the task

                foreach (var assignment in task.Assignments)
                {
                    // Assuming 'Status' is a percentage value between 0 and 100
                    if (assignment.Status == 100) // Assignment is completed
                    {
                        completedAssignments += 1; // Add 1 for each completed assignment
                    }
                }

                // If there are assignments, calculate the progress
                if (totalAssignments > 0)
                {
                    // Progress is the percentage of completed assignments
                    decimal progressPerTask = (completedAssignments / totalAssignments) * 100;
                    task.Progress = Convert.ToInt32(progressPerTask); // Update progress as an integer

                    // Update task status based on the new progress value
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

                // Update the task in the database
                _context.Tasks.Update(task);
            }

            // Save all changes to the database
            _context.SaveChanges();

            return View(tasks);
        }

        // GET: Task/Details/5
        public IActionResult Details(int id)
        {
            // Fetch the task, assignment, and progress monitoring using a single query if possible
            var task = _context.Tasks
                               .Include(t => t.Assignments)
                               .Include(t => t.ProgressMonitorings)
                               .FirstOrDefault(t => t.TaskId == id);

            if (task == null)
            {
                return NotFound();
            }

            var assignment = _context.Assignment.FirstOrDefault(a => a.TaskId == id);
            var progressMonitoring = _context.ProgressMonitoring.FirstOrDefault(p => p.TaskId == id);

            var viewModel = new TaskAssignmentViewModel
            {
                TaskId = task.TaskId,
                TaskName = task.TaskName,
                TaskDescription = task.Description,
                OjtId = task.OjtId,
                StartDate = task.StartDate,
                DueDate = task.DueDate,
                TaskStatus = task.Status,

                // Assignment details (nullable if missing)
                AssignmentId = assignment?.AssignmentId ?? 0,
                AssignmentDescription = assignment?.Description,
                AssignmentStatus = assignment?.Status ?? 0,

                // Progress monitoring details (nullable if missing)
                ProgressMonitoringId = progressMonitoring?.ProgressMonitoringId ?? 0,
                ProgressComments = progressMonitoring?.Comments,
                ProgressCreatedDate = progressMonitoring?.CreatedDate,

                AvailableOjts = _context.Ojt.ToList() // Fetch available OJTs for display
            };

            return View(viewModel); // Pass the view model to the view
        }

    }
}
