using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class ProductMain
    {
        public static void ProductMain1()
        {
            List<Product1> products = new List<Product1>();

            products.Add(new Product1("Меч", 1200, 21, "Оружие"));
            products.Add(new Product1("Зелье", 300, 21, "Хилка"));
            products.Add(new Product1("Меч", 1200, 21, "Оружие"));
            products.Add(new Product1("Щит", 200, 21, "Защита"));
            products.Add(new Product1("Меч", 1200, 21, "Оружие"));
            products.Add(new Product1("Меч", 1200, 21, "Оружие"));
                                                                
            var weaponProducts = products.Where(x => x.Category == "Оружие");
            foreach(var p in weaponProducts)
            {
                p.ShowProduct();
            }

            var sortedProducts = products.OrderByDescending(x => x.Price).ToList();

            decimal totalValue = products.Sum(x => x.Price * x.Quantity);
            Console.WriteLine("Общая сумма на складе: " + totalValue);

            var firstLowStock = products.FirstOrDefault(x => x.Quantity == 3);

            var expensiveNames = products.Where(x => x.Price > 1000).Select(x => x.Name).ToList();
            foreach (var name in expensiveNames)
            {
                Console.WriteLine(name);
            }

            foreach (var i in products)
            {
                i.ShowProduct();
            }

        }



    }
}
