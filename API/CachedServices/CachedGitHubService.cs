using Microsoft.Extensions.Caching.Memory;
using Octokit;
using Service;

namespace API.CachedServices;

public class CachedGitHubService : IGitHubService
{
    private readonly IGitHubService _gitHubService;
    private readonly IMemoryCache _cache;
    private const string PortfolioKey = "portfolio";

    public CachedGitHubService(IGitHubService gitHubService, IMemoryCache cache)
    {
        _gitHubService = gitHubService;
        _cache = cache;
    }

    public async Task<List<RepositoryInfo>> GetPortfolio()
    {
        if (_cache.TryGetValue(PortfolioKey, out List<RepositoryInfo>? portfolio) && portfolio != null)
            return portfolio;

        portfolio = await _gitHubService.GetPortfolio();

        _cache.Set(PortfolioKey, portfolio, TimeSpan.FromMinutes(5));

        return portfolio;
    }

    public Task<List<Repository>> SearchRepositories(string? repoName, string? language, string? userName)
        => _gitHubService.SearchRepositories(repoName, language, userName);
}