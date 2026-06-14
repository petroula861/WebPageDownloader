namespace WebPageDownloader.Models;

public record DownloadResult(
    string Url,
    bool Success,
    int ContentLength,
    string? ErrorMessage);