using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class MonsterVsPlayerGameMain
    {
        public static void GameMain()
        {
            char[,] map = new char[10, 10];
            Player player = new Player("Игрок", 100, 100, 20, 0, 0);
            Orc orc = new Orc("Орк", 100, 100, 20, 5, 1);
            Goblin goblin = new Goblin("Гоблин", 100, 100, 20, 1, 5);

            GameEngine.StartGame(map, player, orc, goblin);
        }
    }
}
