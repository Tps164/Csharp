using System;
using System.Collections.Generic;
using System.Text;

namespace C_.Animal
{
    internal class task3
    {
        public static void task3Main()
        {
            // Создаем список, в котором могут лежать любые животные (и коты, и собаки, и коровы)
            List<Animal> animals = new List<Animal>{};

            Cat cat = new Cat("Барсик");

            // Добавляем объекты в список прямо при создании (используя конструкторы с именами!)
            animals.Add(cat);
            animals.Add(new Dog("Бобик"));
            animals.Add(new Cow("Буренка"));

            // Пробегаем по списку и заставляем каждого издать свой уникальный звук
            foreach (Animal a in animals)
            {
                a.MakeSound(); // полиморфизм в действии!
            }
        }
    }
}
