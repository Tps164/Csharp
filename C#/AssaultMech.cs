using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class AssaultMech : Robots
    {
        protected int shield = 30; // энергетический щит

        public AssaultMech(string name, int health, int maxHealth, int baseDamage, int x, int y, int movementRange, int attackRange) : base(name, health, maxHealth, baseDamage, x, y, movementRange, attackRange) {}

        public override void TakeDamage(int incomingDamage)
        {
            if (shield > 0)
            {
                if (incomingDamage >= shield)
                {
                    int leftloverDamage = incomingDamage - shield; // остаток урона после пробития щита
                    shield = 0;
                    base.TakeDamage(leftloverDamage); // наносим остаток урона в здоровье через родителя
                }
                else
                {
                    shield -= incomingDamage; // щит полностью поглотил урон
                }
            }
            else
            {
                base.TakeDamage(incomingDamage); // щита нет, урон идет в здоровье
            }

            if(shield < incomingDamage)
            {
                this.health -= (this.shield - incomingDamage);
            }

            this.shield -= incomingDamage;
        }

        public override void Attack(Robots enemy) // как сделать так чтобы при выполнении условия, метод завершался?
        {
            Random random = new Random();

            int proc = random.Next(0,101); // (число от 0 до 100)
            int critDamage = this.baseDamage * 2;
            
            if(proc > 80) // если вероятность больше 80, то наноситься крит урон
            {
                enemy.TakeDamage(critDamage); // крит урон наносим
                Console.WriteLine("Наносим критический урон");
                return;
            }
            
            enemy.TakeDamage(this.baseDamage);
            return;
        }
        



    }

}
