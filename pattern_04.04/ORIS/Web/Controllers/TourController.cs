using System.Net;
using System.Text;
using TourWebApp.Core.Http;
using TourWebApp.Core.Templating;
using TourWebApp.Core.Validation;
using TourWebApp.Domain.Models;
using TourWebApp.Infrastructure.Repositories;

namespace TourWebApp.Web.Controllers;

public class TourController
{
    private static readonly Encoding Utf8 = Encoding.UTF8;
    private const string AgencyName = "Туристическое агентство";
    private readonly TourRepository _tourRepository;
    private readonly CountryRepository _countryRepository;

    public TourController(TourRepository tourRepository, CountryRepository countryRepository)
    {
        _tourRepository = tourRepository;
        _countryRepository = countryRepository;
    }

    public Task Index(HttpListenerContext context)
    {
        var tours = _tourRepository.GetAll();
        var countries = _countryRepository.GetAll().ToDictionary(c => c.Id, c => c.Name);

        var tourItems = tours.Select(t => new
        {
            t.Id,
            t.Title,
            t.Description,
            t.Price,
            CountryName = countries.GetValueOrDefault(t.CountryId, "")
        }).ToList();

        var model = new
        {
            Title = "Список туров",
            AgencyName = AgencyName,
            Tours = tourItems
        };

        var templatePath = Path.Combine(AppContext.BaseDirectory, "Web", "Views", "Tours", "Index.html");
        var html = TemplateEngine.Render(templatePath, model);
        return SendHtmlAsync(context.Response, html);
    }

    public Task CreateForm(HttpListenerContext context, List<string>? errors = null, string? title = null, string? description = null, decimal? price = null, string? countryName = null)
    {
        var countries = _countryRepository.GetAll();
        var model = new
        {
            Title = "Создать тур",
            AgencyName,
            Countries = countries.Select(c => new { c.Id, c.Name }).ToList(),
            Errors = (errors ?? new List<string>()).Select(e => new { Message = e }).ToList(),
            TitleValue = title ?? "",
            DescriptionValue = description ?? "",
            PriceValue = price?.ToString("F2") ?? "",
            CountryNameValue = countryName ?? ""
        };
        var templatePath = Path.Combine(AppContext.BaseDirectory, "Web", "Views", "Tours", "Create.html");
        var html = TemplateEngine.Render(templatePath, model);
        return SendHtmlAsync(context.Response, html);
    }

    public async Task Create(HttpListenerContext context)
    {
        try
        {
            var form = await ParseFormAsync(context.Request);
            var title = form.GetValueOrDefault("Title", "").Trim();
            var description = form.GetValueOrDefault("Description", "").Trim();
            var priceStr = form.GetValueOrDefault("Price", "0");
            var countryName = form.GetValueOrDefault("CountryName", "").Trim();
            decimal.TryParse(priceStr.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var price);

            var errors = new List<string>();

            if (!ValidationHelper.IsValidTourTitle(title))
                errors.Add("Название тура: от 2 до 500 символов (буквы, цифры, пробелы, дефис, точка, запятая).");
            if (!ValidationHelper.IsValidPrice(price))
                errors.Add("Цена должна быть больше нуля.");
            if (!ValidationHelper.IsValidCountryName(countryName))
                errors.Add("Введите название страны (до 200 символов).");

            if (errors.Count > 0)
            {
                await CreateForm(context, errors, title, description, price, countryName);
                return;
            }

            var country = _countryRepository.GetOrCreateByName(countryName);
            var tour = new Tour
            {
                Title = title,
                Description = description,
                Price = price,
                CountryId = country.Id
            };
            _tourRepository.Insert(tour);

            context.Response.StatusCode = 302;
            context.Response.Headers["Location"] = "/tours";
            context.Response.ContentLength64 = 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine("[TourController.Create] " + ex.Message);
            var errList = new List<string> { "Ошибка сохранения. Проверьте данные и попробуйте снова." };
            await CreateForm(context, errList);
        }
    }

    public Task EditForm(HttpListenerContext context)
    {
        var id = RouteData.GetInt("id") ?? 0;
        var tour = _tourRepository.GetById(id);
        if (tour == null)
        {
            context.Response.StatusCode = 404;
            context.Response.ContentType = "text/html; charset=utf-8";
            context.Response.ContentLength64 = Utf8.GetByteCount("Тур не найден.");
            return context.Response.OutputStream.WriteAsync(Utf8.GetBytes("Тур не найден.")).AsTask();
        }

        var countries = _countryRepository.GetAll();
        var currentCountry = countries.FirstOrDefault(c => c.Id == tour.CountryId);
        var model = new
        {
            Title = "Редактировать тур",
            AgencyName,
            Tour = new { tour.Id, tour.Title, tour.Description, tour.Price, tour.CountryId, CountryName = currentCountry?.Name ?? "" },
            Countries = countries.Select(c => new { c.Id, c.Name }).ToList()
        };

        var templatePath = Path.Combine(AppContext.BaseDirectory, "Web", "Views", "Tours", "Edit.html");
        var html = TemplateEngine.Render(templatePath, model);
        return SendHtmlAsync(context.Response, html);
    }

    public async Task Edit(HttpListenerContext context)
    {
        try
        {
            var id = RouteData.GetInt("id") ?? 0;
            var existing = _tourRepository.GetById(id);
            if (existing == null)
            {
                context.Response.StatusCode = 404;
                await SendHtmlAsync(context.Response, "<!DOCTYPE html><html><body><h1>Тур не найден</h1></body></html>");
                return;
            }

            var form = await ParseFormAsync(context.Request);
            var title = form.GetValueOrDefault("Title", "").Trim();
            var description = form.GetValueOrDefault("Description", "").Trim();
            var priceStr = form.GetValueOrDefault("Price", "0");
            var countryName = form.GetValueOrDefault("CountryName", "").Trim();
            decimal.TryParse(priceStr.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var price);

            var errors = new List<string>();

            if (!ValidationHelper.IsValidTourTitle(title))
                errors.Add("Название тура: от 2 до 500 символов (буквы, цифры, пробелы, дефис, точка, запятая).");
            if (!ValidationHelper.IsValidPrice(price))
                errors.Add("Цена должна быть больше нуля.");
            if (!ValidationHelper.IsValidCountryName(countryName))
                errors.Add("Введите название страны (до 200 символов).");

            if (errors.Count > 0)
            {
                var countries = _countryRepository.GetAll().Select(c => new { c.Id, c.Name }).ToList();
                var model = new
                {
                    Title = "Редактировать тур",
                    AgencyName,
                    Tour = new { Id = id, Title = title, Description = description, Price = price, CountryId = existing.CountryId, CountryName = countryName },
                    Countries = countries,
                    Errors = errors.Select(e => new { Message = e }).ToList()
                };
                var templatePath = Path.Combine(AppContext.BaseDirectory, "Web", "Views", "Tours", "Edit.html");
                var html = TemplateEngine.Render(templatePath, model);
                await SendHtmlAsync(context.Response, html);
                return;
            }

            var country = _countryRepository.GetOrCreateByName(countryName);
            existing.Title = title;
            existing.Description = description;
            existing.Price = price;
            existing.CountryId = country.Id;
            _tourRepository.Update(existing);

            context.Response.StatusCode = 302;
            context.Response.Headers["Location"] = "/tours";
            context.Response.ContentLength64 = 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine("[TourController.Edit] " + ex.Message);
            context.Response.StatusCode = 500;
            await SendHtmlAsync(context.Response, "<!DOCTYPE html><html><body><h1>Ошибка сервера</h1><p>Попробуйте позже.</p></body></html>");
        }
    }

    public Task Delete(HttpListenerContext context)
    {
        try
        {
            var id = RouteData.GetInt("id") ?? 0;
            if (id <= 0)
            {
                context.Response.StatusCode = 302;
                context.Response.Headers["Location"] = "/tours";
                context.Response.ContentLength64 = 0;
                return Task.CompletedTask;
            }
            _tourRepository.Delete(id);
            context.Response.StatusCode = 302;
            context.Response.Headers["Location"] = "/tours";
            context.Response.ContentLength64 = 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine("[TourController.Delete] " + ex.Message);
            context.Response.StatusCode = 302;
            context.Response.Headers["Location"] = "/tours";
            context.Response.ContentLength64 = 0;
        }
        return Task.CompletedTask;
    }

    public Task Details(HttpListenerContext context)
    {
        var id = RouteData.GetInt("id") ?? 0;
        var tour = _tourRepository.GetById(id);
        if (tour == null)
        {
            context.Response.StatusCode = 404;
            return SendHtmlAsync(context.Response, "<!DOCTYPE html><html><body><h1>Тур не найден</h1></body></html>");
        }
        var countries = _countryRepository.GetAll().ToDictionary(c => c.Id, c => c.Name);
        var model = new
        {
            Title = tour.Title,
            AgencyName,
            Id = tour.Id,
            Description = tour.Description,
            Price = tour.Price,
            CountryName = countries.GetValueOrDefault(tour.CountryId, "")
        };
        var templatePath = Path.Combine(AppContext.BaseDirectory, "Web", "Views", "Tours", "Details.html");
        var html = TemplateEngine.Render(templatePath, model);
        return SendHtmlAsync(context.Response, html);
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

    private static async Task SendTextAsync(HttpListenerResponse response, string text)
    {
        response.ContentType = "text/plain; charset=utf-8";
        var bytes = Utf8.GetBytes(text);
        response.ContentLength64 = bytes.Length;
        await response.OutputStream.WriteAsync(bytes);
    }

    private static async Task SendHtmlAsync(HttpListenerResponse response, string html)
    {
        response.ContentType = "text/html; charset=utf-8";
        var bytes = Utf8.GetBytes(html);
        response.ContentLength64 = bytes.Length;
        await response.OutputStream.WriteAsync(bytes);
    }
}
