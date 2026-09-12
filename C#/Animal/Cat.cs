using System;
using System.Collections.Generic;
using System.Text;

namespace C_.Animal
{
    internal class Cat : Animal
    {
        public Cat(string name) : base(name)
        {
        } // :P

        public override void MakeSound() // переопределяем метод который есть у родительского класса
        {
            Console.WriteLine("Мяу");
        }
    }
}
