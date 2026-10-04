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

        protected int x = 0;
        protected int y = 0;

        protected int movementRange; // дальность ходьбы (сколько клеток может пройти за раз)
        protected int attackRange; // дальность атаки (на каком расстоянии может ударить)

        public static int totalfIFights = 0; // общее колво проведенных матчей

        public Robots(string name, int health, int maxHealth, int baseDamage, int x, int y, int movementRange, int attackRange)
        {
            this.name = name;
            this.health = health;
            this.maxHealth = maxHealth;
            this.baseDamage = baseDamage;
            this.isAlive = true;
            //this.Armor = health / 2;

            this.x = x;
            this.y = y;
            this.movementRange = movementRange;
            this.attackRange = attackRange;
        }

        public static void ShowArenaStats()
        {
            Console.WriteLine($"Всего боев сыграно: {totalfIFights}");
        }

        public virtual void TakeDamage(int incomingDamage)
        {

            this.health -= incomingDamage;

            if (this.health <= 0)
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

        public int GetX()
        {
            return x;
        }

        public int GetY()
        {
            return y;
        }

        public int GetAttackRange()
        {
            return attackRange;
        }

        public void Movement(Robots[,] movements, int newX, int newY)
        {
            int tempx = 0;
            int tempy = 0;


            if (newX < 0 || newX >= 5 || newY < 0 || newY >= 5)
            {
                Console.WriteLine("Слишком далеко! Робот вышел за пределы поля!");
                return;
            }

            movements[this.x, this.y] = null;

            this.x = newX;
            this.y = newY;

            movements[this.x, this.y] = this; // че делает эта строчка?

        }

        public void DistanceCalc(Robots r1, Robots r2)
        {
            int distance = Math.Abs(r1.GetX() - r2.GetX()) + Math.Abs(r1.GetY() - r2.GetY());
            
            if(distance <= r1.GetAttackRange()) {
                Console.WriteLine("Цель в зоне поражения! Огонь!");
                r1.Attack(r2);
            } else
            {
                Console.WriteLine("Цель слишком далеко, не достаем!");
            }
             
        }
    }
}
