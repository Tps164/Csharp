using System;
using System.Collections.Generic;
using System.Text;

namespace C_.War
{
    // Дочерний класс (наследуется от Character)

    internal class Warrior : Character // : Character ( класс Warrior наследуется от класса Character
    {
        int armor;

        public Warrior(string name, int hp, int damage, int armor) : base(name, hp, damage)
        {
            this.armor = armor;
        }

        // : base(name, hp, damage) // дочерний класс, осталвяет на родительский класс,
        // задание, инициализировать его поля name,hp,damage самому.
        // чтобы не дублировать у себя код

        public override void Attack()
        {
            armor /= 2;
            Console.WriteLine("Удар мощным мечем!");
        }    
    }
}