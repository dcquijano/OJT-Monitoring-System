using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OjtTimeSheetMonitoringSystem.Data;
using OjtTimeSheetMonitoringSystem.Services;
namespace OjtTimeSheetMonitoringSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddDbContext<OjtTimeSheetMonitoringSystemContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("OjtTimeSheetMonitoringSystemContext") ?? throw new InvalidOperationException("Connection string 'OjtTimeSheetMonitoringSystemContext' not found.")));

            builder.Services.AddScoped<IAttendanceService, AttendanceService>();

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            // Adding session services
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);  // You can adjust the time based on your requirements
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();
            app.UseSession();  // Activate session middleware

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Admins}/{action=Login}/{id?}");

            app.Run();
        }
    }
}
