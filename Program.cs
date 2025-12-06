using EVotingSystem.Data;
using EVotingSystem.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews()
    .AddRazorRuntimeCompilation(); // For development - hot reload

// Configure PostgreSQL Database (Supabase compatible)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register application services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IVotingService, VotingService>();
builder.Services.AddScoped<IElectionService, ElectionService>();
builder.Services.AddScoped<ICandidateService, CandidateService>();
builder.Services.AddScoped<IFileUploadService, FileUploadService>();
builder.Services.AddScoped<IResultsService, ResultsService>();
builder.Services.AddScoped<IAuditLogService, AuditLogService>();
builder.Services.AddScoped<IExportService, ExportService>();

// Configure Session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});

// Add HttpContextAccessor for accessing HttpContext in services
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// Seed database with default admin account
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var authService = services.GetRequiredService<IAuthService>();
        
        // Ensure database is created
        context.Database.EnsureCreated();
        
        // Check if admin exists, if not create default admin
        if (!context.Admins.Any())
        {
            var admin = new EVotingSystem.Models.Entities.Admin
            {
                Username = "marwaadmin",
                PasswordHash = authService.HashPassword("MarwaAdmin@2025!"),
                FullName = "Marwa - System Administrator",
                Role = "SuperAdmin",
                IsActive = true,
                CreatedDate = DateTime.Now
            };
            context.Admins.Add(admin);
            context.SaveChanges();
            Console.WriteLine("✅ Default admin account created: marwaadmin / 123");
        }
        else
        {
            // Update existing admin credentials if needed
            var existingAdmin = context.Admins.FirstOrDefault(a => a.Username == "marwa");
            if (existingAdmin != null)
            {
                existingAdmin.Username = "marwaadmin";
                existingAdmin.PasswordHash = authService.HashPassword("123");
                context.SaveChanges();
                Console.WriteLine("✅ Admin credentials updated: marwaadmin / 123");
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Error seeding database: {ex.Message}");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

