namespace TourWebApp.Domain.Models;

public class Tour
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int CountryId { get; set; }
}
