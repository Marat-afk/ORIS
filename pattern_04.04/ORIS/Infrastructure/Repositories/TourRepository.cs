using TourWebApp.Core.Orm;
using TourWebApp.Domain.Models;

namespace TourWebApp.Infrastructure.Repositories;

public class TourRepository : BaseRepository<Tour>
{
    public TourRepository(DbContext dbContext) : base(dbContext, "tours")
    {
    }
}
