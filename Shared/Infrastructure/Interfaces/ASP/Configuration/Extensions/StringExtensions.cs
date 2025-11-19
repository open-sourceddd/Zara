using System.Text.RegularExpressions;

namespace Zara.Shared.Infrastructure.Interfaces.ASP.Configuration.Extensions;

/// <summary>
/// Extension methods for string manipulation in URL naming conventions.
/// </summary>
/// <remarks>
/// Author: [Tu Nombre y Apellidos]
/// </remarks>
public static partial class StringExtensions
{
    /// <summary>
    /// Converts a string to kebab-case format.
    /// </summary>
    /// <param name="text">The text to convert.</param>
    /// <returns>The text in kebab-case format.</returns>
    public static string ToKebabCase(this string text)
    {
        if (string.IsNullOrEmpty(text))
            return text;
        return KebabCaseRegex().Replace(text, "-$1").Trim().ToLower();
    }

    [GeneratedRegex("(?<!^)([A-Z][a-z]|(?<=[a-z])[A-Z])", RegexOptions.Compiled)]
    private static partial Regex KebabCaseRegex();
}

