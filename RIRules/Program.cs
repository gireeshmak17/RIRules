using RIRules.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Debug);
builder.Services.AddSingleton<FavoritesStore>();


// MVC
builder.Services.AddControllersWithViews();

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
