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
                AssaultMech bot1 = new AssaultMech();
                TankBot bot2 = new AssaultMech(); // не создал конструкторов, и забыл про логику isAlive

                Arena.StartBattle(bot1, bot2);

                Robots.ShowArenaStats();
            } catch (Exception ex) {
                Console.WriteLine(ex.Message);
            }
            }
    }
}
