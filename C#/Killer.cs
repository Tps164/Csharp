using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    // перечесления
    enum Type 
    {
        Enemy,
        Hero,
        Traitor
    }
    // Killer killer = new Killer("Killer", 1000, new byte[] { 0, 0, 10 }, 100, Type.Hero);


    internal class Killer : Robot // наследование, множественного наследования в C# нету
    {
        // он имеет все поля, аксессоры, конструкторы, методы,(либо protected что и класс Robot), которые имеют модификатор доступа, либо public, 
        // получаем весь необходимый фунионал + может дописать еще свой дополнительный функционал,
        // + можем дописать еще свой дополнительный функционал для класса наследника

        // аксессор наследника 
        public int Health { get; set; }

        public Type type;


        // конструтор наследника по умолчанию
        public Killer() {}

        public Killer(string name, int weight, byte[] coordinates, int health, Type type) : base(name, weight, coordinates) // base - обращение к классу родителя, будут переданы в конструктор родителя
        {
            this.Health = health;
            this.type = type;
            //base.PrintValues(); // обращаемся к род. классу, и берем у него класс PrintValues
        }

        //Виртуальные методы
        // overide - ключевое слово, говорит о том что мы переписываем вирутальный метод родителя
        // таким образом, с помощью виртуальных методов мы можем переписывать/дописывать функционал к существующим методам, которые находятся у нас в род. классе

        // если мы обращаемся к методу PrintValues через объект который создан на основе класса Robot, то в таком случае выбирается тот метод, который находиться в основном классе
        // если же мы будем обращаться к точно такому же методу через объект созданный на основе класса Killer, то будет выполняться другой метод, который находиться в классе наследнике

        // не стоит переписывать базовую концепцию класса

        public override void PrintValues()
        {
            //base.PrintValues(); // сначало выполняем функцию родителя, потом выполняем свой код (необязательно)
            Console.WriteLine(this.Name + " weight: " + this.Weight + ". ");
            

            Console.WriteLine("Health: " + this.Health);

            if (this.type == Type.Hero)
                Console.WriteLine("He is hero!");
        } 

        // метод наследника
        public void Lazer()
        {
            Console.WriteLine("Lazer shooting");
            base.surname = "Doe"; // this.surname - тоже можно
        }
    }
}
