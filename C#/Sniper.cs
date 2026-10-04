using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class Sniper : Robots
    {
        public Sniper(string name, int x, int y)
            : base(name, health: 70, maxHealth: 70, baseDamage: 120, x, y, movementRange: 1, attackRange: 1)
        {

            this.health = 10;
            if (attackRange <= 1)
                this.attackRange = 3;
            else
                this.attackRange = 3;
            
            this.baseDamage = 90;
        }
    }
}
