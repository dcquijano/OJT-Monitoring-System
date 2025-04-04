using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OjtTimeSheetMonitoringSystem.Data;
using OjtTimeSheetMonitoringSystem.Services;
using Microsoft.Extensions.Options;
using System.Configuration;

namespace OjtTimeSheetMonitoringSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            var emailConfig = builder.Configuration.GetSection("EmailSettings").Get<EmailSettings>();
            builder.Services.AddScoped<IEmailSender>(provider => new EmailService(
                emailConfig.SmtpServer,
                emailConfig.SmtpPort,
                emailConfig.SmtpUser,
                emailConfig.SmtpPassword,
                emailConfig.EnableSsl
            ));

            builder.Services.AddDbContext<OjtTimeSheetMonitoringSystemContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("OjtTimeSheetMonitoringSystemContext") ?? throw new InvalidOperationException("Connection string 'OjtTimeSheetMonitoringSystemContext' not found.")));

            // In Program.cs or Startup.cs
            builder.Services.AddScoped<EmailHelper>();

            builder.Services.AddScoped<IAttendanceService, AttendanceService>();
            builder.Services.AddSession(); // Register session if not already done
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

            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.AccessDeniedPath = "/Account/AccessDenied";
            });

            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
                options.AddPolicy("OjtOnly", policy => policy.RequireRole("Ojt"));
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
                pattern: "{controller=Attendances}/{action=AttendanceCheck}/{id?}");

            app.Run();



        }
        public class EmailSettings
        {
            public string SmtpServer { get; set; }
            public int SmtpPort { get; set; }
            public string SmtpUser { get; set; }
            public string SmtpPassword { get; set; }
            public bool EnableSsl { get; set; }

        }
    }
}
