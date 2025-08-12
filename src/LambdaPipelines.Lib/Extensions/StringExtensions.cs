using System.Reflection;
using System.Text.RegularExpressions;

namespace OMSIntegration.Lib.Extensions;

public static class StringExtensions
{
    public static string ToKebabCase(this string input)
    {
        return string.Concat(input.Select((x, i) =>
            i > 0 && char.IsUpper(x) ? "-" + char.ToLower(x) : char.ToLower(x).ToString()));
    }

    public static string ToPascalCase(this string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return input;
        }

        return string.Join(string.Empty,
            input.Split('_')
            .Select(word => char.ToUpperInvariant(word[0]) + word[1..]));
    }

    public static string FormatWithObjectProperties(this string format, object values)
    {
        if (format == null) { return string.Empty; }
        if (values == null) { return format; }

        var type = values.GetType();
        var props = type.GetProperties(BindingFlags.Instance | BindingFlags.Public);

        return Regex.Replace(format, @"\{(\w+)\}", match =>
        {
            var prop = props.FirstOrDefault(p => p.Name == match.Groups[1].Value);

            return prop?.GetValue(values)?.ToString() ?? match.Value;
        });
    }
}
