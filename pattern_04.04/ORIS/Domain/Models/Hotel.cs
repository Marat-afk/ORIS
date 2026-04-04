namespace TourWebApp.Domain.Models;

public class Hotel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int CountryId { get; set; }
    public int StarRating { get; set; }
}
