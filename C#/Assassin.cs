using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace C_
{
    internal class Assassin : Fighter
    {
        Random random = new Random();
        //int probability = random.Next(0, 101);


        public Assassin(string name, int hp, int damage) : base(name, hp, damage)
        {
            if (hp > 75)
                this.hp = 75;

            if (damage > 75)
                this.damage = 75;
        }

        public override void Attack(Fighter target)
        {

        } // абстрактный метод

    }
}
