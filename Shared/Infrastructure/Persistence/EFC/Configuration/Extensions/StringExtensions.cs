using Humanizer;

namespace Zara.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;

/// <summary>
/// Extension methods for string manipulation in database naming conventions.
/// </summary>
/// <remarks>
/// Author: [Tu Nombre y Apellidos]
/// </remarks>
public static class StringExtensions
{
    /// <summary>
    /// Converts a string to snake_case format.
    /// </summary>
    /// <param name="text">The text to convert.</param>
    /// <returns>The text in snake_case format.</returns>
    public static string ToSnakeCase(this string text)
    {
        static IEnumerable<char> Convert(CharEnumerator e)
        {
            if (!e.MoveNext()) yield break;
            yield return char.ToLower(e.Current);
            while (e.MoveNext())
                if (char.IsUpper(e.Current))
                {
                    yield return '_';
                    yield return char.ToLower(e.Current);
                }
                else
                {
                    yield return e.Current;
                }
        }

        return new string(Convert(text.GetEnumerator()).ToArray());
    }
    
    /// <summary>
    /// Converts a string to its plural form.
    /// </summary>
    /// <param name="text">The text to pluralize.</param>
    /// <returns>The pluralized text.</returns>
    public static string ToPlural(this string text)
    {
        return text.Pluralize(false);
    }
}

