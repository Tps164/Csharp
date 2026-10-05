using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class Player : Entity
    {
        protected int gold;
        protected bool isAlive = true;

        // инквентарь игрока
        public List<Item> inventory = new List<Item>(); // че должно быть в круглых скобках?

        public Player(string name, int health, int maxHealth, int damage, int x, int y) : base(name, health, maxHealth, damage, x, y)
        {
            this.gold = 0;
        }

        public override void Attack() {
            Console.WriteLine($"{name} атакует мечом!");
        }

        public override void Move() {}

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
