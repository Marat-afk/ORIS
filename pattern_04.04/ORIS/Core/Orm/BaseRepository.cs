using System.Reflection;
using System.Text.RegularExpressions;
using Npgsql;

namespace TourWebApp.Core.Orm;

public abstract class BaseRepository<T> where T : class, new()
{
    protected readonly DbContext _dbContext;
    private readonly string _tableName;
    private static readonly PropertyInfo[] Properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
    private static readonly string PrimaryKeyColumn = ToSnakeCase("Id");

    protected BaseRepository(DbContext dbContext, string tableName)
    {
        _dbContext = dbContext;
        _tableName = tableName;
    }

    public virtual List<T> GetAll()
    {
        using var conn = _dbContext.CreateConnection();
        conn.Open();
        using var cmd = new NpgsqlCommand($"SELECT * FROM {_tableName}", conn);
        using var reader = cmd.ExecuteReader();
        return MapReaderToList(reader);
    }

    public virtual T? GetById(int id)
    {
        using var conn = _dbContext.CreateConnection();
        conn.Open();
        using var cmd = new NpgsqlCommand($"SELECT * FROM {_tableName} WHERE {PrimaryKeyColumn} = @id", conn);
        cmd.Parameters.AddWithValue("id", id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapReaderToEntity(reader) : null;
    }

    public virtual int Insert(T entity)
    {
        var props = Properties.Where(p => p.Name != "Id").ToArray();
        var columns = string.Join(", ", props.Select(p => ToSnakeCase(p.Name)));
        var paramsStr = string.Join(", ", props.Select(p => "@" + p.Name));
        var sql = $"INSERT INTO {_tableName} ({columns}) VALUES ({paramsStr}) RETURNING {PrimaryKeyColumn}";

        using var conn = _dbContext.CreateConnection();
        conn.Open();
        using var cmd = new NpgsqlCommand(sql, conn);
        foreach (var p in props)
            cmd.Parameters.AddWithValue(p.Name, p.GetValue(entity) ?? DBNull.Value);

        var newId = (int)(cmd.ExecuteScalar() ?? 0);
        if (typeof(T).GetProperty("Id") is { } idProp)
            idProp.SetValue(entity, newId);
        return newId;
    }

    public virtual void Update(T entity)
    {
        var props = Properties.Where(p => p.Name != "Id").ToArray();
        var setClause = string.Join(", ", props.Select(p => $"{ToSnakeCase(p.Name)} = @{p.Name}"));
        var sql = $"UPDATE {_tableName} SET {setClause} WHERE {PrimaryKeyColumn} = @Id";

        using var conn = _dbContext.CreateConnection();
        conn.Open();
        using var cmd = new NpgsqlCommand(sql, conn);
        foreach (var p in Properties)
            cmd.Parameters.AddWithValue(p.Name, p.GetValue(entity) ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    public virtual void Delete(int id)
    {
        using var conn = _dbContext.CreateConnection();
        conn.Open();
        using var cmd = new NpgsqlCommand($"DELETE FROM {_tableName} WHERE {PrimaryKeyColumn} = @id", conn);
        cmd.Parameters.AddWithValue("id", id);
        cmd.ExecuteNonQuery();
    }

    protected static List<T> MapReaderToList(NpgsqlDataReader reader)
    {
        var list = new List<T>();
        while (reader.Read())
            list.Add(MapReaderToEntity(reader));
        return list;
    }

    protected static T MapReaderToEntity(NpgsqlDataReader reader)
    {
        var entity = new T();
        foreach (var prop in Properties)
        {
            var colName = ToSnakeCase(prop.Name);
            object? value;
            try { value = reader[colName]; }
            catch (IndexOutOfRangeException) { continue; }
            if (value is DBNull or null) continue;
            var targetType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
            prop.SetValue(entity, Convert.ChangeType(value, targetType));
        }
        return entity;
    }

    protected static string ToSnakeCase(string name)
    {
        return Regex.Replace(name, @"([A-Z])", "_$1").TrimStart('_').ToLowerInvariant();
    }
}
