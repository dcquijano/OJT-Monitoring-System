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
            // Ensure model state is valid
            if (!ModelState.IsValid)
            {
                // Repopulate available OJTs in case of form validation failure
                viewModel.AvailableOjts = _context.Ojt.ToList();
                return View(viewModel);
            }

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
                Progress = task.Progress,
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
            if (!ModelState.IsValid)
            {
                // Repopulate the OJT dropdown list and assignments in case of validation error
                viewModel.AvailableOjts = _context.Ojt.ToList();
                return View(viewModel);
            }

            // Get the task including assignments and progress monitoring data
            var task = _context.Tasks
                .Include(t => t.Assignments)
                .Include(t => t.ProgressMonitorings)
                .FirstOrDefault(t => t.TaskId == id);

            if (task == null)
            {
                return NotFound(); // Return 404 if task not found
            }

            // Update task details
            task.TaskName = viewModel.TaskName;
            task.Description = viewModel.TaskDescription;
            task.OjtId = viewModel.OjtId;
            task.StartDate = viewModel.StartDate;
            task.DueDate = viewModel.DueDate;
            task.Status = viewModel.TaskStatus;
            task.Progress = viewModel.Progress;

            // Handle progress monitoring
            var progressMonitoring = task.ProgressMonitorings.FirstOrDefault();
            if (progressMonitoring == null)
            {
                // Create a new progress monitoring if it doesn't exist
                progressMonitoring = new ProgressMonitoring
                {
                    TaskId = task.TaskId,
                    Comments = viewModel.ProgressComments,
                    CreatedDate = DateTime.Now // Set the current date
                };
                _context.ProgressMonitoring.Add(progressMonitoring);
            }
            else
            {
                // Update existing progress monitoring
                progressMonitoring.Comments = viewModel.ProgressComments;
                progressMonitoring.CreatedDate = DateTime.Now; // Update the date
                _context.ProgressMonitoring.Update(progressMonitoring);
            }

            // Handle assignments (update existing, add new, and remove flagged ones)
            foreach (var assignment in viewModel.Assignments)
            {
                if (assignment.IsRemoved)
                {
                    // Find and remove the assignment
                    var assignmentToRemove = _context.Assignments.Find(assignment.AssignmentId);
                    if (assignmentToRemove != null)
                    {
                        _context.Assignments.Remove(assignmentToRemove);
                    }
                }
                else if (assignment.AssignmentId == 0)
                {
                    // New assignment
                    var newAssignment = new Assignment
                    {
                        TaskId = task.TaskId,
                        Description = assignment.Description,
                        Status = assignment.Status
                    };
                    _context.Assignments.Add(newAssignment);
                }
                else
                {
                    // Update existing assignment
                    var existingAssignment = _context.Assignments.FirstOrDefault(a => a.AssignmentId == assignment.AssignmentId);
                    if (existingAssignment != null)
                    {
                        existingAssignment.Description = assignment.Description;
                        existingAssignment.Status = assignment.Status;
                        _context.Assignments.Update(existingAssignment);
                    }
                }
            }

            _context.Tasks.Update(task);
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
              .ToList();  // Set a breakpoint here to inspect the data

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

        public IActionResult Details(int id)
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
                Progress = task.Progress,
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


    }
}
