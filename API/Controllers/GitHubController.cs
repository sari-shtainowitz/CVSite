using Microsoft.AspNetCore.Mvc;
using Service;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GitHubController : ControllerBase
{
    private readonly IGitHubService _service;

    public GitHubController(IGitHubService service)
    {
        _service = service;
    }

    [HttpGet("portfolio")]
    public async Task<IActionResult> GetPortfolio()
    {
        var result = await _service.GetPortfolio();
        return Ok(result);
    }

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
            return BadRequest("החיפוש לא תקין – בדקי שהמשתמש קיים ב-GitHub");
        }
    }
}
