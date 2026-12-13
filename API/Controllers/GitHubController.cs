using Microsoft.AspNetCore.Mvc;
using Service;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GitHubController : ControllerBase
{
    private readonly IGitHubService _service;

    // .NET מעביר את השירות אוטומטית
    public GitHubController(IGitHubService service)
    {
        _service = service;
    }

    // כתובת: api/github/portfolio
    [HttpGet("portfolio")]
    public async Task<IActionResult> GetPortfolio()
    {
        var result = await _service.GetPortfolio();
        return Ok(result);
    }

    // כתובת: api/github/search?repoName=...&language=...&userName=...
    [HttpGet("search")]
    public async Task<IActionResult> Search(string? repoName, string? language, string? userName)
    {
        try
        {
            var result = await _service.SearchRepositories(repoName, language, userName);
            return Ok(result);
        }
        catch (Octokit.ApiValidationException)
        {
            // GitHub דחה את החיפוש – למשל משתמש שלא קיים
            return BadRequest("החיפוש לא תקין – בדקי שהמשתמש קיים ב-GitHub");
        }
    }
}
