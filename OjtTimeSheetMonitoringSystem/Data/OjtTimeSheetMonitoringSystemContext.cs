using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OjtTimeSheetMonitoringSystem.Helpers;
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
        public DbSet<EmailVerification> EmailVerifications { get; set; }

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

        public DbSet<OjtTimeSheetMonitoringSystem.Models.SubCriteriaScore> SubCriteriaScore { get; set; } = default!;

        public DbSet<OjtTimeSheetMonitoringSystem.Models.Admin> Admin { get; set; } = default!;
        public DbSet<OjtTimeSheetMonitoringSystem.Models.UserRole> UserRole { get; set; } = default!;

        public DbSet<OjtTimeSheetMonitoringSystem.Models.PushSubscription> PushSubscriptions { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure relationships for Evaluation
            modelBuilder.Entity<Evaluation>()
                .HasMany(e => e.EvaluationCriteria)
                .WithOne(ec => ec.Evaluation)
                .HasForeignKey(ec => ec.EvaluationId)
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete for Evaluation

            // Configure relationships for SubCriteria
            modelBuilder.Entity<SubCriteria>()
                .HasOne(sc => sc.Criteria)
                .WithMany(c => c.SubCriteria)
                .HasForeignKey(sc => sc.CriteriaId);



            // Ensure Criteria relationship
            modelBuilder.Entity<EvaluationCriteria>()
                .HasOne(ec => ec.Criteria)
                .WithMany(c => c.EvaluationCriteria)
                .HasForeignKey(ec => ec.CriteriaId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent cascading delete for Criteria to avoid multiple paths
                                                    // Configure Tasks to ignore ProgressMonitorings for foreign key purposes


            // Seed UserRole data
            modelBuilder.Entity<UserRole>().HasData(
                new UserRole { UserRoleId = 1, UserRoleName = "Admin" },
                new UserRole { UserRoleId = 2, UserRoleName = "Ojt" }
            );

            // Use BCrypt to hash the password
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword("dariuski18");

            // Seed Admin data with the default user and hashed password
            modelBuilder.Entity<Admin>().HasData(
                new Admin
                {
                    AdminId = 1,  // You can set any value for AdminId here
                    FullName = "Darius Cumpio",
                    EmailAddress = "dariuscumpio@gmail.com",
                    Password = hashedPassword,  // Storing the hashed password
                    UserRoleId = 1  // Linking the Admin to the 'Admin' role
                }
            );




        }




    }


}
