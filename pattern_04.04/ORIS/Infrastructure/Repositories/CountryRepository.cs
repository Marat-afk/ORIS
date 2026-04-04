using Npgsql;
using TourWebApp.Core.Orm;
using TourWebApp.Domain.Models;

namespace TourWebApp.Infrastructure.Repositories;

public class CountryRepository : BaseRepository<Country>
{
    public CountryRepository(DbContext dbContext) : base(dbContext, "countries")
    {
    }

    public Country? GetByName(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return null;
        var normalized = name.Trim();
        using var conn = _dbContext.CreateConnection();
        conn.Open();
        using var cmd = new NpgsqlCommand("SELECT id, name FROM countries WHERE TRIM(LOWER(name)) = LOWER(@name) LIMIT 1", conn);
        cmd.Parameters.AddWithValue("name", normalized);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? new Country { Id = reader.GetInt32(0), Name = reader.GetString(1) } : null;
    }

    /// <summary>Находит страну по имени или создаёт новую.</summary>
    public Country GetOrCreateByName(string name)
    {
        var existing = GetByName(name);
        if (existing != null) return existing;
        var country = new Country { Name = name.Trim() };
        Insert(country);
        return country;
    }
}
