using System.Text.RegularExpressions;
using Microsoft.AspNetCore.WebUtilities;

namespace RecipeBox_CEV_BA.Helpers;

public static class VideoEmbedHelper
{
    private static readonly string[] YouTubeHosts =
    {
        "youtube.com", "www.youtube.com", "m.youtube.com", "www.youtube-nocookie.com"
    };

    private static readonly string[] VimeoHosts =
    {
        "vimeo.com", "www.vimeo.com", "player.vimeo.com"
    };

    private static readonly Regex YouTubeId = new(@"\A[A-Za-z0-9_-]{11}\z");
    private static readonly Regex YouTubePath = new(@"\A/(?:embed|shorts|live)/([^/]+)/?\z");
    private static readonly Regex VimeoPath = new(@"\A/(?:video/)?([0-9]{1,12})(?:/([A-Za-z0-9]{1,20}))?/?\z");
    private static readonly Regex VimeoHash = new(@"\A[A-Za-z0-9]{1,20}\z");

    public static bool IsLocalPath(string? url)
    {
        return url != null
            && url.StartsWith('/')
            && !url.StartsWith("//")
            && !url.StartsWith("/\\");
    }

    public static string? GetPlayableUrl(string? url)
    {
        return IsLocalPath(url) ? url : ToEmbedUrl(url);
    }

    public static string? ToEmbedUrl(string? link)
    {
        if (string.IsNullOrWhiteSpace(link))
        {
            return null;
        }

        link = link.Trim();
        if (!link.Contains("://"))
        {
            link = "https://" + link;
        }

        if (!Uri.TryCreate(link, UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            return null;
        }

        if (uri.Host == "youtu.be")
        {
            return BuildYouTubeUrl(uri.AbsolutePath.Trim('/'));
        }

        if (YouTubeHosts.Contains(uri.Host))
        {
            return BuildYouTubeUrl(GetYouTubeId(uri));
        }

        return VimeoHosts.Contains(uri.Host) ? BuildVimeoUrl(uri) : null;
    }

    private static string? GetYouTubeId(Uri uri)
    {
        if (uri.AbsolutePath.TrimEnd('/') == "/watch")
        {
            return QueryHelpers.ParseQuery(uri.Query).TryGetValue("v", out var id) ? id.ToString() : null;
        }

        var match = YouTubePath.Match(uri.AbsolutePath);
        return match.Success ? match.Groups[1].Value : null;
    }

    private static string? BuildYouTubeUrl(string? id)
    {
        return id != null && YouTubeId.IsMatch(id)
            ? $"https://www.youtube.com/embed/{id}"
            : null;
    }

    private static string? BuildVimeoUrl(Uri uri)
    {
        var match = VimeoPath.Match(uri.AbsolutePath);
        if (!match.Success)
        {
            return null;
        }

        var hash = match.Groups[2].Value;
        if (hash.Length == 0 && QueryHelpers.ParseQuery(uri.Query).TryGetValue("h", out var queryHash))
        {
            hash = queryHash.ToString();
        }

        var url = $"https://player.vimeo.com/video/{match.Groups[1].Value}";
        return VimeoHash.IsMatch(hash) ? $"{url}?h={hash}" : url;
    }
}