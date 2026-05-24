using System;

namespace FactoryPatternLab
{
    // Продукт (Інтерфейс)
    public interface ITransport
    {
        void Deliver();
    }

    // Конкретний продукт 1
    public class Truck : ITransport
    {
        public void Deliver() => Console.WriteLine("Доставка вантажівкою по землі.");
    }

    // Конкретний продукт 2
    public class Ship : ITransport
    {
        public void Deliver() => Console.WriteLine("Доставка судном по морю.");
    }

    // Творець (Абстрактний клас Фабрики)
    public abstract class Logistics
    {
        public abstract ITransport CreateTransport();

        public void PlanDelivery()
        {
            var transport = CreateTransport();
            transport.Deliver();
        }
    }

    // Конкретний Творець 1
    public class RoadLogistics : Logistics
    {
        public override ITransport CreateTransport() => new Truck();
    }

    // Конкретний Творець 2
    public class SeaLogistics : Logistics
    {
        public override ITransport CreateTransport() => new Ship();
    }

    // Клієнтський код
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Тестування патерну Фабричний Метод ---");
            
            Logistics logistics = new RoadLogistics();
            logistics.PlanDelivery();

            logistics = new SeaLogistics();
            logistics.PlanDelivery();
        }
    }
}