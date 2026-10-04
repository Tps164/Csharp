using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class Player : Entity
    {
        protected int gold;

        // инквентарь игрока
        public List<Item> inventory = new List<Item>(); // че должно быть в круглых скобках?

        public Player(string name, int health, int maxHealth, int damage, int x, int y, int gold) : base(name, health, maxHealth, damage, x, y)
        {
            this.gold = 0;
        }

        public override void Attack() {
            Console.WriteLine($"{name} атакует мечом!");
        }

        public override void Move() {}


    }
}
