using System;

namespace Patern 
{
    class Program
    {
        static void Main(string[] args)
        {
            // Приветствие
            Console.WriteLine("Привет, мир!");

            // Пример работы с переменными
            string name = "Пользователь";
            int age = 25;
            Console.WriteLine($"Имя: {name}, Возраст: {age}");

            // Пример цикла
            Console.WriteLine("Считаем до 5:");
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine(i);
            }

            // Пример условного оператора
            if (age >= 18)
            {
                Console.WriteLine("Вы совершеннолетний.");
            }
            else
            {
                Console.WriteLine("Вы несовершеннолетний.");
            }

            // Ожидание ввода от пользователя
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();

            // Пример 1 — Computer
            var computer = new ComputerBuilder()
                .WithCpu("Intel i7")
                .WithRam(16)
                .WithStorage(512)
                .WithGpu(true)
                .WithOperatingSystem("Windows 10")
                .Build();

            Console.WriteLine($"CPU: {computer.Cpu}");
            Console.WriteLine($"RAM: {computer.RamGb} GB");
            Console.WriteLine($"Storage: {computer.StorageGb} GB");
            Console.WriteLine($"Has GPU: {computer.HasGpu}");
            Console.WriteLine($"OS: {computer.OperatingSystem}");

            // Пример 2 — HttpRequest
            var request = new HttpRequestBuilder()
                .WithUrl("https://example.com/api")
                .WithMethod("POST")
                .AddHeader("Content-Type", "application/json")
                .AddHeader("Authorization", "Bearer token")
                .WithBody("{\"key\": \"value\"}")
                .WithTimeout(30)
                .Build();

            Console.WriteLine($"URL: {request.Url}");
            Console.WriteLine($"Method: {request.Method}");
            Console.WriteLine($"Body: {request.Body}");
            Console.WriteLine($"Timeout: {request.TimeoutSeconds} seconds");

            Console.WriteLine("Headers:");
            foreach (var header in request.Headers)
            {
                Console.WriteLine($"{header.Key}: {header.Value}");
            }

            // Демонстрация Singleton
            var config1 = AppConfig.Instance;
            config1.AppName = "MyApp";
            config1.Version = "1.0.0";
            config1.MaxUsers = 100;

            var config2 = AppConfig.Instance;

            Console.WriteLine($"config1 и config2 — один объект: {object.ReferenceEquals(config1, config2)}");

            config2.PrintConfig();

            // Демонстрация паттерна Strategy
            var context = new PaymentContext();

            // Оплата картой
            context.SetStrategy(new CardPayment());
            context.Pay(500);

            // Оплата наличными
            context.SetStrategy(new CashPayment());
            context.Pay(300);

            // Оплата через PayPal
            context.SetStrategy(new PayPalPayment());
            context.Pay(700);

            // Демонстрация паттерна Observer
            var agency = new NewsAgency();
            var alex = new Subscriber("Alex");
            var maria = new Subscriber("Maria");

            agency.Attach(alex);
            agency.Attach(maria);

            agency.LatestNews = "Новая версия приложения вышла!";

            agency.Detach(maria);

            agency.LatestNews = "Обновление безопасности доступно.";

            // Демонстрация паттерна Proxy
            var image = new ProxyImage("photo.jpg");
            Console.WriteLine("Прокси изображение создано, но реальное изображение ещё не загружено.");

            Console.WriteLine("Первый вызов Display():");
            image.Display();

            Console.WriteLine("Второй вызов Display():");
            image.Display();

            // Демонстрация паттерна Visitor
            var visitor = new PriceVisitor();
            var book = new Book("C# Basics", 500);
            var fruit = new Fruit("Apple", 3, 100);

            book.Accept(visitor);
            fruit.Accept(visitor);
        }
    }
}