using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class task5
    {
        public static void task5Main()
        {
            List<Car> garage = new List<Car>{};

            garage.Add(new Car("bmw", 90, 47000));
            garage.Add(new Car("kia", 120, 124000));
            garage.Add(new Car("bmw", 60, 32000));
            // метод .Add() для списка машин ожидает уже готовую созданную машину,
            // а не отдельные кусочки данных

            foreach (Car i in garage)
            {
                Console.WriteLine("Машина :" + i);
            }
        }
    }
}
