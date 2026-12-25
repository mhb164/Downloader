using System.Text.RegularExpressions;

namespace Downloader;

public static partial class StringExtensions
{
    private static readonly string InvalidChars = new string(Path.GetInvalidFileNameChars().Concat(Path.GetInvalidPathChars()).Distinct().ToArray());
    private static readonly Regex InvalidCharsRegex = new Regex($"[{Regex.Escape(InvalidChars)}]", RegexOptions.Compiled, TimeSpan.FromSeconds(1));

    public static string FixInvalidChars(this string input, string replacement = "")
        => InvalidCharsRegex.Replace(input, replacement);
}

