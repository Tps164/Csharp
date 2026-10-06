using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class Monster : Entity
    {
        public Monster(string name, int health, int maxHealth, int damage, int x, int y) : base(name, health, maxHealth, damage, x, y)
        {
        }


        public override void Attack(Entity target) {
            target.SetHealth(damage);
            Console.WriteLine($"Монстр нанес игроку {damage} урона!");
        }
        public override void Move() { }
    }
}
