using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class Sniper : Robots
    {
        public Sniper(string name, int health, int maxHealth, int baseDamage, int x, int y, int movementRange, int attackRange) 
            : base(name, health, maxHealth, baseDamage, x, y, movementRange, attackRange) {

            this.health = 10;
            if (attackRange <= 1)
                this.attackRange = 3;
            else
                this.attackRange = 3;
            
            this.baseDamage = 90;
        }
    }
}
