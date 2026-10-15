using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace C_
{
    internal class Product1
    {
        public string Name { get; set; } 
        public decimal Price { get; set; } 
        public int Quantity { get; set; } 
        public string Category { get; set; } 
        
        
        public Product1(string Name, decimal Price, int Quantity, string Category) {
            this.Name = Name;
            this.Price = Price;
            this.Quantity = Quantity;
            this.Category = Category;
        }

        public void ShowProduct()
        {
            Console.WriteLine(this.Name, this.Price, this.Quantity, this.Category);
        }
    }
}
