using MedxStudio.Data;
using MedxStudio.Services.Interfaces;
using MedxStudio.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

namespace MedxStudio.Extension
{
    public static class ServiceCollectionExtensions
    {
        
        
            public static IServiceCollection AddHospitalServices(this IServiceCollection services,
                IConfiguration configuration)
            {
                // Database
                services.AddDbContext<HospitalContext>(options =>
                    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

                // Business Services
                services.AddScoped<IAdministrationService, AdministrationService>();
                services.AddScoped<IPatientManagementService, PatientManagementService>();
                services.AddScoped<IPatientCareService, PatientCareService>();
                services.AddScoped<IDoctorPatientService, DoctorPatientService>();
                services.AddScoped<ICustomAuthenticationService, CustomAuthenticationService>();
                services.AddScoped<INotificationService, NotificationService>();

                return services;
            }

            public static IServiceCollection AddHospitalAuthentication(this IServiceCollection services)
            {
                services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                    .AddCookie(options =>
                    {
                        options.LoginPath = "/Account/Login";
                        options.AccessDeniedPath = "/Account/AccessDenied";
                        options.ExpireTimeSpan = TimeSpan.FromHours(8);
                        options.SlidingExpiration = true;
                    });

                services.AddAuthorization(options =>
                {
                    options.AddPolicy("Administrator", policy => policy.RequireRole("Administrator"));
                    options.AddPolicy("WardAdmin", policy => policy.RequireRole("Ward Admin"));
                    options.AddPolicy("Doctor", policy => policy.RequireRole("Doctor"));
                    options.AddPolicy("Nurse", policy => policy.RequireRole("Nurse"));
                    options.AddPolicy("NursingSister", policy => policy.RequireRole("Nursing Sister"));
                    options.AddPolicy("MedicalStaff", policy =>
                        policy.RequireRole("Doctor", "Nurse", "Nursing Sister"));
                    options.AddPolicy("AdminOrWardAdmin", policy =>
                        policy.RequireRole("Administrator", "Ward Admin"));
                });

                return services;
            }
        
    }
}
