using System;

namespace C_
{
    internal class BattleManager
    {
        public static void PrintGrid(Robots[,] grid)
        {
            Console.WriteLine("\nТекущая карта поля (5x5):");

            for (int i = 0; i < grid.GetLength(0); i++)
            {
                for (int j = 0; j < grid.GetLength(1); j++)
                {
                    // Проверяем, кто находится в этой ячейке матрицы
                    if (grid[i, j] == null)
                    {
                        Console.Write(". "); // Пустая клетка
                    }
                    else if (grid[i, j] is Sniper)
                    {
                        Console.Write("S "); // Снайпер
                    }
                    else if (grid[i, j] is Brawler)
                    {
                        Console.Write("B "); // Бравлер
                    }
                }
                Console.WriteLine(); // Перенос строки после каждой строки матрицы
            }
        }

        public static void StartBattle()
        {
            // 1. Создаем поле 5 на 5
            Robots[,] grid = new Robots[5, 5];

            // 2. Создаем роботов и ставим их на разные координаты 
            Sniper sniper = new Sniper("Снайпер", 0, 0);       // Снайпер в левом верхнем углу
            Brawler brawler = new Brawler("Бравлер", 4, 4);   // Бравлер в правом нижнем углу

            // Расставляем их на нашей карте-матрице
            grid[0, 0] = sniper;
            grid[4, 4] = brawler;

            Console.WriteLine("=== БИТВА НАЧИНАЕТСЯ ===\n");

            int round = 1;

            // 3. Игровой цикл (раунды)
            while (sniper.GetIsAlive() && brawler.GetIsAlive())
            {
                Console.WriteLine($"\n--- Раунд {round} ---");

                PrintGrid(grid);

                // Проверяем дистанцию и атакуем
                sniper.DistanceCalc(sniper, brawler);
                if (!brawler.GetIsAlive())
                {
                    Console.WriteLine($"{brawler.GetName()} уничтожен! Победил {sniper.GetName()}!");
                    break;
                }

                brawler.DistanceCalc(brawler, sniper);
                if (!sniper.GetIsAlive())
                {
                    Console.WriteLine($"{sniper.GetName()} уничтожен! Победил {brawler.GetName()}!");
                    break;
                }

                // Сближение: сдвигаем снайпера вправо-вниз (если позволяет поле), а бравлера влево-вверх
                // (Используем наш метод Movement)
                if (sniper.GetX() < 4 && sniper.GetY() < 4)
                {
                    sniper.Movement(grid, sniper.GetX() + 1, sniper.GetY() + 1);
                    Console.WriteLine($"{sniper.GetName()} шагает ближе. Новые координаты: [{sniper.GetX()}, {sniper.GetY()}]");
                }

                round++;

                // Защита от бесконечного цикла, если оба промахиваются или далеко
                if (round > 20)
                {
                    Console.WriteLine("Ничья! Время боя вышло.");
                    break;
                }
            }

            Console.WriteLine("\n=== БИТВА ОКОНЧЕНА ===");
        }
    }
}