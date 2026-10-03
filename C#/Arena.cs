using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace C_
{
    internal class Arena
    {
        public static void StartBattle(Robots r1, Robots r2)
        {
            while(r1.GetIsAlive() == true && r2.GetIsAlive() == true)
            {
                // первый бъет второго
                r1.Attack(r2);
                Console.WriteLine($"Робот {r1.GetName()}, ударил робота {r2.GetName()}\nХп осталось: {r2.GetHealth()}"); // про щит не знаю

                // проверка, жип ли второй после удара
                if (!r2.GetIsAlive())  // или r2.GetHealth() <= 0
                {
                    Console.WriteLine($"Робот {r1.GetName()} победил в бою!");
                    Robots.totalfIFights++;
                    break; // выводим из цикла, бой окончен
                }

                r2.Attack(r1);
                Console.WriteLine($"Робот {r2.GetName()}, ударил робота {r1.GetName()}\nХп осталось: {r1.GetHealth()}"); // про щит не знаю

                
                if (!r1.GetIsAlive())
                {
                    Console.WriteLine($"Робот {r2.GetName()} победил в бою!");
                    Robots.totalfIFights++;
                    break; // выводим из цикла, бой окончен
                }

                if (r1.GetHealth() <= 0)
                {
                    r1.SetIsAlive(false);
                    
                    Console.WriteLine($"Робот {r2.GetName()}, победил");
                    Robots.totalfIFights++;
                }
            }
        }
    }
}
