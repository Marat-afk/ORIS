using Npgsql;

namespace TourWebApp.Core.Orm;

public class DbContext
{
    private static readonly string ConnectionString =
        Environment.GetEnvironmentVariable("TOURWEBAPP_CONNECTION_STRING")
        ?? "Host=localhost;Port=5432;Database=tour_web_app;Username=postgres;Password=postgres";

    public NpgsqlConnection CreateConnection() => new(ConnectionString);

    public void InitializeDatabase()
    {
        try
        {
            Console.WriteLine("[БД] Подключение к PostgreSQL...");
            using var conn = CreateConnection();
            conn.Open();
            Console.WriteLine("[БД] Соединение открыто. State = " + conn.State);

            const string createCountries = @"
                CREATE TABLE IF NOT EXISTS countries (
                    id SERIAL PRIMARY KEY,
                    name VARCHAR(200) NOT NULL
                )";
            Console.WriteLine("[БД] Выполняю CREATE TABLE countries...");
            using (var cmd = new NpgsqlCommand(createCountries, conn))
            {
                cmd.ExecuteNonQuery();
                Console.WriteLine("[БД] Таблица countries создана или уже существует.");
            }

            const string createTours = @"
                CREATE TABLE IF NOT EXISTS tours (
                    id SERIAL PRIMARY KEY,
                    title VARCHAR(500) NOT NULL,
                    description TEXT,
                    price DECIMAL(12,2) NOT NULL,
                    country_id INTEGER NOT NULL REFERENCES countries(id)
                )";
            using (var cmd = new NpgsqlCommand(createTours, conn))
                cmd.ExecuteNonQuery();

            const string createHotels = @"
                CREATE TABLE IF NOT EXISTS hotels (
                    id SERIAL PRIMARY KEY,
                    name VARCHAR(300) NOT NULL,
                    country_id INTEGER NOT NULL REFERENCES countries(id),
                    star_rating INTEGER NOT NULL CHECK (star_rating >= 1 AND star_rating <= 5)
                )";
            using (var cmd = new NpgsqlCommand(createHotels, conn))
                cmd.ExecuteNonQuery();

            const string createBookings = @"
                CREATE TABLE IF NOT EXISTS bookings (
                    id SERIAL PRIMARY KEY,
                    tour_id INTEGER NOT NULL REFERENCES tours(id),
                    client_name VARCHAR(200) NOT NULL,
                    client_email VARCHAR(320) NOT NULL,
                    client_phone VARCHAR(50) NOT NULL,
                    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
                )";
            using (var cmd = new NpgsqlCommand(createBookings, conn))
                cmd.ExecuteNonQuery();

            Console.WriteLine("[БД] Инициализация завершена.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("[БД] Ошибка инициализации: " + ex.Message);
            Console.WriteLine("[БД] StackTrace: " + ex.StackTrace);
            throw;
        }
    }
}
