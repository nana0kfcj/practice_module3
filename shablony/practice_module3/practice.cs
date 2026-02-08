using System;
using System.Collections.Generic;

namespace OrderManagementSystem
{
    //дип и исп 

    // интерфейс для оплаты
    public interface IPayment
    {
        bool ProcessPayment(double amount);
    }

    // интерфейс для доставки
    public interface IDelivery
    {
        double CalculateDeliveryCost();
        string GetDeliveryTime();
    }

    // интерфейс для уведомлений
    public interface INotification
    {
        void Send(string message);
    }

    // интерфейс для расчета скидок
    public interface IDiscount
    {
        double CalculateDiscount(double total);
    }

    //  класс оплаты оср что позволяет добавлять новые типы 

    public class CreditCardPayment : IPayment
    {
        public bool ProcessPayment(double amount)
        {
            Console.WriteLine($"Оплата {amount} руб. картой выполнена успешно");
            return true;
        }
    }

    public class CashPayment : IPayment
    {
        public bool ProcessPayment(double amount)
        {
            Console.WriteLine($"Оплата {amount} руб. наличными принята");
            return true;
        }
    }

    public class PayPalPayment : IPayment
    {
        public bool ProcessPayment(double amount)
        {
            Console.WriteLine($"Оплата {amount} руб. через PayPal выполнена");
            return true;
        }
    }

    // класс доставки оср что позволяет добавлять новые типы 

    public class CourierDelivery : IDelivery
    {
        public double CalculateDeliveryCost()
        {
            return 500.0;
        }

        public string GetDeliveryTime()
        {
            return "1-2 дня";
        }
    }

    public class PostDelivery : IDelivery
    {
        public double CalculateDeliveryCost()
        {
            return 300.0;
        }

        public string GetDeliveryTime()
        {
            return "5-7 дней";
        }
    }

    public class PickupDelivery : IDelivery
    {
        public double CalculateDeliveryCost()
        {
            return 0.0;
        }

        public string GetDeliveryTime()
        {
            return "Сегодня";
        }
    }

    //  класс уведов оср что позволяет добавлять новые типы 

    public class EmailNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine($"Email: {message}");
        }
    }

    public class SmsNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine($"SMS: {message}");
        }
    }

    public class PushNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine($"Push-уведомление: {message}");
        }
    }

    // класс скидки оср что позволяет добавлять новые типы 

    public class PercentDiscount : IDiscount
    {
        private double percent;

        public PercentDiscount(double percent)
        {
            this.percent = percent;
        }

        public double CalculateDiscount(double total)
        {
            return total * (percent / 100);
        }
    }

    public class FixedDiscount : IDiscount
    {
        private double amount;

        public FixedDiscount(double amount)
        {
            this.amount = amount;
        }

        public double CalculateDiscount(double total)
        {
            return total > amount ? amount : 0;
        }
    }

    public class NoDiscount : IDiscount
    {
        public double CalculateDiscount(double total)
        {
            return 0;
        }
    }

    // класс товаров оср что позволяет добавлять новые типы 

    public class Product
    {
        public string Name { get; set; }
        public double Price { get; set; }

        public Product(string name, double price)
        {
            Name = name;
            Price = price;
        }
    }

    // класс калькулятор оср что позволяет добавлять новые типы 

    public class DiscountCalculator
    {
        private IDiscount discount;

        public DiscountCalculator(IDiscount discount)
        {
            this.discount = discount;
        }

        public double ApplyDiscount(double total)
        {
            double discountAmount = discount.CalculateDiscount(total);
            return total - discountAmount;
        }
    }

    //  класс заказа спр управление и чет там

    public class Order
    {
        private List<Tuple<Product, int>> products;
        private IPayment paymentMethod;
        private IDelivery deliveryMethod;
        private DiscountCalculator discountCalculator;
        private INotification notification;

        public Order()
        {
            products = new List<Tuple<Product, int>>();
        }

        public void AddProduct(Product product, int quantity)
        {
            products.Add(new Tuple<Product, int>(product, quantity));
            Console.WriteLine($"добавлен товар: {product.Name} x {quantity}");
        }

        public void SetPayment(IPayment payment)
        {
            paymentMethod = payment;
        }

        public void SetDelivery(IDelivery delivery)
        {
            deliveryMethod = delivery;
        }

        public void SetDiscount(DiscountCalculator calculator)
        {
            discountCalculator = calculator;
        }

        public void SetNotification(INotification notif)
        {
            notification = notif;
        }

        public double CalculateTotal()
        {
            double total = 0;
            foreach (var item in products)
            {
                total += item.Item1.Price * item.Item2;
            }
            return total;
        }

        public double CalculateFinalCost()
        {
            double total = CalculateTotal();

            // применяем скидку
            if (discountCalculator != null)
            {
                total = discountCalculator.ApplyDiscount(total);
            }

            // добавляем стоимость доставки
            if (deliveryMethod != null)
            {
                total += deliveryMethod.CalculateDeliveryCost();
            }

            return total;
        }

        public void ProcessOrder()
        {
            Console.WriteLine("\n=== Обработка заказа ===");

            // показываем товары
            Console.WriteLine("\nТовары в заказе:");
            foreach (var item in products)
            {
                Console.WriteLine($"  - {item.Item1.Name}: {item.Item1.Price} руб. x {item.Item2}");
            }

            // рассчитываем стоимость
            double itemsTotal = CalculateTotal();
            Console.WriteLine($"\nСтоимость товаров: {itemsTotal} руб.");

            if (deliveryMethod != null)
            {
                double deliveryCost = deliveryMethod.CalculateDeliveryCost();
                string deliveryTime = deliveryMethod.GetDeliveryTime();
                Console.WriteLine($"Доставка: {deliveryCost} руб. (время: {deliveryTime})");
            }

            double finalCost = CalculateFinalCost();
            Console.WriteLine($"\nИтого к оплате: {finalCost} руб.");

            // обрабатываем оплату
            if (paymentMethod != null)
            {
                Console.WriteLine("\nОбработка платежа...");
                bool success = paymentMethod.ProcessPayment(finalCost);

                if (success && notification != null)
                {
                    notification.Send($"Ваш заказ на сумму {finalCost} руб. успешно оформлен!");
                }
            }
        }
    }

    //мейн класс

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // создаем товары
            Product product1 = new Product("Ноутбук", 50000);
            Product product2 = new Product("Мышка", 1000);
            Product product3 = new Product("Клавиатура", 3000);

            // создаем заказ
            Order order = new Order();

            // Добавляем товары
            order.AddProduct(product1, 1);
            order.AddProduct(product2, 2);
            order.AddProduct(product3, 1);

            // Выбираем способ оплаты дип грубо говооря зависим от интерфейса??? 
            order.SetPayment(new CreditCardPayment());

            // выбираем способ доставки дип грубо говооря зависим от интерфейса??? 
            order.SetDelivery(new CourierDelivery());

            // устанавливаем скидку  оср можно легко добавить новый тип
            IDiscount discount = new PercentDiscount(10); // 10% скидка
            order.SetDiscount(new DiscountCalculator(discount));

            // выбираем способ увед дип грубо говооря зависим от интерфейса??? 
            order.SetNotification(new EmailNotification());

            // обрабатываем заказ
            order.ProcessOrder();

            Console.WriteLine("\n" + new string('=', 50));
            Console.WriteLine("Пример 2: Другой тип оплаты и доставки");
            Console.WriteLine(new string('=', 50));

            // формируем второй заказ 
            Order order2 = new Order();
            order2.AddProduct(new Product("Телефон", 30000), 1);
            order2.SetPayment(new PayPalPayment());
            order2.SetDelivery(new PickupDelivery());
            order2.SetDiscount(new DiscountCalculator(new FixedDiscount(2000)));
            order2.SetNotification(new SmsNotification());
            order2.ProcessOrder();

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}