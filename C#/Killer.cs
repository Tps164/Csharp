using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class Killer : Robot // наследование, множественного наследования в C# нету
    {
        // он имеет все поля, аксессоры, конструкторы, методы,(либо protected что и класс Robot), которые имеют модификатор доступа, либо public, 
        // получаем весь необходимый фунионал + может дописать еще свой дополнительный функционал,
        // + можем дописать еще свой дополнительный функционал для класса наследника

        // аксессор наследника 
        public int Health { get; set; }

        // конструтор наследника по умолчанию
        public Killer() {}

        public Killer(string name, int weight, byte[] coordinates, int health) : base(name, weight, coordinates) // base - обращение к классу родителя, будут переданы в конструктор родителя
        {
            this.Health = health;
            base.PrintValues(); // обращаемся к род. классу, и берем у него класс PrintValues
        }

        // метод наследника
        public void Lazer()
        {
            Console.WriteLine("Lazer shooting");
            base.surname = "Doe"; // this.surname - тоже можно
        }
    }
}
