using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    // Дочерний класс (наследуется от Character)

    internal class Warrior : Character
    {
        int armor;

        //public Warrior(string name, int hp, int damage) : base(name, hp, damage)
        //{
        //}

        public override void Attack()
        {
            armor /= 2;
            Console.WriteLine("Удар мощным мечем!");
        }    
    }
}
