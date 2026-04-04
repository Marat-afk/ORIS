using System.Net;
using System.Text;
using TourWebApp.Core.Http;
using TourWebApp.Core.Templating;

namespace TourWebApp.Web.Controllers;

public class AboutController
{
    private static readonly Encoding Utf8 = Encoding.UTF8;
    private const string AgencyName = "Туристическое агентство";

    public Task Index(HttpListenerContext context)
    {
        var model = new
        {
            Title = "О компании",
            AgencyName
        };
        var templatePath = Path.Combine(AppContext.BaseDirectory, "Web", "Views", "About", "Index.html");
        var html = TemplateEngine.Render(templatePath, model);
        return SendHtmlAsync(context.Response, html);
    }

    private static async Task SendHtmlAsync(HttpListenerResponse response, string html)
    {
        response.ContentType = "text/html; charset=utf-8";
        var bytes = Utf8.GetBytes(html);
        response.ContentLength64 = bytes.Length;
        await response.OutputStream.WriteAsync(bytes).AsTask();
    }
}
