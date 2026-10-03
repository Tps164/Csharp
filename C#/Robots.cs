using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class Robots
    {
        protected string name; // модуль робота
        protected int health; // текущее здоровье
        protected int maxHealth; // максимальное здоровье для починки;
        protected int baseDamage; // базовый урон
        protected bool isAlive; // жив ли робот
        //public int Armor; // броня

        public static int totalfIFights = 0; // общее колво проведенных матчей

        public Robots(string name, int health, int maxHealth, int baseDamage)
        {
            this.name = name;
            this.health = health;
            this.maxHealth = maxHealth;
            this.baseDamage = baseDamage;
            this.isAlive = true;
            //this.Armor = health / 2;
        }

        public static void ShowArenaStats()
        {
            Console.WriteLine($"Всего боев сыграно: {totalfIFights}");
        }

        public virtual void TakeDamage(int incomingDamage)
        {

            this.health -= incomingDamage;
        
            if(this.health <= 0)
            {
                this.health = 0;
                this.isAlive = false; // робот погиб
            }
        
        }

        public virtual void Attack(Robots enemy)
        {
        }

        public void Repair()
        {
            this.health += (this.maxHealth - this.health);
        }

        public string GetName()
        {
            return this.name;
        }

        public int GetHealth()
        {
            return this.health;
        }

        public bool GetIsAlive()
        {
            return this.isAlive;
        }

        public void SetIsAlive(bool isAlive)
        {
            // присваиваем новое значение полю
            this.isAlive = isAlive; // сеттер
        }

        public void SetHealth(int health)
        {
            this.health = health;
        }
    }
}
