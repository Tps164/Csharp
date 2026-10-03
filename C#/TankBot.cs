using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class TankBot : Robots
    {
        protected int armor = 10;

        public TankBot(string name, int health, int maxHealth, int baseDamage) : base(name, health, maxHealth, baseDamage) {}

        public override void TakeDamage(int incomingDamage)
        {
            int realDamage = incomingDamage - armor;
            if (realDamage < 1) realDamage = 1; // танк всегда получает хотя бы 1 урона

            base.TakeDamage(realDamage); // передаем уменьшенный урон родителю
        }



    }
}
