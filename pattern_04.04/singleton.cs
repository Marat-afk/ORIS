using System;

namespace Patern
{
    // Класс AppConfig — реализация паттерна Singleton
    public class AppConfig
    {
        // Статическое поле для хранения единственного экземпляра
        private static AppConfig? _instance;

        // Свойства
        public string AppName { get; set; } = "";
        public string Version { get; set; } = "";
        public int MaxUsers { get; set; }

        // Закрытый конструктор
        private AppConfig() { }

        // Публичное статическое свойство для получения экземпляра
        public static AppConfig Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new AppConfig();
                }
                return _instance;
            }
        }

        // Метод для вывода конфигурации
        public void PrintConfig()
        {
            Console.WriteLine($"AppName: {AppName}");
            Console.WriteLine($"Version: {Version}");
            Console.WriteLine($"MaxUsers: {MaxUsers}");
        }
    }
}