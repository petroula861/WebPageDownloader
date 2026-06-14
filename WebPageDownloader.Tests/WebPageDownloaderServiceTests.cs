using System.Net;
using WebPageDownloader.Services;

namespace WebPageDownloader.Tests;

public class WebPageDownloaderServiceTests
{
    [Fact]
    public async Task DownloadAsync_WhenRequestSucceeds_ReturnsSuccessfulResult()
    {
        // Arrange
        var httpClient = new HttpClient(
            new FakeHttpMessageHandler(() =>
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("Test Content")
                }));

        var sut = new WebPageDownloaderService(httpClient);

        // Act
        var results = await sut.DownloadAsync(
            ["https://test.com"]);

        // Assert
        var result = Assert.Single(results);

        Assert.True(result.Success);
        Assert.Equal("https://test.com", result.Url);
        Assert.Equal(12, result.ContentLength);
        Assert.Null(result.ErrorMessage);
    }

    [Fact]
    public async Task DownloadAsync__WhenResponseIsNotSuccessful_ReturnsFailedResult()
    {
        // Arrange
        var httpClient = new HttpClient(
            new FakeHttpMessageHandler(() =>
                new HttpResponseMessage(HttpStatusCode.NotFound)));

        var sut = new WebPageDownloaderService(httpClient);

        // Act
        var results = await sut.DownloadAsync(
            ["https://test.com"]);

        // Assert
        var result = Assert.Single(results);

        Assert.False(result.Success);
        Assert.Equal("https://test.com", result.Url);
        Assert.Equal(0, result.ContentLength);
        Assert.NotNull(result.ErrorMessage);
    }

    [Fact]
    public async Task DownloadAsync_WhenMultipleUrlsProvided_ReturnsResultForEachUrl()
    {
        // Arrange
        var httpClient = new HttpClient(
            new FakeHttpMessageHandler(() =>
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("Test Content")
                }));

        var sut = new WebPageDownloaderService(httpClient);

        var urls = new[]
        {
            "https://test1.com",
            "https://test2.com",
            "https://test3.com"
        };

        // Act
        var results = await sut.DownloadAsync(urls);

        // Assert
        Assert.Equal(3, results.Length);
        Assert.All(results, x => Assert.True(x.Success));
    }
}

internal class FakeHttpMessageHandler : HttpMessageHandler
{
    private readonly Func<HttpResponseMessage> _responseFactory;

    public FakeHttpMessageHandler(Func<HttpResponseMessage> responseFactory)
    {
        _responseFactory = responseFactory;
    }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(_responseFactory());
    }
}