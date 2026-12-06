using Ganss.Xss;
using System.Text.RegularExpressions;
using SkiaSharp;

namespace AlterForm.Shared.AntiPatterns;

public static class AlterHtml
{
    private static readonly HtmlSanitizer sanitizer = CreateSanitizer();

    private static HtmlSanitizer CreateSanitizer()
    {
        var s = new HtmlSanitizer();
        s.AllowedTags.Clear();
        s.AllowedTags.UnionWith([
            "p", "br", "b", "strong", "i", "em", "u", "s",
            "ul", "ol", "li", "blockquote", "a", "h1", "h2", "h3", "span"
        ]);
        s.AllowedAttributes.Clear();
        s.AllowedAttributes.UnionWith(["href", "target", "rel"]);
        s.AllowedSchemes.Clear();
        s.AllowedSchemes.UnionWith(["https", "http", "mailto"]);
        return s;
    }

    public static string sanitize(string? html) => string.IsNullOrWhiteSpace(html) ? string.Empty : sanitizer.Sanitize(html);
}

public class AlterEncode
{
    public static async Task<byte[]> alter_stream(MemoryStream og)
    {
        using var codec = SKCodec.Create(og) ?? throw new ArgumentException("Could not parse image codec");
        var res_x = codec.Info.Width;
        var res_y = codec.Info.Height;
        if((long)res_x * res_y > Globals.pixel_limit) throw new ArgumentException("Too Big");
        if(codec.Info.Width <= 0 || codec.Info.Height <= 0) throw new ArgumentException("Invalid dimensions");
        var info = new SKImageInfo(res_x, res_y, SKColorType.Bgra8888, SKAlphaType.Premul, SKColorSpace.CreateSrgb());
        using var og_bitmap = SKBitmap.Decode(codec, info);
        using var og_img = SKImage.FromBitmap(og_bitmap);
        var data = og_img.Encode(SKEncodedImageFormat.Png, 90);
        return data.ToArray();
    } 
}


public class AlterNormal
{
    static readonly Regex slug_chars = new(@"[^a-z0-9_\-]", RegexOptions.Compiled);  
    public static string? normie_tag(string? raw)
    {
        if(string.IsNullOrWhiteSpace(raw)) return null;
        var slug = slug_chars.Replace(raw.Trim().ToLowerInvariant(), "_");
        slug = slug.Trim();
        if(slug.Length == 0 || slug.Length > 20) return null;
        return slug;
    }
}