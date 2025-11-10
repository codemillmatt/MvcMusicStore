using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add session support
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Register MusicStoreEntities with EF Core
builder.Services.AddDbContext<MvcMusicStore.Models.MusicStoreEntities>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("MusicStoreEntities"),
        sqlOptions => sqlOptions.EnableRetryOnFailure()));

// Register ASP.NET Core Identity with EF Core
builder.Services.AddDbContext<MvcMusicStore.Models.ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure()));

builder.Services.AddIdentity<MvcMusicStore.Models.ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<MvcMusicStore.Models.ApplicationDbContext>()
    .AddDefaultTokenProviders();

var app = builder.Build();

// Seed the database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        // Ensure databases are created
        var musicStoreContext = services.GetRequiredService<MvcMusicStore.Models.MusicStoreEntities>();
        musicStoreContext.Database.EnsureCreated();
        
        var identityContext = services.GetRequiredService<MvcMusicStore.Models.ApplicationDbContext>();
        identityContext.Database.EnsureCreated();
        
        // Seed sample data
        MvcMusicStore.Models.SampleData.Initialize(services);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
        throw;
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error"); // Global error handler
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/Home/StatusErrorCode", "?code={0}");

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseSession();

app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();