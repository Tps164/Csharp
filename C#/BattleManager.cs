using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class BattleManager
    {
        public static void StartBattle()
        {
            // создаем поле 5 на 5
            Robots[,] grid = new Robots[5, 5];

            // создаем роботов и ставим их на разные координаты 
            Sniper sniper = new Sniper("Снайпер", 80, 80, 30, 0, 0, 2, 3); 
            Brawler brawler = new Brawler("Бравлер", 150, 150, 25, 4, 4, 1, 1);

            // расставлем их на нашей карте-матрице
            grid[0, 0] = sniper;
            grid[4, 4] = brawler;

            // Игровой цикл(раунды)
            bool battleIsOn = true;
            while (battleIsOn) {
                // тут мы будем рисовать поле, двигать роботов и проверять расстояние

                
            }

        }
        //string pole[,] = "";
        //string pole = "x x x x x x\nx x x x x x\nx x x x x x\nx x x x x x\nx x x x x x\n";
    }
}
