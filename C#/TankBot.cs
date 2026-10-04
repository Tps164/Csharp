using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class TankBot : Robots
    {
        protected int armor = 10;

        // Принимаем только имя и координаты, а в base передаем фиксированные статы танка!
        public TankBot(string name, int x, int y)
            : base(name, health: 150, maxHealth: 150, baseDamage: 15, x, y, movementRange: 1, attackRange: 1)
        {
        }

        public override void TakeDamage(int incomingDamage)
        {
            int realDamage = incomingDamage - armor;
            if (realDamage < 1) realDamage = 1; // танк всегда получает хотя бы 1 урона

            base.TakeDamage(realDamage); // передаем уменьшенный урон родителю
        }



    }
}
