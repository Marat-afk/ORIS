using TourWebApp.Core.Orm;
using TourWebApp.Domain.Models;

namespace TourWebApp.Infrastructure.Repositories;

public class HotelRepository : BaseRepository<Hotel>
{
    public HotelRepository(DbContext dbContext) : base(dbContext, "hotels")
    {
    }
}
