using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OjtTimeSheetMonitoringSystem.Data;
using OjtTimeSheetMonitoringSystem.Models;
using OjtTimeSheetMonitoringSystem.ViewModels;

namespace OjtTimeSheetMonitoringSystem.Controllers
{
    public class TaskControllers : Controller
    {
        private readonly OjtTimeSheetMonitoringSystemContext _context;

        public TaskControllers(OjtTimeSheetMonitoringSystemContext context)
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

        // POST: Task/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(TaskAssignmentViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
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

                // Create the assignment
                var assignment = new Assignment
                {
                    TaskId = task.TaskId,
                    Description = viewModel.AssignmentDescription,
                    Status = viewModel.AssignmentStatus
                };

                _context.Assignment.Add(assignment);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            return View(viewModel);
        }

        // GET: Task/Edit/5
        public IActionResult Edit(int id)
        {
            var task = _context.Tasks.FirstOrDefault(t => t.TaskId == id);
            var assignment = _context.Assignment.FirstOrDefault(a => a.TaskId == id);
            var progressMonitoring = _context.ProgressMonitoring.FirstOrDefault(p => p.TaskId == id);

            if (task == null || assignment == null || progressMonitoring == null)
            {
                return NotFound();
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

                AssignmentId = assignment.AssignmentId,
                AssignmentDescription = assignment.Description,
                AssignmentStatus = assignment.Status,

                ProgressMonitoringId = progressMonitoring.ProgressMonitoringId,
                ProgressComments = progressMonitoring.Comments,
                ProgressCreatedDate = progressMonitoring.CreatedDate,

                AvailableOjts = _context.Ojt.ToList() // Fetch available OJTs for assignment
            };

            return View(viewModel);
        }

        // POST: Task/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, TaskAssignmentViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var task = _context.Tasks.FirstOrDefault(t => t.TaskId == id);
                var assignment = _context.Assignment.FirstOrDefault(a => a.AssignmentId == viewModel.AssignmentId);
                var progressMonitoring = _context.ProgressMonitoring.FirstOrDefault(p => p.ProgressMonitoringId == viewModel.ProgressMonitoringId);

                if (task == null || assignment == null || progressMonitoring == null)
                {
                    return NotFound();
                }

                // Update task details
                task.TaskName = viewModel.TaskName;
                task.Description = viewModel.TaskDescription;
                task.OjtId = viewModel.OjtId;
                task.StartDate = viewModel.StartDate;
                task.DueDate = viewModel.DueDate;
                task.Status = viewModel.TaskStatus;

                _context.Tasks.Update(task);

                // Update assignment details
                assignment.Description = viewModel.AssignmentDescription;
                assignment.Status = viewModel.AssignmentStatus;

                _context.Assignment.Update(assignment);

                // Update progress monitoring
                progressMonitoring.Comments = viewModel.ProgressComments;
                progressMonitoring.CreatedDate = viewModel.ProgressCreatedDate;

                _context.ProgressMonitoring.Update(progressMonitoring);

                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            return View(viewModel);
        }

        // GET: Task/Index
        public IActionResult Index()
        {
            // Eager load Assignments and ProgressMonitorings using Include and ThenInclude
            var tasks = _context.Tasks
                .Include(t => t.Assignments)
                .Include(t => t.Ojt)
                .Include(t => t.ProgressMonitorings)
                .ToList();

            return View(tasks);
        }
    }
}
