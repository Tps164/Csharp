using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class ProductPackMain
    {
        public static void ProductPackacgeMain() { 
            List<ProductBatch> warehouse = new List<ProductBatch>();
            // внутри треугольных скобок обязательно нужно указать тип: List<ProductBatch>
            // в круглых скобках передавать переменную не нужно (ты же создаешь пустой список)
            
            // Создаем объект и сразу сохраняем в переменную
            ProductBatch bear = new ProductBatch("Мишка", 100, "02.01.23");

            warehouse.Add(bear); // добавили в список(List)(Cклад)

            // работаем напрямую с переменной (безопасно и понятно)

            bear.Sell(12);
            bear.Sell(1232);
            bear.Sell(14);
            bear.Sell(100);
            bear.WriteOff(101);
            bear.WriteOff(10);
            bear.WriteOff(21);
            bear.WriteOff(2201);
            bear.ShowFullReport();
        }
    }
}
