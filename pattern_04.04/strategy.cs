using System;

namespace Patern
{
    // Интерфейс для стратегии оплаты
    public interface IPaymentStrategy
    {
        void Pay(int amount);
    }

    // Стратегия оплаты картой
    public class CardPayment : IPaymentStrategy
    {
        public void Pay(int amount)
        {
            Console.WriteLine($"Оплата выполнена картой на сумму {amount} рублей.");
        }
    }

    // Стратегия оплаты наличными
    public class CashPayment : IPaymentStrategy
    {
        public void Pay(int amount)
        {
            Console.WriteLine($"Оплата выполнена наличными на сумму {amount} рублей.");
        }
    }

    // Стратегия оплаты через PayPal
    public class PayPalPayment : IPaymentStrategy
    {
        public void Pay(int amount)
        {
            Console.WriteLine($"Оплата выполнена через PayPal на сумму {amount} рублей.");
        }
    }

    // Контекст оплаты
    public class PaymentContext
    {
        private IPaymentStrategy? _strategy;

        public void SetStrategy(IPaymentStrategy strategy)
        {
            _strategy = strategy;
        }

        public void Pay(int amount)
        {
            if (_strategy == null)
            {
                throw new InvalidOperationException("Стратегия оплаты не установлена.");
            }
            _strategy.Pay(amount);
        }
    }
}