using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using OjtTimeSheetMonitoringSystem.Models;

namespace OjtTimeSheetMonitoringSystem.Data
{
    public class OjtTimeSheetMonitoringSystemContext : DbContext
    {
        public OjtTimeSheetMonitoringSystemContext (DbContextOptions<OjtTimeSheetMonitoringSystemContext> options)
            : base(options)
        {
        }

        public DbSet<OjtTimeSheetMonitoringSystem.Models.School> School { get; set; } = default!;
        public DbSet<OjtTimeSheetMonitoringSystem.Models.Ojt> Ojt { get; set; } = default!;
        public DbSet<OjtTimeSheetMonitoringSystem.Models.Attendance> Attendance { get; set; } = default!;
        public DbSet<OjtTimeSheetMonitoringSystem.Models.Tasks> Tasks { get; set; } = default!;
        public DbSet<OjtTimeSheetMonitoringSystem.Models.Assignment> Assignment { get; set; } = default!;
        public DbSet<OjtTimeSheetMonitoringSystem.Models.ProgressMonitoring> ProgressMonitoring { get; set; } = default!;
    }
}
