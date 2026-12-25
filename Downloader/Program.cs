using Downloader.Model;
using Serilog;

namespace Downloader;

/*
  -t, --log-tag <log-tag>                               The tag to use in logs
  -d, --directory <directory> (REQUIRED)                The directory
  -c, --concurrent-count <concurrent-count> (REQUIRED)  The concurrent download count
  -r, --retry-count <retry-count> (REQUIRED)            The retry count
  -u, --username <username>                             The username
  -p, --password <password>                             The password
  -i, --create-content-info                             Should create content info

  Downloader -t tag -d "directory" -c 5 -r 10 -u "user" -p "pass" -i true
*/

internal partial class Program
{
    static void Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console()
            .CreateLogger();

        //Test(); return;

        CreateRootCommand().Parse(args).Invoke();
    }

    private static void Test()
    {
        Handle(new DownloadCommandParameters()
        {
            LogTag = Guid.NewGuid().ToString("N").ToUpper(),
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

