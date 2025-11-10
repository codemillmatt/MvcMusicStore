using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSystemWebAdapters()
    .AddWrappedAspNetCoreSession()
    .AddJsonSessionSerializer(options =>
    {
        options.RegisterKey<string>("MachineName");
        options.RegisterKey<string>("SessionStartTime");
    })
    .AddHttpApplication<MvcApplication>();

// Add services to the container.
builder.Services.AddControllersWithViews();

// Register DbContexts for classic EntityFramework
builder.Services.AddScoped<MvcMusicStore.Models.MusicStoreEntities>(provider =>
    new MvcMusicStore.Models.MusicStoreEntities("name=MusicStoreEntities"));

builder.Services.AddScoped<MvcMusicStore.Models.ApplicationDbContext>(provider =>
    new MvcMusicStore.Models.ApplicationDbContext("name=DefaultConnection"));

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
app.UseSession();
app.UseSystemWebAdapters();

app.MapControllers()
    .RequireSystemWebAdapterSession();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .RequireSystemWebAdapterSession();

app.Run();