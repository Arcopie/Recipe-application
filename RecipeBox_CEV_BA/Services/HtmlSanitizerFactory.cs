using Ganss.Xss;

namespace RecipeBox_CEV_BA.Services;

public static class HtmlSanitizerFactory
{
    private static readonly string[] AllowedTags =
    {
        "p", "br", "b", "strong", "i", "em", "u",
        "ul", "ol", "li", "h3", "h4", "h5", "blockquote", "a"
    };


    public static IHtmlSanitizer Create()
    {
        var sanitizer = new HtmlSanitizer();

        sanitizer.AllowedTags.Clear();
        foreach (var tag in AllowedTags)
        {
            sanitizer.AllowedTags.Add(tag);
        }

        sanitizer.AllowedAttributes.Clear();
        sanitizer.AllowedAttributes.Add("href");

        sanitizer.AllowedCssProperties.Clear();
        sanitizer.AllowedAtRules.Clear();

        sanitizer.AllowedSchemes.Clear();
        sanitizer.AllowedSchemes.Add("http");
        sanitizer.AllowedSchemes.Add("https");

        return sanitizer;
    }
}