using Microsoft.Extensions.Caching.Memory;
using Octokit;
using Service;

namespace API.CachedServices;

public class CachedGitHubService : IGitHubService
{
    private readonly IGitHubService _gitHubService;   // השירות האמיתי
    private readonly IMemoryCache _cache;              // הזיכרון
    private const string PortfolioKey = "portfolio";   // השם שתחתיו שומרים

    public CachedGitHubService(IGitHubService gitHubService, IMemoryCache cache)
    {
        _gitHubService = gitHubService;
        _cache = cache;
    }

    public async Task<List<RepositoryInfo>> GetPortfolio()
    {
        // אם כבר שמור בזיכרון – מחזירים משם
        if (_cache.TryGetValue(PortfolioKey, out List<RepositoryInfo>? portfolio) && portfolio != null)
            return portfolio;

        // אחרת – מביאים מ-GitHub דרך השירות האמיתי
        portfolio = await _gitHubService.GetPortfolio();

        // שומרים בזיכרון ל-5 דקות, ואז זה נמחק אוטומטית
        _cache.Set(PortfolioKey, portfolio, TimeSpan.FromMinutes(5));

        return portfolio;
    }

    // חיפוש – לא שומרים בזיכרון, פשוט מעבירים הלאה
    public Task<List<Repository>> SearchRepositories(string? repoName, string? language, string? userName)
        => _gitHubService.SearchRepositories(repoName, language, userName);
}