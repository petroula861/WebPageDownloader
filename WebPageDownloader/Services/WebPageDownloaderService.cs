using WebPageDownloader.Models;

namespace WebPageDownloader.Services;

public interface IWebPageDownloaderService
{
    Task<DownloadResult[]> DownloadAsync(
        IEnumerable<string> urls,
        CancellationToken cancellationToken = default);
}

public class WebPageDownloaderService : IWebPageDownloaderService
{
    private readonly HttpClient _httpClient;

    public WebPageDownloaderService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<DownloadResult[]> DownloadAsync(
        IEnumerable<string> urls,
        CancellationToken cancellationToken = default)
    {
        var tasks = urls.Select(url => DownloadUrlAsync(url, cancellationToken));

        return await Task.WhenAll(tasks);
    }

    private async Task<DownloadResult> DownloadUrlAsync(string url, CancellationToken cancellationToken)
    {
        try
        {
            var response = await _httpClient.GetAsync(url, cancellationToken);

            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync(cancellationToken);

            return new DownloadResult(url, true, content.Length, null);
        }
        catch (Exception ex)
        {
            return new DownloadResult(url, false, 0, ex.Message);
        }
    }
}