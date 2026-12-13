using Service;
using API.CachedServices;
using Microsoft.Extensions.Caching.Memory;
var builder = WebApplication.CreateBuilder(args);

// 1. מחברים את החלק GitHubIntegrationOptions מההגדרות (secrets.json) לקלאס
builder.Services.Configure<GitHubIntegrationOptions>(
    builder.Configuration.GetSection(nameof(GitHubIntegrationOptions)));

// מפעילים את הזיכרון
builder.Services.AddMemoryCache();

// רושמים את השירות האמיתי
builder.Services.AddScoped<GitHubService>();

// כשמבקשים IGitHubService – מקבלים את העטיפה עם ה-Cache,
// והיא מקבלת בתוכה את השירות האמיתי
builder.Services.AddScoped<IGitHubService>(sp =>
    new CachedGitHubService(
        sp.GetRequiredService<GitHubService>(),
        sp.GetRequiredService<IMemoryCache>()));
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
