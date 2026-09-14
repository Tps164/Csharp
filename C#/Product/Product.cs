using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;

namespace C_
{
    internal class Product
    {
        // поля
        private string title;
        private decimal price;
        private int countInStock;

        // конструктор
        public Product(string title, decimal price, int countInStock)
        {
            this.title = title;
            this.price = price;
            this.countInStock = countInStock;
        }


        /*
        Геттер(Getter) — метод, который дает посмотреть(вернуть через return)
        скрытое поле.
        
        Сеттер(Setter) — метод, который разрешает изменить скрытое поле,
        но проверяет новое значение на адекватность(как раз твоя идея с
        проверкой if (newPrice< 0)).
        */

        public string GetTitle()
        {
            return this.title;
        }

        public decimal GetPrice()
        {
            return this.price;
        }

        public int GetCountInStock()
        {
            return this.countInStock;
        }


        public void SetPrice(decimal newPrice)
        {
            if (newPrice < 0)
            {
                this.price = 0;
            } else
            {
                this.price = newPrice;
            }

        }

        public void ShowInfo()
        {
            Console.WriteLine($"Название: {this.title}, Цена: {this.price}, Количество на складе: {this.countInStock}");
        }
    }
}