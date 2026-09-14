using System;
using System.Collections.Generic;
using System.Text;

namespace C_.Animal
{
    internal class Cow : Animal
    {
        public Cow(string name) : base(name)
        {
        }

        public override void MakeSound() // переопределяем метод который есть у родительского класса
        {
            Console.WriteLine("Мууу");
        }
    }
}
