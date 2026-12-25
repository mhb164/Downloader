namespace Downloader.Model;

public class DownloadCommandParameters
{
    public required string LogTag { get; init; } 
    public required string Directory { get; init; }
    public int ConcurrentDownloadCount { get; init; }
    public int RetryCount { get; init; }
    public required string Username { get; init; }
    public required string Password { get; init; }
    public bool CreateContentInfo { get; init; } 
}

