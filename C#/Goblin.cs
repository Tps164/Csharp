using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class Goblin : Monster
    {
        public Goblin(string name, int health, int maxHealth, int damage, int x, int y) : base(name, health, maxHealth, damage, x, y)
        {
        }

        public int GetX()
        {
            return x;
        }

        public int GetY()
        {
            return y;
        }
    }
}
