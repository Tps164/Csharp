using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal abstract class Entity // internal - это модификатор доступа // abstact - этот класс лишь черновик(создать объект от него не получиться)
    {
        protected string name;
        protected int health;
        protected int maxHealth;
        protected int damage;
        protected int x;
        protected int y;
        protected bool isAlive = true;


        public Entity(string name, int health, int maxHealth, int damage, int x, int y) {
            this.name = name;
            this.health = health;
            this.maxHealth = maxHealth;
            this.damage = damage;
            this.x = x;
            this.y = y;
        
        } 

        public virtual void Move() {}

        // virtual - есть тело, наследник не обязан реализовывать / abstrart - нету тела (токо сигнатура), наследник обязан реализовать 

        public int GetX()
        {
            return x;
        }

        public int GetY()
        {
            return y;
        }

        public int GetHealth()
        {
            return health;
        }

        public void SetHealth(int health)
        {
            this.health += health;
        }

        public bool GetIsAlive()
        {
            return isAlive;
        }

        public abstract void Attack(Entity target);


    }
}
