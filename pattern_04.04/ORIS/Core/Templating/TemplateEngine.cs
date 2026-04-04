using System.Collections;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace TourWebApp.Core.Templating;

public static class TemplateEngine
{
    private const string Open = "{{";
    private const string Close = "}}";

    public static string Render(string templatePath, object model)
    {
        var template = File.ReadAllText(templatePath);
        return RenderContent(template, model);
    }

    internal static string RenderContent(string template, object? scope)
    {
        var sb = new StringBuilder();
        var pos = 0;

        while (pos < template.Length)
        {
            var openIdx = template.IndexOf(Open, pos, StringComparison.Ordinal);
            if (openIdx < 0)
            {
                sb.Append(template.AsSpan(pos));
                break;
            }

            sb.Append(template.AsSpan(pos, openIdx - pos));
            var closeIdx = template.IndexOf(Close, openIdx + Open.Length, StringComparison.Ordinal);
            if (closeIdx < 0)
            {
                sb.Append(template.AsSpan(openIdx));
                break;
            }

            var inner = template.Substring(openIdx + Open.Length, closeIdx - openIdx - Open.Length).Trim();
            var nextPos = closeIdx + Close.Length;

            if (inner.Equals("end", StringComparison.OrdinalIgnoreCase))
            {
                sb.Append(Open).Append(inner).Append(Close);
                pos = nextPos;
                continue;
            }

            if (inner.StartsWith("for ", StringComparison.OrdinalIgnoreCase))
            {
                var (blockContent, afterBlock) = ParseBlock(template, nextPos);
                var (_, collectionName) = ParseFor(inner);
                var collection = GetValue(scope, collectionName) as IEnumerable ?? Enumerable.Empty<object>();
                foreach (var item in collection)
                {
                    sb.Append(RenderContent(blockContent, item));
                }
                pos = afterBlock;
                continue;
            }

            if (inner.StartsWith("if ", StringComparison.OrdinalIgnoreCase))
            {
                var condName = inner.Substring(3).Trim();
                var cond = IsTruthy(GetValue(scope, condName));
                var (blockContent, afterBlock) = ParseBlock(template, nextPos);
                if (cond)
                    sb.Append(RenderContent(blockContent, scope));
                pos = afterBlock;
                continue;
            }

            var value = GetValue(scope, inner);
            sb.Append(value?.ToString() ?? "");
            pos = nextPos;
        }

        return sb.ToString();
    }

    private static (string blockContent, int afterEndPos) ParseBlock(string template, int startPos)
    {
        var depth = 1;
        var pos = startPos;
        while (pos < template.Length)
        {
            var openIdx = template.IndexOf(Open, pos, StringComparison.Ordinal);
            if (openIdx < 0)
                return (template.Substring(startPos), template.Length);

            var closeIdx = template.IndexOf(Close, openIdx + Open.Length, StringComparison.Ordinal);
            if (closeIdx < 0)
                return (template.Substring(startPos), template.Length);

            var inner = template.Substring(openIdx + Open.Length, closeIdx - openIdx - Open.Length).Trim();
            var nextPos = closeIdx + Close.Length;

            if (inner.Equals("end", StringComparison.OrdinalIgnoreCase))
            {
                depth--;
                if (depth == 0)
                    return (template.Substring(startPos, openIdx - startPos), nextPos);
            }
            else if (inner.StartsWith("for ", StringComparison.OrdinalIgnoreCase) || inner.StartsWith("if ", StringComparison.OrdinalIgnoreCase))
            {
                depth++;
            }

            pos = nextPos;
        }

        return (template.Substring(startPos), template.Length);
    }

    private static (string itemName, string collectionName) ParseFor(string inner)
    {
        var match = Regex.Match(inner, @"for\s+(\w+)\s+in\s+(\w+)", RegexOptions.IgnoreCase);
        if (!match.Success)
            return ("item", "items");
        return (match.Groups[1].Value, match.Groups[2].Value);
    }

    private static object? GetValue(object? obj, string name)
    {
        if (obj == null || string.IsNullOrWhiteSpace(name))
            return null;

        var type = obj.GetType();
        var prop = type.GetProperty(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase)
            ?? type.GetProperty(name, BindingFlags.Public | BindingFlags.Instance);
        return prop?.GetValue(obj);
    }

    private static bool IsTruthy(object? value)
    {
        if (value == null) return false;
        if (value is bool b) return b;
        if (value is string s) return !string.IsNullOrWhiteSpace(s);
        if (value is ICollection col) return col.Count > 0;
        if (value is IEnumerable enumerable)
        {
            var e = enumerable.GetEnumerator();
            try
            {
                return e.MoveNext();
            }
            finally
            {
                if (e is IDisposable d) d.Dispose();
            }
        }
        return true;
    }
}
