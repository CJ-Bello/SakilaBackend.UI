var builder = WebApplication.CreateBuilder(args);

// Register HttpClient for API
builder.Services.AddHttpClient("SakilaAPI", client =>
{
    client.BaseAddress = new Uri("https://localhost:5001/api/"); // your API base URL
});

builder.Services.AddControllersWithViews();

var app = builder.Build();
app.UseStaticFiles();
app.UseRouting();
app.MapDefaultControllerRoute();
app.Run();