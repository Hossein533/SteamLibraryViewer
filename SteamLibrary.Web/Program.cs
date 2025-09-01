using AspNet.Security.OpenId.Steam;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using SteamLibrary.Core.Interfaces;
using SteamLibrary.DataAccess.Data;
using SteamLibrary.DataAccess.Repositories;
using SteamLibrary.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddUserSecrets<Program>();

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = SteamAuthenticationDefaults.AuthenticationScheme;
}).AddCookie()//adds the cookie authentication handler
  .AddSteam(options =>
  {
      options.CallbackPath = "/Home/GameForm";
  });

builder.Services.AddHttpClient(); // Registers IHttpClientFactory

builder.Services.AddSingleton<ISteamApiService, SteamApiService>(provider =>
{
    var config = provider.GetRequiredService<IConfiguration>();
    var apiKey = config["Steam:ApiKey"];

    var httpClientFactory = provider.GetRequiredService<IHttpClientFactory>();
    var httpClient = httpClientFactory.CreateClient();

    //var gameRepository = provider.GetRequiredService<IGameRepository>();
    return new SteamApiService(apiKey, httpClient);
});

builder.Services.AddScoped<ISteamDbSyncService, SteamDbSyncService>();

builder.Services.AddScoped<IGameRepository, GameRepository>();

builder.Services.AddDbContext<SteamLibraryDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


//builder.Services.AddSession();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
//app.UseSession();

app.MapStaticAssets();

app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=GameForm}/{id?}")
    .WithStaticAssets();


app.Run();
