using System;
using System.Collections.Generic;
interface IPaymentStrategy
{
    void Pay(decimal amount);
}
class CreditCardPayment : IPaymentStrategy
{
    public void Pay(decimal amount) => Console.WriteLine($"Оплата {amount}₸ банковской картой.");
}
class PayPalPayment : IPaymentStrategy
{
    public void Pay(decimal amount) => Console.WriteLine($"Оплата {amount}₸ через PayPal.");
}
class CryptoPayment : IPaymentStrategy
{
    public void Pay(decimal amount) => Console.WriteLine($"Оплата {amount}₸ криптовалютой.");
}
class PaymentContext
{
    private IPaymentStrategy _paymentStrategy;
    public void SetStrategy(IPaymentStrategy strategy) => _paymentStrategy = strategy;
    public void ExecutePayment(decimal amount) => _paymentStrategy?.Pay(amount);
}
interface IObserver
{
    void Update(string currency, decimal rate);
}
interface ISubject
{
    void Attach(IObserver observer);
    void Detach(IObserver observer);
    void Notify(string currency, decimal rate);
}
class CurrencyExchange : ISubject
{
    private List<IObserver> observers = new();
    public void Attach(IObserver observer) => observers.Add(observer);
    public void Detach(IObserver observer) => observers.Remove(observer);
    public void Notify(string currency, decimal rate)
    {
        foreach (var observer in observers)
            observer.Update(currency, rate);
    }
    public void SetRate(string currency, decimal rate)
    {
        Console.WriteLine($"\nКурс {currency} изменился на {rate}");
        Notify(currency, rate);
    }
}
class MobileApp : IObserver
{
    public void Update(string currency, decimal rate) =>
        Console.WriteLine($"[Мобильное приложение] Новый курс {currency}: {rate}");
}

class WebApp : IObserver
{
    public void Update(string currency, decimal rate) =>
        Console.WriteLine($"[Веб-сайт] Курс {currency}: {rate}");
}

class AnalyticsSystem : IObserver
{
    public void Update(string currency, decimal rate) =>
        Console.WriteLine($"[Аналитика] Записано изменение {currency} = {rate}");
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Выберите паттерн:\n1 - Стратегия (оплата)\n2 - Наблюдатель (курсы валют)");
        string choice = Console.ReadLine();

        if (choice == "1")
        {
            RunStrategyDemo();
        }
        else if (choice == "2")
        {
            RunObserverDemo();
        }
        else
        {
            Console.WriteLine("Неверный выбор.");
        }
    }

    static void RunStrategyDemo()
    {
        var context = new PaymentContext();

        Console.WriteLine("\nВыберите способ оплаты: 1 - Карта, 2 - PayPal, 3 - Крипто");
        string method = Console.ReadLine();

        switch (method)
        {
            case "1": context.SetStrategy(new CreditCardPayment()); break;
            case "2": context.SetStrategy(new PayPalPayment()); break;
            case "3": context.SetStrategy(new CryptoPayment()); break;
            default: Console.WriteLine("Неверный выбор."); return;
        }

        context.ExecutePayment(12500);
    }
    static void RunObserverDemo()
    {
        var exchange = new CurrencyExchange();
        var mobile = new MobileApp();
        var web = new WebApp();
        var analytics = new AnalyticsSystem();

        exchange.Attach(mobile);
        exchange.Attach(web);
        exchange.Attach(analytics);

        exchange.SetRate("USD", 477.25m);
        exchange.SetRate("EUR", 505.80m);

        exchange.Detach(web);
        exchange.SetRate("USD", 480.00m);
    }
}
