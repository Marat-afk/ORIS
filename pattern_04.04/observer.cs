using System;
using System.Collections.Generic;

namespace Patern
{
    // Интерфейс наблюдателя
    public interface IObserver
    {
        void Update(string message);
    }

    // Интерфейс субъекта
    public interface ISubject
    {
        void Attach(IObserver observer);
        void Detach(IObserver observer);
        void Notify();
    }

    // Класс новостного агентства
    public class NewsAgency : ISubject
    {
        private List<IObserver> _observers = new List<IObserver>();
        private string _latestNews = "";

        public string LatestNews
        {
            get { return _latestNews; }
            set
            {
                _latestNews = value;
                Notify();
            }
        }

        public void Attach(IObserver observer)
        {
            _observers.Add(observer);
        }

        public void Detach(IObserver observer)
        {
            _observers.Remove(observer);
        }

        public void Notify()
        {
            foreach (var observer in _observers)
            {
                observer.Update(_latestNews);
            }
        }
    }

    // Класс подписчика
    public class Subscriber : IObserver
    {
        public string Name { get; }

        public Subscriber(string name)
        {
            Name = name;
        }

        public void Update(string message)
        {
            Console.WriteLine($"Подписчик {Name} получил новость: {message}");
        }
    }
}