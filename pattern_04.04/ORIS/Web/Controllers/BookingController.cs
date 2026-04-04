using System.Net;
using System.Text;
using TourWebApp.Core.Http;
using TourWebApp.Core.Templating;
using TourWebApp.Core.Validation;
using TourWebApp.Domain.Models;
using TourWebApp.Infrastructure.Repositories;

namespace TourWebApp.Web.Controllers;

public class BookingController
{
    private static readonly Encoding Utf8 = Encoding.UTF8;
    private const string AgencyName = "Туристическое агентство";
    private readonly BookingRepository _bookingRepository;
    private readonly TourRepository _tourRepository;

    public BookingController(BookingRepository bookingRepository, TourRepository tourRepository)
    {
        _bookingRepository = bookingRepository;
        _tourRepository = tourRepository;
    }

    public Task BookForm(HttpListenerContext context)
    {
        var id = RouteData.GetInt("id") ?? 0;
        var tour = _tourRepository.GetById(id);
        if (tour == null)
        {
            context.Response.StatusCode = 404;
            return SendHtmlAsync(context.Response, "<!DOCTYPE html><html><body><h1>Тур не найден</h1></body></html>");
        }
        var model = new
        {
            Title = "Заявка на тур",
            AgencyName,
            Tour = new { tour.Id, tour.Title, tour.Price },
            Errors = new List<object>(),
            ClientNameValue = "",
            ClientEmailValue = "",
            ClientPhoneValue = ""
        };
        var templatePath = Path.Combine(AppContext.BaseDirectory, "Web", "Views", "Tours", "Book.html");
        var html = TemplateEngine.Render(templatePath, model);
        return SendHtmlAsync(context.Response, html);
    }

    public async Task Book(HttpListenerContext context)
    {
        try
        {
            var tourId = RouteData.GetInt("id") ?? 0;
            var tour = _tourRepository.GetById(tourId);
            if (tour == null)
            {
                context.Response.StatusCode = 404;
                await SendHtmlAsync(context.Response, "<!DOCTYPE html><html><body><h1>Тур не найден</h1></body></html>");
                return;
            }

            var form = await ParseFormAsync(context.Request);
            var clientName = form.GetValueOrDefault("ClientName", "").Trim();
            var clientEmail = form.GetValueOrDefault("ClientEmail", "").Trim();
            var clientPhone = form.GetValueOrDefault("ClientPhone", "").Trim();

            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(clientName) || clientName.Length < 2)
                errors.Add("Укажите имя (не менее 2 символов).");
            if (!ValidationHelper.IsValidEmail(clientEmail))
                errors.Add("Укажите корректный e-mail (например, name@example.com).");
            if (!ValidationHelper.IsValidPhone(clientPhone))
                errors.Add("Укажите телефон: цифры, пробелы, скобки, дефис; от 10 до 25 символов (например, +7 999 123-45-67).");

            if (errors.Count > 0)
            {
                var model = new
                {
                    Title = "Заявка на тур",
                    AgencyName,
                    Tour = new { tour.Id, tour.Title, tour.Price },
                    Errors = errors.Select(e => new { Message = e }).ToList(),
                    ClientNameValue = clientName,
                    ClientEmailValue = clientEmail,
                    ClientPhoneValue = clientPhone
                };
                var templatePath = Path.Combine(AppContext.BaseDirectory, "Web", "Views", "Tours", "Book.html");
                var html = TemplateEngine.Render(templatePath, model);
                await SendHtmlAsync(context.Response, html);
                return;
            }

            var booking = new Booking
            {
                TourId = tourId,
                ClientName = clientName,
                ClientEmail = clientEmail,
                ClientPhone = clientPhone,
                CreatedAt = DateTime.UtcNow
            };
            _bookingRepository.Insert(booking);

            context.Response.StatusCode = 302;
            context.Response.Headers["Location"] = "/tours/" + tourId + "?booked=1";
            context.Response.ContentLength64 = 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine("[BookingController.Book] " + ex.Message);
            context.Response.StatusCode = 500;
            await SendHtmlAsync(context.Response, "<!DOCTYPE html><html><body><h1>Ошибка сервера</h1><p>Попробуйте позже.</p></body></html>");
        }
    }

    private static async Task<Dictionary<string, string>> ParseFormAsync(HttpListenerRequest request)
    {
        if (request.ContentLength64 <= 0)
            return new Dictionary<string, string>();

        using var reader = new StreamReader(request.InputStream, Utf8);
        var body = await reader.ReadToEndAsync();
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var pair in body.Split('&'))
        {
            var kv = pair.Split('=', 2);
            var key = Uri.UnescapeDataString(kv[0].Replace('+', ' '));
            var value = kv.Length > 1 ? Uri.UnescapeDataString(kv[1].Replace('+', ' ')) : "";
            result[key] = value;
        }
        return result;
    }

    private static async Task SendHtmlAsync(HttpListenerResponse response, string html)
    {
        response.ContentType = "text/html; charset=utf-8";
        var bytes = Utf8.GetBytes(html);
        response.ContentLength64 = bytes.Length;
        await response.OutputStream.WriteAsync(bytes);
    }
}
