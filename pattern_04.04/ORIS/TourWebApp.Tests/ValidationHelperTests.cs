using TourWebApp.Core.Validation;
using Xunit;

namespace TourWebApp.Tests;

public class ValidationHelperTests
{
    [Theory]
    [InlineData("Тур в Анталию", true)]
    [InlineData("Abc 123", true)]
    [InlineData("A", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsValidTourTitle_accepts_allowed_format(string? value, bool expected)
    {
        Assert.Equal(expected, ValidationHelper.IsValidTourTitle(value));
    }

    [Theory]
    [InlineData("a@b.co", true)]
    [InlineData("user.name+tag@example.com", true)]
    [InlineData("invalid", false)]
    [InlineData("@nodomain.com", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsValidEmail_accepts_valid_email(string? value, bool expected)
    {
        Assert.Equal(expected, ValidationHelper.IsValidEmail(value));
    }

    [Theory]
    [InlineData("+7 999 123-45-67", true)]
    [InlineData("89991234567", true)]
    [InlineData("(999) 123-45-67", true)]
    [InlineData("123", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsValidPhone_accepts_phone_like_strings(string? value, bool expected)
    {
        Assert.Equal(expected, ValidationHelper.IsValidPhone(value));
    }

    [Theory]
    [InlineData(0.01, true)]
    [InlineData(100, true)]
    [InlineData(0, false)]
    [InlineData(-1, false)]
    public void IsValidPrice_requires_positive(decimal price, bool expected)
    {
        Assert.Equal(expected, ValidationHelper.IsValidPrice(price));
    }

    [Fact]
    public void IsValidCountryId_accepts_only_allowed_ids()
    {
        var allowed = new[] { 1, 2, 3 };
        Assert.True(ValidationHelper.IsValidCountryId(2, allowed));
        Assert.False(ValidationHelper.IsValidCountryId(0, allowed));
        Assert.False(ValidationHelper.IsValidCountryId(5, allowed));
    }
}
