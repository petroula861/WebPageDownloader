using WebPageDownloader.Services;

using var httpClient = new HttpClient();

var downloader = new WebPageDownloaderService(httpClient);

Console.WriteLine("Enter URLs separated by commas:");

var input = Console.ReadLine();

if (string.IsNullOrWhiteSpace(input))
{
    Console.WriteLine("No URLs provided.");
    return;
}

var urls = input.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

var results = await downloader.DownloadAsync(urls);

Console.WriteLine();
Console.WriteLine("Download Summary");
Console.WriteLine("----------------");

foreach (var result in results)
{
    if (result.Success)
    {
        Console.WriteLine(
            $"{result.Url} | Success | Length: {result.ContentLength}");
    }
    else
    {
        Console.WriteLine(
            $"{result.Url} | Failed | Error: {result.ErrorMessage}");
    }
}