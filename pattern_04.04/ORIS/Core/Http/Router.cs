using System.Net;
using System.Text;

namespace TourWebApp.Core.Http;

public class Router
{
    private readonly List<(string Method, string PathTemplate, Func<HttpListenerContext, Task> Handler)> _routes = [];

    public void Register(string method, string path, Func<HttpListenerContext, Task> handler)
    {
        _routes.Add((method.ToUpperInvariant(), path.TrimEnd('/').UnlessEmpty("/"), handler));
    }

    /// <summary>Для тестов: возвращает параметры маршрута для method+path без вызова обработчика. При совпадении без параметров — пустой словарь.</summary>
    public IReadOnlyDictionary<string, string>? GetRouteParams(string method, string path)
    {
        var normPath = path.TrimEnd('/').UnlessEmpty("/");
        var (handler, routeParams) = FindHandler(method ?? "GET", normPath);
        if (handler == null) return null;
        return routeParams ?? new Dictionary<string, string>();
    }

    public async Task HandleAsync(HttpListenerContext context)
    {
        var request = context.Request;
        var response = context.Response;
        var method = request.HttpMethod ?? "GET";
        var path = (request.Url?.AbsolutePath ?? "/").TrimEnd('/').UnlessEmpty("/");

        try
        {
            var (handler, routeParams) = FindHandler(method, path);
            if (handler != null)
            {
                RouteData.Set(routeParams);
                try
                {
                    await handler(context);
                }
                finally
                {
                    RouteData.Clear();
                }
                return;
            }

            response.StatusCode = 404;
            response.ContentType = "text/html; charset=utf-8";
            var notFoundHtml = """
                <!DOCTYPE html>
                <html lang="ru">
                <head>
                    <meta charset="utf-8">
                    <title>404 — Страница не найдена</title>
                </head>
                <body>
                    <h1>404 — Страница не найдена</h1>
                    <p>Запрошенный адрес не существует. Вернитесь на <a href="/">главную</a> или к <a href="/tours">турам</a>.</p>
                </body>
                </html>
                """;
            var bytes = Encoding.UTF8.GetBytes(notFoundHtml);
            response.ContentLength64 = bytes.Length;
            await response.OutputStream.WriteAsync(bytes);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Запрос] Ошибка обработки: {ex.Message}");
            response.StatusCode = 500;
            response.ContentLength64 = 0;
        }
        finally
        {
            response.Close();
        }
    }

    private (Func<HttpListenerContext, Task>? Handler, IReadOnlyDictionary<string, string>? Params) FindHandler(string method, string path)
    {
        var pathSegments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);

        foreach (var (routeMethod, template, handler) in _routes)
        {
            if (routeMethod != method)
                continue;

            var templateSegments = template.TrimStart('/').Split('/', StringSplitOptions.RemoveEmptyEntries);
            if (templateSegments.Length == 0)
            {
                if (path == "/" || pathSegments.Length == 0)
                    return (handler, null);
                continue;
            }

            if (pathSegments.Length != templateSegments.Length)
                continue;

            var @params = new Dictionary<string, string>();
            var match = true;
            for (var i = 0; i < templateSegments.Length; i++)
            {
                var seg = templateSegments[i];
                if (seg.StartsWith('{') && seg.EndsWith('}'))
                {
                    var name = seg[1..^1];
                    if (!string.IsNullOrEmpty(name))
                        @params[name] = pathSegments[i];
                }
                else if (!string.Equals(seg, pathSegments[i], StringComparison.OrdinalIgnoreCase))
                {
                    match = false;
                    break;
                }
            }

            if (match)
                return (handler, @params);
        }

        return (null, null);
    }
}

internal static class PathHelper
{
    public static string UnlessEmpty(this string value, string defaultValue) =>
        string.IsNullOrEmpty(value) ? defaultValue : value;
}

/// <summary>
/// Параметры маршрута (например {id}) для текущего запроса. Заполняется Router перед вызовом обработчика.
/// </summary>
public static class RouteData
{
    private static readonly AsyncLocal<Dictionary<string, string>?> Current = new();

    public static void Set(IReadOnlyDictionary<string, string>? values)
    {
        Current.Value = values != null ? new Dictionary<string, string>(values) : null;
    }

    public static void Clear() => Current.Value = null;

    public static string? Get(string key) => Current.Value?.GetValueOrDefault(key);

    public static int? GetInt(string key)
    {
        var s = Get(key);
        return int.TryParse(s, out var n) ? n : null;
    }
}
