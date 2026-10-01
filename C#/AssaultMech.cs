using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class AssaultMech : Robots
    {
        protected int shield = 30; // энергетический щит

        public AssaultMech() : base(name, health, maxHealth, baseDamage) {}

        public override void TakeDamage(int incomingDamage)
        {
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
                enemy.GetIsAlive() -= critDamage;
                return;
            }
            
            enemy.GetHealth() -= this.baseDamage;
            return;
        }
        



    }

}
