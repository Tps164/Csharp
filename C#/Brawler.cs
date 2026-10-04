using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class Brawler : Robots
    {
        public Brawler(string name, int x, int y)
            : base(name, health: 150, maxHealth: 150, baseDamage: 120, x, y, movementRange: 1, attackRange: 1) // жетско зашитые уникальные характеристики класса(предеаем родителю)
        {   
        }
        // еще в конструкторе можно ставить значения по умолчанию в параметрах конструктора
    }
}
