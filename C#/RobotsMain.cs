using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class RobotsMain
    {
        public static void RobotMain()
        {
            try
            {
                AssaultMech bot1 = new AssaultMech("Штурмович", 120, 120, 20, 3, 4, 10, 40);
                TankBot bot2 = new TankBot("Танк", 0, 4); // не создал конструкторов, и забыл про логику isAlive

                Arena.StartBattle(bot1, bot2);

                Robots.ShowArenaStats();
            } catch (Exception ex) {
                Console.WriteLine(ex.Message);
            }
            }
    }
}
