using System;
using System.Collections.Generic;
using System.Text;

namespace Downloader;

public static class Defines
{
    public const string ContentInfoDirectoryName = "ContentInfo";

    public const int DirectoryNotFoundExitCode = -1;
    public const int AllNotDownloadedExitCode = -2;
    public const int ExceptionExitCode = -3;
    public const int AllDownloadedExitCode = 0;
}
