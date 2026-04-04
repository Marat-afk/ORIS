using TourWebApp.Core.Http;
using TourWebApp.Core.Orm;

try
{
    var db = new DbContext();
    db.InitializeDatabase();

    await HttpServer.Start();
}
catch (Exception ex)
{
    Console.WriteLine("[Старт] Приложение не запущено из-за ошибки инициализации БД.");
    Console.WriteLine("[Старт] " + ex.Message);
    Environment.ExitCode = 1;
}
