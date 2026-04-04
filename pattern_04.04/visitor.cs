using System;

namespace Patern
{
    // Интерфейс посетителя
    public interface IVisitor
    {
        void Visit(Book book);
        void Visit(Fruit fruit);
    }

    // Интерфейс элемента
    public interface IElement
    {
        void Accept(IVisitor visitor);
    }

    // Класс книги
    public class Book : IElement
    {
        public string Title { get; }
        public int Price { get; }

        public Book(string title, int price)
        {
            Title = title;
            Price = price;
        }

        public void Accept(IVisitor visitor)
        {
            visitor.Visit(this);
        }
    }

    // Класс фрукта
    public class Fruit : IElement
    {
        public string Name { get; }
        public int Weight { get; }
        public int PricePerKg { get; }

        public Fruit(string name, int weight, int pricePerKg)
        {
            Name = name;
            Weight = weight;
            PricePerKg = pricePerKg;
        }

        public void Accept(IVisitor visitor)
        {
            visitor.Visit(this);
        }
    }

    // Посетитель для расчёта цены
    public class PriceVisitor : IVisitor
    {
        public void Visit(Book book)
        {
            Console.WriteLine($"Книга {book.Title} стоит {book.Price}");
        }

        public void Visit(Fruit fruit)
        {
            int total = fruit.Weight * fruit.PricePerKg;
            Console.WriteLine($"Фрукты {fruit.Name} стоят {total}");
        }
    }
}