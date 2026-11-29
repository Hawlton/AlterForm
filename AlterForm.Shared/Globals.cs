using Microsoft.AspNetCore.Components.Forms;

namespace AlterForm.Shared;

public class Globals
{
    public static long size_limit = 20 * 1024 * 1024;
    public static long pixel_limit = 100_000_000;
    public static int tag_limit = 20; 
    public static string af_content = Environment.GetEnvironmentVariable("AF_CONTENT") ?? Directory.CreateTempSubdirectory("AFTemp").FullName;
    public static string alter_theme = Environment.GetEnvironmentVariable("AF_THEME") ?? "material-dark";
    public static string[] acceptable_formats = ["image/png", "image/jpeg", "video/mp4"];
    public static string sanitize(string raw) => raw.Trim().Where(c => char.IsLetter(c)).ToString() ?? throw new ArgumentException($"Malformed tag: {raw}");
    public static string donkey_readable(long bytes)
    {
        string[] suffixes = { "B", "KB", "MB", "GB" };
        double double_bytes = bytes;
        int suffix_index = 0;

        while (Math.Abs(double_bytes) >= 1024 && suffix_index < suffixes.Length - 1)
        {
            double_bytes /= 1024;
            suffix_index++;
        }
        return $"{double_bytes:n1} {suffixes[suffix_index]}";
    }
}
