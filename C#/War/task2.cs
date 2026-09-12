using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

// task2

namespace C_.War
{
    internal class task2
    {
        public static void task2Main()
        {
            //Наследование и полиморфизм в C#

            List<Character> characters = new List<Character>{};

            Random random = new Random();

            characters.Add(new Warrior("Артур", 150, 25, 50));
            characters.Add(new Mage("Геральд", 90, 40, 100));


            foreach (Character c in characters)
            { 
                c.Attack();
            }
        }
    }
}
