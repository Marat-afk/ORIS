using System.Net;
using System.Text;
using TourWebApp.Core.Orm;
using TourWebApp.Infrastructure.Repositories;
using TourWebApp.Web.Controllers;

namespace TourWebApp.Core.Http;

public class HttpServer
{
    private const string Prefix = "http://localhost:5000/";
    private static readonly Encoding Utf8 = Encoding.UTF8;
    private static readonly string WebRoot = Path.Combine(AppContext.BaseDirectory, "Web");

    private readonly Router _router = new();
    private readonly TourController _tourController;
    private readonly AboutController _aboutController;
    private readonly BookingController _bookingController;

    public HttpServer()
    {
        var dbContext = new DbContext();
        var tourRepository = new TourRepository(dbContext);
        var countryRepository = new CountryRepository(dbContext);
        var bookingRepository = new BookingRepository(dbContext);
        _tourController = new TourController(tourRepository, countryRepository);
        _aboutController = new AboutController();
        _bookingController = new BookingController(bookingRepository, tourRepository);

        _router.Register("GET", "/", SendMainPageAsync);
        _router.Register("GET", "/about", ctx => _aboutController.Index(ctx));
        _router.Register("GET", "/tours", ctx => _tourController.Index(ctx));
        _router.Register("GET", "/tours/create", ctx => _tourController.CreateForm(ctx));
        _router.Register("POST", "/tours/create", ctx => _tourController.Create(ctx));
        _router.Register("GET", "/tours/{id}/edit", ctx => _tourController.EditForm(ctx));
        _router.Register("POST", "/tours/{id}/edit", ctx => _tourController.Edit(ctx));
        _router.Register("POST", "/tours/{id}/delete", ctx => _tourController.Delete(ctx));
        _router.Register("GET", "/tours/{id}/book", ctx => _bookingController.BookForm(ctx));
        _router.Register("POST", "/tours/{id}/book", ctx => _bookingController.Book(ctx));
        _router.Register("GET", "/tours/{id}", ctx => _tourController.Details(ctx));
    }

    public static async Task Start()
    {
        var server = new HttpServer();
        await server.RunAsync();
    }

    private async Task RunAsync()
    {
        using var listener = new HttpListener();
        listener.Prefixes.Add(Prefix);
        listener.Start();

        Console.WriteLine($"[Сервер] Запущен на {Prefix}");

        while (true)
        {
            try
            {
                var context = await listener.GetContextAsync();
                _ = HandleRequestAsync(context);
            }
            catch (HttpListenerException ex)
            {
                Console.WriteLine($"[Сервер] Ошибка HttpListener: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Сервер] Неожиданная ошибка: {ex.Message}");
            }
        }
    }

    private async Task HandleRequestAsync(HttpListenerContext context)
    {
        var request = context.Request;
        var path = request.Url?.AbsolutePath ?? "/";
        Console.WriteLine($"[Запрос] {request.HttpMethod} {path}");

        try
        {
            if (path.StartsWith("/content/", StringComparison.OrdinalIgnoreCase))
            {
                await SendStaticContentAsync(context);
                return;
            }

            await _router.HandleAsync(context);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Сервер] Ошибка обработки запроса: {ex.Message}\n{ex.StackTrace}");
            try
            {
                context.Response.StatusCode = 500;
                context.Response.ContentType = "text/html; charset=utf-8";
                var body = "<!DOCTYPE html><html><head><meta charset=\"utf-8\"><title>Ошибка</title></head><body><h1>Ошибка сервера</h1><p>Попробуйте позже или вернитесь на <a href=\"/tours\">главную</a>.</p></body></html>";
                var bytes = Encoding.UTF8.GetBytes(body);
                context.Response.ContentLength64 = bytes.Length;
                await context.Response.OutputStream.WriteAsync(bytes);
            }
            catch (Exception ex2)
            {
                Console.WriteLine("[Сервер] Не удалось отправить ответ 500: " + ex2.Message);
            }
            finally
            {
                try { context.Response.Close(); } catch { /* ignore */ }
            }
        }
    }

    private static async Task SendStaticContentAsync(HttpListenerContext context)
    {
        try
        {
            var path = context.Request.Url?.AbsolutePath ?? "";
            if (!path.StartsWith("/content/", StringComparison.OrdinalIgnoreCase))
                return;

            var fileSegment = path["/content/".Length..].TrimStart('/');
            if (string.IsNullOrEmpty(fileSegment) || fileSegment.Contains(".."))
            {
                context.Response.StatusCode = 404;
                context.Response.ContentLength64 = 0;
                context.Response.Close();
                return;
            }

            var contentDir = Path.Combine(WebRoot, "Content");
            var fullPath = Path.GetFullPath(Path.Combine(contentDir, fileSegment));
            var contentRootFull = Path.GetFullPath(contentDir);
            var contentRootWithSlash = contentRootFull.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;

            if (!fullPath.StartsWith(contentRootWithSlash, StringComparison.OrdinalIgnoreCase))
            {
                context.Response.StatusCode = 404;
                context.Response.ContentLength64 = 0;
                context.Response.Close();
                return;
            }

            if (!File.Exists(fullPath))
            {
                Console.WriteLine($"[Статика] Файл не найден: {fullPath} (WebRoot: {WebRoot})");
                context.Response.StatusCode = 404;
                context.Response.ContentLength64 = 0;
                context.Response.Close();
                return;
            }

            var bytes = await File.ReadAllBytesAsync(fullPath);
            var ext = Path.GetExtension(fullPath);
            context.Response.StatusCode = 200;
            context.Response.ContentType = ext.Equals(".css", StringComparison.OrdinalIgnoreCase)
                ? "text/css; charset=utf-8"
                : ext.Equals(".js", StringComparison.OrdinalIgnoreCase)
                    ? "application/javascript; charset=utf-8"
                    : "application/octet-stream";
            context.Response.ContentLength64 = bytes.Length;
            await context.Response.OutputStream.WriteAsync(bytes).AsTask();
            context.Response.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Статика] Ошибка: {ex.Message}");
            try
            {
                context.Response.StatusCode = 500;
                context.Response.ContentLength64 = 0;
                context.Response.Close();
            }
            catch { /* уже закрыт */ }
        }
    }

    private static async Task SendMainPageAsync(HttpListenerContext context)
    {
        var body = "Главная";
        context.Response.ContentType = "text/plain; charset=utf-8";
        context.Response.ContentLength64 = Utf8.GetByteCount(body);
        await context.Response.OutputStream.WriteAsync(Utf8.GetBytes(body));
    }
}
