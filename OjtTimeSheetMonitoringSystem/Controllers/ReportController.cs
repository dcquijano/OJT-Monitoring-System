using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OjtTimeSheetMonitoringSystem.Data;
using OjtTimeSheetMonitoringSystem.ViewModels;
using System.Security.Claims;

namespace OjtTimeSheetMonitoringSystem.Controllers
{
    public class ReportController : Controller
    {
        private readonly OjtTimeSheetMonitoringSystemContext _context;

        public ReportController(OjtTimeSheetMonitoringSystemContext context)
        {
            _context = context;
        }

        ////FOR OJT TASK ASSIGNMENT
        [Authorize(Roles = "Admin")]
        public IActionResult TaskAssignment()
        { 
        
            List<OjtTimeSheetMonitoringSystem.Models.Tasks> tasks;
            
                // Admin can see all tasks
                tasks = _context.Tasks
                    .Include(t => t.Assignments)
                    .ThenInclude(a => a.ProgressMonitorings)  // Access ProgressMonitorings through Assignments
                    .Include(t => t.Ojt)
                    .ToList();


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
                .GroupBy(ec => ec.Evaluation)
                .Select(group => new EvaluationCriteriaViewModel
                {
                    // Set the evaluation comment directly from the Evaluation entity
                    Comment = group.Key?.Comment ?? "No comment",
                    FullName = group.Key?.Ojt?.FullName ?? "N/A",
                    OjtId = group.Key?.OjtId,

                    CriteriaList = group.Select(ec => new CriteriaViewModel
                    {
                        CriteriaId = ec.CriteriaId ?? 0,
                        CriteriaName = ec.Criteria?.CriteriaName ?? "N/A",
                        SubCriteriaList = ec.Criteria?.SubCriteria.Select(sc => new SubCriteriaViewModel
                        {
                            SubCriteriaId = sc.SubCriteriaId,
                            Description = sc.Description,
                            SubCriteriaScores = ec.SubCriteriaScore
                                .Where(score => score.SubCriteriaId == sc.SubCriteriaId)
                                .Select(score => new SubCriteriaScoreViewModel
                                {
                                    SubCriteriaScoreId = score.SubCriteriaScoreId,
                                    EvaluationCriteriaId = score.EvaluationCriteriaId ?? 0,
                                    SubCriteriaId = score.SubCriteriaId ?? 0,
                                    Score = score.Score ?? 0
                                }).ToList()
                        }).ToList() ?? new List<SubCriteriaViewModel>()
                    }).ToList(),

                    // Calculate the overall average score for the evaluation group
                    OverAllAverage = (float?)group
                        .SelectMany(ec => ec.SubCriteriaScore)
                        .Where(score => score.Score.HasValue)
                        .Average(score => score.Score.Value)
                }).ToList();

            return View(viewModelList);
        }
    }
}
