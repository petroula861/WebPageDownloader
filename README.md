# WebPageDownloader

A .NET 8 console application that downloads multiple web pages asynchronously using HttpClient and Task.WhenAll.

## Run

```
dotnet run --project WebPageDownloader.Host
```

Enter URLs separated by commas:

```
https://www.google.com,https://test.com
```

## Tests

```
dotnet test
```