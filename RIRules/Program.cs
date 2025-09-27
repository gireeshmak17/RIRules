using Microsoft.EntityFrameworkCore;
using RIRules.Data;
using RIRules.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Debug);

// MVC
builder.Services.AddControllersWithViews();

// EF Core (SQL Server LocalDB)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// HTTP client for the RI API
builder.Services.AddHttpClient<IRegulationsService, RegulationsService>(http =>
{
    var baseUrl = builder.Configuration["RegulationsApi:BaseUrl"] ?? "https://rules.sos.ri.gov";
    http.BaseAddress = new Uri(baseUrl);
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Regulations}/{action=Index}/{id?}");

app.Run();
