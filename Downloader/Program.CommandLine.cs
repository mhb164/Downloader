using System.CommandLine;
using Downloader.Model;

namespace Downloader;

internal partial class Program
{
    private static RootCommand CreateRootCommand()
    {
        var logTagOption = new Option<string>("--log-tag", "-t") { Description = "The tag to use in logs", Required = false };
        var directoryOption = new Option<string>("--directory", "-d") { Description = "The directory", Required = true };
        var concurrentDownloadCountOption = new Option<int>("--concurrent-count", "-c") { Description = "The concurrent download count", Required = true };
        var retryCountOption = new Option<int>("--retry-count", "-r") { Description = "The retry count", Required = true };
        var usernameOption = new Option<string>("--username", "-u") { Description = "The username", Required = false };
        var passwordOption = new Option<string>("--password", "-p") { Description = "The password", Required = false };
        var createContentInfoOption = new Option<bool>("--create-content-info", "-i") { Description = "Should create content info", Required = false };

        var rootCommand = new RootCommand()
        {
            logTagOption,
            directoryOption,
            concurrentDownloadCountOption,
            retryCountOption,
            usernameOption,
            passwordOption,
            createContentInfoOption,
        };

        rootCommand.SetAction(parseResult =>
        {
            var parameters = new DownloadCommandParameters()
            {
                LogTag = parseResult.GetValue(logTagOption) ?? Guid.NewGuid().ToString("N").ToUpper(),
                Directory = parseResult.GetRequiredValue(directoryOption).Trim(),
                ConcurrentDownloadCount = parseResult.GetRequiredValue(concurrentDownloadCountOption),
                RetryCount = parseResult.GetRequiredValue(retryCountOption),
                Username = (parseResult.GetValue(usernameOption) ?? string.Empty).Trim(),
                Password = (parseResult.GetValue(passwordOption) ?? string.Empty).Trim(),
                CreateContentInfo = parseResult.GetValue(createContentInfoOption),
            };

            Handle(parameters);
        });

        return rootCommand;
    }
}