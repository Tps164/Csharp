using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class Pet
    {
        private string name;
        private int health = 100;
        private int energy = 50;
        private int level = 1;
        
        public Pet(string name)
        {
            this.name = name;
        }

        public void Eat()
        {
            this.energy += 20;

            if(this.energy >= 100)
            {
                this.energy = 100;
                Console.WriteLine("Максимальная энергия");
            }
        }

        public void Sleep()
        {
            this.energy += 50;
            if(this.energy > 100)
            {
                this.energy = 100;
            }
        }
    
        public void Figth(Pet enemy)
        {
            if(this.energy < 10)
            {
                Console.WriteLine("Питомец спит");
            } else
            {
                this.energy -= 10;
                enemy.health -= 15;
            }

            if (enemy.health <= 0)
            {
                this.level++;
                Console.WriteLine($"{this.name} победил в бою!");
            }
        }

        public void ShowStatus()
        {
            Console.WriteLine($"Имя: {this.name}, Здоровье: {this.health}, Энергия: {this.energy}, Лвл: {this.level}");
        }
    }
}