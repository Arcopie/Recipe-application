using System.Text.RegularExpressions;

namespace RecipeBox_CEV_BA.Helpers;

public static class IngredientsHelper
{
    private static readonly Regex BulletPrefix =
    new(@"^[\-\*\+\u2022\u00B7\u2013\u2014]+\s*", RegexOptions.Compiled);

    public static List<string> Split(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return new List<string>();
        }

        return text
            .Replace("\r\n", "\n")
            .Replace('\r', '\n')
            .Split('\n')
            .Select(line => BulletPrefix.Replace(line.Trim(), string.Empty).Trim())
            .Where(line => line.Length > 0)
            .ToList();
    }

    public static string Normalize(string? text)
    {
        return string.Join("\n", Split(text));
    }
}