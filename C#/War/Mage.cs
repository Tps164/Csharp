using System;
using System.Collections.Generic;
using System.Text;

namespace C_.War
{
    internal class Mage : Character
    {
        int mana;

        public Mage(string name, int hp, int damage, int mana) : base(name, hp, damage)
        {
            this.mana = mana;
        }

        public override void Attack()
        {
            mana--;
            Console.WriteLine("Наложено заклинание");
        }
    }
}