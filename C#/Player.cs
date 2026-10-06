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


        public Player(string name, int health, int maxHealth, int damage, int x, int y) : base(name, health, maxHealth, damage, x, y)
        {
            this.gold = 0;
        }

        public override void Attack(Entity target) {
            Console.WriteLine($"{this.name} атакует мечом!");
            target.SetHealth(-this.damage); // наносим урон врагу
            Console.WriteLine($"Нанесли врагу {damage} урона!");
        }

        public virtual void Move(int deltaX, int deltaY, char[,] map)
        {
            // Считаем новые координаты куда хочет пойти игрок
            int newX = this.x + deltaX;
            int newY = this.y + deltaY;

            // Проверяем границы карты (например, 10x10)
            if (newX >= 0 && newX < 10 && newY >= 0 && newY < 10)
            {
                // Очищаем старую позицию на карте
                map[this.x, this.y] = '.';

                // Обновляем координаты игрока
                this.x = newX;
                this.y = newY;

                // Ставим игрока на новую позицию на карте
                map[this.x, this.y] = 'P';

                Console.WriteLine($"Игрок переместился на [{this.x}, {this.y}]");
            }
            else
            {
                Console.WriteLine("Туда нельзя идти — стена!");
            }
        }
    }
}
