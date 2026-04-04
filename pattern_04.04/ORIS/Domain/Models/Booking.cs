namespace TourWebApp.Domain.Models;

public class Booking
{
    public int Id { get; set; }
    public int TourId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string ClientEmail { get; set; } = string.Empty;
    public string ClientPhone { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
