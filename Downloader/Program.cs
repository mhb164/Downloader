using CommandLine;
using Downloader.Model;
using Serilog;

namespace Downloader;

//Downloader -t tag -d "directory" -c 5 -r 10 -u "user" -p "pass" -i true
internal partial class Program
{
    static void Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console()
            .CreateLogger();

        //Test(); return;

        Parser.Default.ParseArguments<DownloadCommandParameters>(args)
            .WithParsed(parameters => Handle(parameters));
    }

    private static void Test()
    {
        Handle(new DownloadCommandParameters()
        {
            Directory = "E:\\TestDownloader\\Items",
            ConcurrentDownloadCount = 5,
            RetryCount = 15,
            Username = null,
            Password = null,
            CreateContentInfo = true,
        });
    }

    private static void Handle(DownloadCommandParameters parameters)
    {
        if (string.IsNullOrWhiteSpace(parameters.LogTag))
            parameters.LogTag = Guid.NewGuid().ToString("N").ToUpper();
        else
            parameters.LogTag = parameters.LogTag.Trim();

        try
        {
            HandleWithoutExceptionHandling(parameters);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Downloader {LogTag}> Unknown error occurred!", parameters.LogTag);
        }
    }
}

