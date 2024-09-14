//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Rendering;
//using Microsoft.EntityFrameworkCore;
//using OjtTimeSheetMonitoringSystem.Data;
//using OjtTimeSheetMonitoringSystem.Helpers;
//using OjtTimeSheetMonitoringSystem.Models;

//namespace OjtTimeSheetMonitoringSystem.Controllers
//{
//    public class TasksController : Controller
//    {
//        private readonly OjtTimeSheetMonitoringSystemContext _context;

//        public TasksController(OjtTimeSheetMonitoringSystemContext context)
//        {
//            _context = context;
//        }

//        // GET: Tasks
//        public async Task<IActionResult> Index()
//        {
//            //var ojtTimeSheetMonitoringSystemContext = _context.Tasks.Include(t => t.Ojt);
//            //var model_view = await ojtTimeSheetMonitoringSystemContext.ToListAsync();


//            //var ojtTimeSheetMonitoringSystemContext2 = _context.Assignment.Include(a => a.Tasks);
//            //var assignment_task = await ojtTimeSheetMonitoringSystemContext2.ToListAsync();

//            //foreach(var item in model_view)
//            //{
//            //    decimal total_progress = 0;
//            //    int total_assignment = 0;

//            //    foreach(var item2 in assignment_task)
//            //    {
//            //        var status = item2.Status;

//            //        if(item.TaskId == item2.TaskId)
//            //        {
//            //            decimal _status =  status / 100;
//            //            total_progress += _status;
//            //        }

//            //        total_assignment++;
//            //    }

//            //    decimal new_total_progress =(total_progress / total_assignment) * 100;
//            //    item.Progress = new_total_progress.ToString();

//            //    if (new_total_progress == 0)
//            //        item.Status = 0;
//            //    else if (new_total_progress > 0 && new_total_progress < 99)
//            //        item.Status = 1;
//            //    else if (new_total_progress == 100)
//            //        item.Status = 2;

//            //}

//            //return View(await ojtTimeSheetMonitoringSystemContext.ToListAsync());


//            // Fetch tasks with related OJT data
//            var ojtTimeSheetMonitoringSystemContext = _context.Tasks.Include(t => t.Ojt);
//            var model_view = await ojtTimeSheetMonitoringSystemContext.ToListAsync();

//            // Fetch assignments with related Tasks data
//            var ojtTimeSheetMonitoringSystemContext2 = _context.Assignment.Include(a => a.Tasks);
//            var assignment_task = await ojtTimeSheetMonitoringSystemContext2.ToListAsync();


//            // Update progress and status for each task
//            foreach (var task in model_view)
//            {
//                decimal completed_assignment = 0;
//                int total_assignment = 0;

//                foreach (var assignment in assignment_task)
//                {
//                    if (task.TaskId == assignment.TaskId)
//                    {
//                        // Assuming 'Status' is a percentage value between 0 and 100
//                        decimal status_percentage = assignment.Status; // Convert status to decimal
//                        completed_assignment += status_percentage;
//                        total_assignment++;
//                    }
//                }

//                if (total_assignment > 0)
//                {
//                    decimal progress_per_task = (completed_assignment / total_assignment);
//                    task.Progress = progress_per_task.ToString(); // Update progress
                   
//                    // Update task status based on the new progress value
//                    if (progress_per_task == 0)
//                        task.Status = 0; // New
//                    else if (progress_per_task > 0 && progress_per_task < 100)
//                        task.Status = 1; // In Progress
//                    else if (progress_per_task == 100)
//                        task.Status = 2; // Completed
//                }
//            }

//            // Save changes to the database
//            await _context.SaveChangesAsync();

//            // Return the updated list of tasks to the view
//            return View(await ojtTimeSheetMonitoringSystemContext.ToListAsync());

//        }
    


//        // GET: Tasks/Details/5
//        public async Task<IActionResult> Details(int? id)
//        {
//            if (id == null)
//            {
//                return NotFound();
//            }

//            var tasks = await _context.Tasks
//                .Include(t => t.Ojt)
//                .FirstOrDefaultAsync(m => m.TaskId == id);
//            if (tasks == null)
//            {
//                return NotFound();
//            }

//            return View(tasks);
//        }

//        // GET: Tasks/Create
//        public IActionResult Create()
//        {
//            ViewData["OjtId"] = new SelectList(_context.Ojt, "OjtId", "FullName");
//            return View();
//        }

//        // POST: Tasks/Create
//        // To protect from overposting attacks, enable the specific properties you want to bind to.
//        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create([Bind("TaskId,TaskName,Description,OjtId,StartDate,DueDate,Status")] Tasks tasks)
//        {
//            if (ModelState.IsValid)
//            {
//                // Set initial status to New
//                tasks.Status = (int)StatusHelper.TaskStatus.New;
//                tasks.Progress = "0";


//                // Add the new task to the context
//                _context.Add(tasks);
//                await _context.SaveChangesAsync();

//                // Redirect to the task list or another appropriate page
//                return RedirectToAction(nameof(Index));
//            }

//            // If model state is invalid, return to the Create view with current data
//            ViewData["OjtId"] = new SelectList(_context.Ojt, "OjtId", "FullName", tasks.OjtId);
//            return View(tasks);
//        }





//        // GET: Tasks/Edit/5
//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id == null)
//            {
//                return NotFound();
//            }

//            var tasks = await _context.Tasks.FindAsync(id);
//            if (tasks == null)
//            {
//                return NotFound();
//            }
//            ViewData["OjtId"] = new SelectList(_context.Ojt, "OjtId", "FullName", tasks.OjtId);
//            return View(tasks);
//        }

//               // POST: Tasks/Edit/5
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id, [Bind("TaskId,TaskName,Description,OjtId,StartDate,DueDate,Status,Progress")] Tasks tasks)
//        {
//            if (id != tasks.TaskId)
//            {
//                return NotFound();
//            }

//            if (ModelState.IsValid)
//            {
//                try
//                {

//                    _context.Update(tasks);
//                    await _context.SaveChangesAsync();
//                }
//                catch (DbUpdateConcurrencyException)
//                {
//                    if (!TasksExists(tasks.TaskId))
//                    {
//                        return NotFound();
//                    }
//                    else
//                    {
//                        throw;
//                    }
//                }
//                return RedirectToAction(nameof(Index));
//            }

//            ViewData["OjtId"] = new SelectList(_context.Ojt, "OjtId", "FullName", tasks.OjtId);
//            return View(tasks);
//}

//        // GET: Tasks/Delete/5
//        public async Task<IActionResult> Delete(int? id)
//        {
//            if (id == null)
//            {
//                return NotFound();
//            }

//            var tasks = await _context.Tasks
//                .Include(t => t.Ojt)
//                .FirstOrDefaultAsync(m => m.TaskId == id);
//            if (tasks == null)
//            {
//                return NotFound();
//            }

//            return View(tasks);
//        }

//        // POST: Tasks/Delete/5
//        [HttpPost, ActionName("Delete")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteConfirmed(int id)
//        {
//            var tasks = await _context.Tasks.FindAsync(id);
//            if (tasks != null)
//            {
//                _context.Tasks.Remove(tasks);
//            }

//            await _context.SaveChangesAsync();
//            return RedirectToAction(nameof(Index));
//        }

//        private bool TasksExists(int id)
//        {
//            return _context.Tasks.Any(e => e.TaskId == id);
//        }
//    }
//}
