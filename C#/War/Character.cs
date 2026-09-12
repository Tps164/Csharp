using System;
using System.Collections.Generic;
using System.Text;

namespace C_.War
{
    internal class Character
    {
        protected string name;
        protected int hp;
        protected int damage;

        public Character(string name, int hp, int damage) {
            this.name = name; // инициализация полей, правельная?
            this.hp = hp;
            this.damage = damage;
        }

        public virtual void Attack() // что значит virtual?
        {
            Console.WriteLine("Вы начали атаку!");
        }
    }
}