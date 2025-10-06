using MedxStudio.Data;
using MedxStudio.Extension;
using MedxStudio.MIDDLERWARE;
using MedxStudio.Services;
using MedxStudio.Services.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddHospitalServices(builder.Configuration);

builder.Services.AddControllersWithViews();


//builder.Services.AddHospitalAuthentication();



// Add services to the container
builder.Services.AddDbContext<HospitalContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
    });

// Add Authorization
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Administrator", policy => policy.RequireRole("Administrator"));
    options.AddPolicy("WardAdmin", policy => policy.RequireRole("Ward Admin"));
    options.AddPolicy("Doctor", policy => policy.RequireRole("Doctor"));
    options.AddPolicy("Nurse", policy => policy.RequireRole("Nurse"));
    options.AddPolicy("NursingSister", policy => policy.RequireRole("Nursing Sister"));
    options.AddPolicy("MedicalStaff", policy => policy.RequireRole("Doctor", "Nurse", "Nursing Sister"));
});

// Register Services
builder.Services.AddScoped<IAdministrationService, AdministrationService>();
builder.Services.AddScoped<IPatientManagementService, PatientManagementService>();
builder.Services.AddScoped<IPatientCareService, PatientCareService>();
builder.Services.AddScoped<IDoctorPatientService, DoctorPatientService>();
builder.Services.AddScoped<ICustomAuthenticationService, CustomAuthenticationService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
// Temporarily disabled new services to fix compilation
// builder.Services.AddScoped<IMedicalAidEligibilityService, MedicalAidEligibilityService>();
// builder.Services.AddScoped<IMedicationWholesalerService, MedicationWholesalerService>();

// Add HttpClient for API calls
// builder.Services.AddHttpClient<IMedicalAidEligibilityService, MedicalAidEligibilityService>();
// builder.Services.AddHttpClient<IMedicationWholesalerService, MedicationWholesalerService>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Seed the database
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<HospitalContext>();
    var serviceProvider = scope.ServiceProvider;
    await DbInitializer.SeedAsync(context, serviceProvider);
}


 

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

// Add audit middleware
app.UseMiddleware<AuditMiddleware>();
app.UseAuthentication();
app.UseAuthorization();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// API routes
app.MapControllerRoute(
    name: "api",
    pattern: "api/{controller}/{action=Index}/{id?}");

app.Run();
