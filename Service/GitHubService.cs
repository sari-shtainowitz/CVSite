using Microsoft.Extensions.Options;
using Octokit;

namespace Service;

// הממשק – "מה השירות יודע לעשות"
public interface IGitHubService
{
    Task<List<RepositoryInfo>> GetPortfolio();
    Task<List<Repository>> SearchRepositories(string? repoName, string? language, string? userName);
}

// המימוש – "איך הוא עושה את זה"
public class GitHubService : IGitHubService
{
    private readonly GitHubClient _client;
    private readonly GitHubIntegrationOptions _options;

    // הבנאי מקבל את ההגדרות (שם משתמש + טוקן) אוטומטית
    public GitHubService(IOptions<GitHubIntegrationOptions> options)
    {
        _options = options.Value;

        // יוצרים את ה-client שמדבר עם GitHub
        _client = new GitHubClient(new ProductHeaderValue("CVSite"));
        // מזדהים עם הטוקן
        _client.Credentials = new Credentials(_options.Token);
    }

    // פעולה 1: התיק שלי
    public async Task<List<RepositoryInfo>> GetPortfolio()
    {
        // מביאים את כל הריפוזיטוריז שלי
        var repos = await _client.Repository.GetAllForUser(_options.UserName);
        var result = new List<RepositoryInfo>();

        foreach (var repo in repos)
        {
            // לכל ריפו – מביאים בנפרד את השפות ואת ה-Pull Requests
            var languages = await _client.Repository.GetAllLanguages(repo.Id);
            var pulls = await _client.PullRequest.GetAllForRepository(repo.Id);

            // ממלאים את המודל שלנו רק במה שצריך
            result.Add(new RepositoryInfo
            {
                Name = repo.Name,
                Languages = languages.Select(l => l.Name),
                LastCommit = repo.PushedAt,
                Stars = repo.StargazersCount,
                PullRequests = pulls.Count,
                Url = repo.HtmlUrl,
                Homepage = repo.Homepage
            });
        }
        return result;
    }

    // פעולה 2: חיפוש בכל GitHub
    public async Task<List<Repository>> SearchRepositories(string? repoName, string? language, string? userName)
    {
        // אם לא נשלח שום פרמטר – אין מה לחפש
        if (string.IsNullOrEmpty(repoName) && string.IsNullOrEmpty(language) && string.IsNullOrEmpty(userName))
            return new List<Repository>();

        // אם יש שם – מחפשים לפיו, ואם אין – יוצרים חיפוש בלי מונח
        var request = string.IsNullOrEmpty(repoName)
            ? new SearchRepositoriesRequest()
            : new SearchRepositoriesRequest(repoName);

        // מוסיפים סינון לפי שפה – רק אם נשלחה
        if (!string.IsNullOrEmpty(language) && Enum.TryParse<Language>(language, true, out var lang))
            request.Language = lang;

        // מוסיפים סינון לפי משתמש – רק אם נשלח
        if (!string.IsNullOrEmpty(userName))
            request.User = userName;

        var result = await _client.Search.SearchRepo(request);
        return result.Items.ToList();
    }
}
