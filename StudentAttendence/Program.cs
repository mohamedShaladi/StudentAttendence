using Microsoft.EntityFrameworkCore;
using StudentAttendence.Components;
using StudentAttendence.Infrastructure.Data;
using StudentAttendence.Infrastructure.Repositories;
using StudentAttendence.Application.Services;
using StudentAttendence.Domain.Entities;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Configure Entity Framework Core with PostgreSQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

// Register Repository
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// Register Services
builder.Services.AddScoped<IFacultyMemberService, FacultyMemberService>();
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<ISubjectService, SubjectService>();
builder.Services.AddScoped<ITermService, TermService>();
builder.Services.AddScoped<ISubjectTermService, SubjectTermService>();
builder.Services.AddScoped<IRoomService, RoomService>();
builder.Services.AddScoped<ITermScheduleService, TermScheduleService>();
builder.Services.AddScoped<IScheduledLectureService, ScheduledLectureService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<CurrentUserState>();

var app = builder.Build();

// Apply migrations
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var logger = services.GetRequiredService<ILogger<Program>>();
        
        logger.LogInformation("Checking database connection...");
        
        // Check if database exists and if migrations are needed
        if (await context.Database.CanConnectAsync())
        {
            var pendingMigrations = await context.Database.GetPendingMigrationsAsync();
            if (pendingMigrations.Any())
            {
                logger.LogInformation("Applying pending migrations...");
                await context.Database.MigrateAsync();
                logger.LogInformation("Database migrations applied successfully.");
            }
            else
            {
                logger.LogInformation("Database is up to date.");
            }
        }
        else
        {
            logger.LogInformation("Database does not exist. Creating database and applying migrations...");
            await context.Database.MigrateAsync();
            logger.LogInformation("Database created and migrations applied successfully.");
        }

        await LectureAttendanceSchemaEnsurer.EnsureAsync(context, logger);

        // Seed Admin User
        if (!await context.Managers.AnyAsync())
        {
            context.Managers.Add(new Manager
            {
                Username = "admin",
                PasswordHash = "123456",
                CreatedAt = DateTime.UtcNow
            });
            await context.SaveChangesAsync();
            logger.LogInformation("Default admin user seeded.");
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while applying migrations.");
        logger.LogError($"Error details: {ex.Message}");
        logger.LogError($"Stack trace: {ex.StackTrace}");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

if (app.Environment.IsDevelopment())
{
    var lanIps = System.Net.Dns.GetHostAddresses(System.Net.Dns.GetHostName())
        .Where(a => a.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork
            && !System.Net.IPAddress.IsLoopback(a)
            && !a.ToString().StartsWith("169.254."))
        .Select(a => a.ToString())
        .Distinct()
        .ToList();

    var startupLogger = app.Services.GetRequiredService<ILogger<Program>>();
    startupLogger.LogInformation("=== Access from your phone (same Wi-Fi) ===");
    foreach (var ip in lanIps)
    {
        startupLogger.LogInformation("  https://{Ip}:7146  (recommended — QR camera)", ip);
        startupLogger.LogInformation("  http://{Ip}:5210", ip);
    }
    if (lanIps.Count == 0)
        startupLogger.LogInformation("  (could not detect LAN IP — check ipconfig)");
    startupLogger.LogInformation("============================================");
}

app.Run();
