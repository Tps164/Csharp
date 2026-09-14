using System;
using System.Collections.Generic;
using System.Text;

namespace C_.Animal
{
    internal class Dog : Animal
    {
        // Конструктор собаки передает имя наверх родителю через : base(name)
        public Dog(string name) : base(name)
        {
        }

        public override void MakeSound() // переопределяем метод который есть у родительского класса
        {
            Console.WriteLine("Гав");
        }
    }
}
