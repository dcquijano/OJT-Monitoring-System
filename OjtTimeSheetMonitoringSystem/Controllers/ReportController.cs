using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OjtTimeSheetMonitoringSystem.Data;
using OjtTimeSheetMonitoringSystem.ViewModels;

namespace OjtTimeSheetMonitoringSystem.Controllers
{
    public class ReportController : Controller
    {
        private readonly OjtTimeSheetMonitoringSystemContext _context;

        public ReportController(OjtTimeSheetMonitoringSystemContext context)
        {
            _context = context;
        }

        //FOR OJT TASK ASSIGNMENT
        [Authorize(Roles = "Admin")]
        public IActionResult TaskAssignment()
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


        //FOR REPORT OJT ATTEDANCE
        [Authorize(Roles = "Admin")]
        public  async Task<IActionResult> Attendance()
        {
            var ojtTimeSheetMonitoringSystemContext = _context.Attendance.Include(a => a.Ojt);
            return View(await ojtTimeSheetMonitoringSystemContext.ToListAsync());
        }


        //FOR REPORT OJT EVALUATION
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> OJT_Evaluation()
        {
            // Fetch evaluation criteria including criteria, sub-criteria, and evaluations
            var evaluationCriteriaList = await _context.EvaluationCriteria
                .Include(ec => ec.Criteria)
                    .ThenInclude(c => c.SubCriteria)
                .Include(ec => ec.Evaluation)
                    .ThenInclude(e => e.Ojt)
                .Include(ec => ec.SubCriteriaScore) // Include the related SubCriteriaScore entries
                .ToListAsync();

            // Transform data into view models
            var viewModelList = evaluationCriteriaList
                .GroupBy(ec => ec.Evaluation.Ojt.FullName)
                .Select(group => new EvaluationCriteriaViewModel
                {
                    FullName = group.Key,
                    CriteriaList = group.Select(ec => new CriteriaViewModel
                    {
                        CriteriaId = ec.CriteriaId ?? 0,
                        CriteriaName = ec.Criteria?.CriteriaName ?? "N/A",
                        SubCriteriaList = ec.Criteria?.SubCriteria.Select(sc => new SubCriteriaViewModel
                        {
                            SubCriteriaId = sc.SubCriteriaId,
                            Description = sc.Description,
                            // Fetch scores from the SubCriteriaScore model for this specific SubCriteria and EvaluationCriteria
                            SubCriteriaScores = ec.SubCriteriaScore
                                .Where(score => score.SubCriteriaId == sc.SubCriteriaId)
                                .Select(score => new SubCriteriaScoreViewModel
                                {
                                    SubCriteriaScoreId = score.SubCriteriaScoreId,
                                    EvaluationCriteriaId = score.EvaluationCriteriaId ?? 0,
                                    SubCriteriaId = score.SubCriteriaId ?? 0,
                                    Score = score.Score ?? 0
                                }).ToList()
                        }).ToList() ?? new List<SubCriteriaViewModel>(),
                        Comment = ec.Comment ?? "No comment"
                    }).ToList(),
                    Comment = group.FirstOrDefault()?.Comment ?? "No comment",

                    // Calculate Overall Average for each evaluation group
                    OverAllAverage = (float?)group
                        .SelectMany(ec => ec.SubCriteriaScore)
                        .Where(score => score.Score.HasValue)
                        .Average(score => score.Score.Value)
                }).ToList();

            return View(viewModelList);
        }
    }
}
