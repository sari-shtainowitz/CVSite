using Microsoft.Extensions.Options;
using Octokit;

namespace Service;

public interface IGitHubService
{
    Task<List<RepositoryInfo>> GetPortfolio();
    Task<List<Repository>> SearchRepositories(string? repoName, string? language, string? userName);
}

public class GitHubService : IGitHubService
{
    private readonly GitHubClient _client;
    private readonly GitHubIntegrationOptions _options;

    public GitHubService(IOptions<GitHubIntegrationOptions> options)
    {
        _options = options.Value;

        _client = new GitHubClient(new ProductHeaderValue("CVSite"));
        _client.Credentials = new Credentials(_options.Token);
    }

    public async Task<List<RepositoryInfo>> GetPortfolio()
    {
        var repos = await _client.Repository.GetAllForUser(_options.UserName);
        var result = new List<RepositoryInfo>();

        foreach (var repo in repos)
        {
            var languages = await _client.Repository.GetAllLanguages(repo.Id);
            var pulls = await _client.PullRequest.GetAllForRepository(repo.Id);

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

    public async Task<List<Repository>> SearchRepositories(string? repoName, string? language, string? userName)
    {
        if (string.IsNullOrEmpty(repoName) && string.IsNullOrEmpty(language) && string.IsNullOrEmpty(userName))
            return new List<Repository>();

        var request = string.IsNullOrEmpty(repoName)
            ? new SearchRepositoriesRequest()
            : new SearchRepositoriesRequest(repoName);

        if (!string.IsNullOrEmpty(language) && Enum.TryParse<Language>(language, true, out var lang))
            request.Language = lang;

        if (!string.IsNullOrEmpty(userName))
            request.User = userName;

        var result = await _client.Search.SearchRepo(request);
        return result.Items.ToList();
    }
}
