using System;

namespace Patern
{
    // Интерфейс изображения
    public interface IImage
    {
        void Display();
    }

    // Реальное изображение
    public class RealImage : IImage
    {
        private string _fileName;

        public RealImage(string fileName)
        {
            _fileName = fileName;
            LoadFromDisk();
        }

        private void LoadFromDisk()
        {
            Console.WriteLine($"Загрузка изображения: {_fileName}");
        }

        public void Display()
        {
            Console.WriteLine($"Показ изображения: {_fileName}");
        }
    }

    // Прокси изображение
    public class ProxyImage : IImage
    {
        private string _fileName;
        private RealImage? _realImage;

        public ProxyImage(string fileName)
        {
            _fileName = fileName;
        }

        public void Display()
        {
            if (_realImage == null)
            {
                _realImage = new RealImage(_fileName);
            }
            _realImage.Display();
        }
    }
}