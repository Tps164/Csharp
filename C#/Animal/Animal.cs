using System;
using System.Collections.Generic;
using System.Text;

namespace C_.Animal
{
    internal class Animal
    {
        // Поле для имени (делаем защищенным, чтобы дети видели)
        protected string name;

        // Конструктор родителя
        public Animal(string name)
        {
            this.name = name;
        }

        // Виртуальный метод, который можно переопределять
        public virtual void MakeSound()
        {
            Console.WriteLine("Животное издает звук");
        }
        
        
    }
}