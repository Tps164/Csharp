using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class Knight : Fighter
    {
        public Knight(string name, int hp, int damage) : base(name, hp, damage) {
            if(hp < 120)
                this.hp = 120;
        }

        public override void Attack(Fighter target)
        {
            target.TakeDamage(damage);
            //throw new NotImplementedException();
        }

        public override void TakeDamage(int amount)
        {
            base.TakeDamage(amount);
        }
    }
}
