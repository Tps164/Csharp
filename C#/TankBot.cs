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
            this.health -= (incomingDamage - armor);
        }



    }
}
