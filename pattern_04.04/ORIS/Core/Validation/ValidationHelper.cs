using System.Text.RegularExpressions;

namespace TourWebApp.Core.Validation;

/// <summary>
/// Валидация с использованием регулярных выражений (требование: минимум 2 regex).
/// </summary>
public static class ValidationHelper
{
    // Название тура: буквы, цифры, пробелы, дефис, точка, запятая; от 2 до 500 символов
    private static readonly Regex TitleRegex = new(@"^[\p{L}\p{N}\s\-.,]{2,500}$", RegexOptions.Compiled);

    // E-mail по упрощённому стандарту
    private static readonly Regex EmailRegex = new(
        @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
        RegexOptions.Compiled);

    // Телефон: плюс, цифры, пробелы, скобки, дефисы; от 10 до 25 символов
    private static readonly Regex PhoneRegex = new(
        @"^[\+]?[\d\s\-\(\)]{10,25}$",
        RegexOptions.Compiled);

    public static bool IsValidTourTitle(string? value) =>
        !string.IsNullOrWhiteSpace(value) && TitleRegex.IsMatch(value.Trim());

    public static bool IsValidEmail(string? value) =>
        !string.IsNullOrWhiteSpace(value) && EmailRegex.IsMatch(value.Trim());

    public static bool IsValidPhone(string? value) =>
        !string.IsNullOrWhiteSpace(value) && PhoneRegex.IsMatch(value.Trim());

    public static bool IsValidPrice(decimal price) => price >= 0.01m;

    public static bool IsValidCountryId(int countryId, IReadOnlyList<int> allowedIds) =>
        countryId > 0 && allowedIds.Contains(countryId);

    /// <summary>Название страны: не пустое, до 200 символов.</summary>
    public static bool IsValidCountryName(string? value)
    {
        var s = value?.Trim();
        return !string.IsNullOrEmpty(s) && s.Length <= 200;
    }
}
