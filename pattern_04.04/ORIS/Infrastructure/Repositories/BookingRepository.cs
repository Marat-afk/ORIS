using TourWebApp.Core.Orm;
using TourWebApp.Domain.Models;

namespace TourWebApp.Infrastructure.Repositories;

public class BookingRepository : BaseRepository<Booking>
{
    public BookingRepository(DbContext dbContext) : base(dbContext, "bookings")
    {
    }
}
