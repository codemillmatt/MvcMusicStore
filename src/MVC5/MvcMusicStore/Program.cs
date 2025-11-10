using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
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

// Register DbContexts for classic EntityFramework
builder.Services.AddScoped<MvcMusicStore.Models.MusicStoreEntities>(provider =>
    new MvcMusicStore.Models.MusicStoreEntities("name=MusicStoreEntities"));

// Register ASP.NET Core Identity with EF Core
builder.Services.AddDbContext<MvcMusicStore.Models.ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<MvcMusicStore.Models.ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<MvcMusicStore.Models.ApplicationDbContext>()
    .AddDefaultTokenProviders();

// Register SampleData initializer
builder.Services.AddScoped<MvcMusicStore.Models.SampleData>();

var app = builder.Build();

// Initialize database with Entity Framework
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    System.Data.Entity.Database.SetInitializer(services.GetRequiredService<MvcMusicStore.Models.SampleData>());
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