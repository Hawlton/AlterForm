using Ganss.Xss;

namespace AlterForm.Shared.Utils;

public static class AlterHtml
{
    private static readonly HtmlSanitizer _sanitizer = CreateSanitizer();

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

    public static string sanitize(string? html) => string.IsNullOrWhiteSpace(html) ? string.Empty : _sanitizer.Sanitize(html);
}