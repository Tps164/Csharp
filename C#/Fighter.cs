using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal abstract class Fighter // абстрактный класс
    {
        protected string name;
        protected int hp;
        protected int damage;
        private bool isAlive = false;

        public Fighter(string name, int hp, int damage)
        {
            this.name = name;
            this.hp = hp;
            this.damage = damage;
        }

        public abstract void Attack(Fighter target); // абстрактный метод

        public virtual void TakeDamage(int amount)
        {
            this.hp -= amount;
        }

        public bool GetIsAlive()
        {
            return isAlive;
        }

        public int GetHealth()
        {
            return hp;
        }

        public string GetName()
        {
            return name;
        }
    }
}
