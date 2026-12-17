using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Product product1 = new Product(Console.ReadLine(), int.Parse(Console.ReadLine()));
            Product product2 = new Product("Мандарин", 66);
            Product product3 = new Product("Велосипед", 15000);
            Product product4 = new Product("Осциллограф", 30000);
            List<Product> list1 = new List<Product>();
            list1.Add(product1);
            list1.Add(product2);
            list1.Add(product3);
            list1.Add(product4);
            Provider prov1 = new Provider("Амид");
            Order order1 = new Order(list1, prov1);
            Manager man1 = new Manager();

            man1.PrintFullInfo(product1); man1.PrintFullInfo(product2); man1.PrintFullInfo(product3); man1.PrintFullInfo(product4);
            man1.PrintFullInfo(prov1); man1.PrintFullInfo(order1);



        }
    }

    public interface IPrinter<T>
    {
         void PrintFullInfo(T el);
    }

    public interface IWildberries
    {

        long Id {  get; }

        void PrintInfo();
    }

    public class Provider:IWildberries
    {
        private string _name;
        public string Name
        {
            get => _name;
        }

        private static long ProvidersCount = 0;
        private long _id;
        public long Id
        {
            get { return _id; }
        }

        public Provider(string name)
        {
            ProvidersCount++;
            this._name = name;
            this._id += ProvidersCount;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Имя поставщика {this._name}, Айди поставщика: {this._id}");
        }
    }

    public class Order : IWildberries
    {
        private List<Product> currentOrder = new List<Product>();

        private Provider provider;

        private long _id;
        public long Id
        {
            get { return _id; }
        }
        private static long OrdersCount = 0;

        public Order(List<Product> productsList, Provider provider)
        {
            OrdersCount++;
            this.currentOrder = productsList;
            this.provider = provider;
            this._id += OrdersCount;
        }
        public void PrintInfo()
        {
            Console.WriteLine("Товары в заказе:");
            foreach (Product product in currentOrder)
            {
                product.PrintInfo();
            }

            this.provider.PrintInfo();

            Console.WriteLine($"Айди заказа: {this._id}");
        }
    }

    public class Product : IWildberries
    {
        private long _id;
        public long Id
        {
            get { return _id; }
        }

        private string _name;
        public string Name
        {
            get => _name;
        }

        private double _price;
        public double Price
        {
            get => _price;
        }

        private static long ProductsCount = 0;

        public Product(string name, double price)
        {
            ProductsCount++;
            this._name = name;
            this._id += ProductsCount;
            this._price=price;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Название продукта {this._name}, Цена продукта: {this._price},Айди продукта: {this._id}");
        }
    }

    public class Manager: IPrinter<IWildberries>
    {
        public void PrintFullInfo(IWildberries el)
        {
            
                el.PrintInfo();
        }
    }

}
