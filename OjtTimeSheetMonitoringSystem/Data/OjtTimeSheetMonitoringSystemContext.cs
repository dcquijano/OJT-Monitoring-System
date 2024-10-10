using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using OjtTimeSheetMonitoringSystem.Models;
using OjtTimeSheetMonitoringSystem.ViewModels;
using static OjtTimeSheetMonitoringSystem.Models.Criteria;

namespace OjtTimeSheetMonitoringSystem.Data
{
    public class OjtTimeSheetMonitoringSystemContext : DbContext
    {
        public OjtTimeSheetMonitoringSystemContext (DbContextOptions<OjtTimeSheetMonitoringSystemContext> options)
            : base(options)
        {
        }

        public DbSet<School> School { get; set; }
        public DbSet<Ojt> Ojt { get; set; }
        public DbSet<Attendance> Attendance { get; set; }
        public DbSet<Tasks> Tasks { get; set; }
        public DbSet<Assignment> Assignment { get; set; }
        public DbSet<Assignment> Assignments { get; set; }
        public DbSet<ProgressMonitoring> ProgressMonitoring { get; set; }
        public DbSet<OjtTimeSheetMonitoringSystem.Models.Criteria> Criteria { get; set; } = default!;
        public DbSet<OjtTimeSheetMonitoringSystem.Models.SubCriteria> SubCriteria { get; set; } = default!;
        public DbSet<OjtTimeSheetMonitoringSystem.Models.Evaluation> Evaluation { get; set; } = default!;
        public DbSet<Evaluation> Evaluations { get; set; }
        public DbSet<OjtTimeSheetMonitoringSystem.Models.EvaluationCriteria> EvaluationCriteria { get; set; } = default!;

       

        // If Criteria is not defined yet, define it as well
        public DbSet<Criteria> Criterias { get; set; }
        public DbSet<SubCriteria> SubCriterias { get; set; }
        public DbSet<EvaluationCriteria> EvaluationCriterias { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Set up cascading rules for EvaluationCriteria entity
            modelBuilder.Entity<EvaluationCriteria>()
                .HasOne(e => e.Criteria)
                .WithMany(c => c.EvaluationCriterias)
                .HasForeignKey(e => e.CriteriaId)
                .OnDelete(DeleteBehavior.Restrict); // Cascade delete for Criteria

            modelBuilder.Entity<EvaluationCriteria>()
                .HasOne(e => e.Evaluation)
                .WithMany(ev => ev.EvaluationCriterias)
                .HasForeignKey(e => e.EvaluationId)
                .OnDelete(DeleteBehavior.Restrict); // No cascade for Evaluation to avoid cycle
        }


    }
}
