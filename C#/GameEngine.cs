using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class GameEngine
    {
        public void StartGame(char[,] map)
        {
            Random random = new Random();

            Player player = new Player("Герой", 100, 20, 10, random.Next(0, 10), random.Next(0, 10));
            Goblin goblin = new Goblin("Гоблин", 50, 10, 10, random.Next(0, 10), random.Next(0, 10));
            Orc orc = new Orc("Орк", 120, 25, 10, random.Next(0, 10), random.Next(0, 10));

            List<Item> items = new List<Item>();


            while (.isAlive && map[][] = 'E')
            {


                Console.WriteLine("Куда хотите пойти?");
                char choise;
                Convert.ToChar(Console.ReadLine(choise));
                switch (choise)
                {
                    case 'W':
                        if (map[player.GetX() - 1, player.GetY()] == '.')
                        {
                            map[player.GetX(), player.GetY()] = map[player.GetX() - 1, player.GetY()];
                            break;
                        } else if (map[player.GetX() - 1, player.GetY()] == 'G')
                        {
                            player.Attack();
                            goblin.Attack();
                            break;
                        } else if (map[player.GetX() - 1, player.GetY()] == 'O')
                        {
                            player.Attack();
                            orc.Attack();
                            break;
                        } else if(map[player.GetX() - 1, player.GetY()] == 'I')
                        {
                            items.Add(map[player.GetX() - 1, player.GetY()]);
                            break;
                        } else if(map[player.GetX() - 1, player.GetY()] == 'I')
                        {
                            Console.WriteLine("Вы выиграли!");
                            return;
                        }

                    case 'A':
                        map[player.GetX(), player.GetY()] = map[player.GetX(), player.GetY() - 1];
                        break;
                    case 'S':
                        map[player.GetX(), player.GetY()] = map[player.GetX() + 1, player.GetY()];
                        break;
                    case 'D':
                        map[player.GetX(), player.GetY()] = map[player.GetX(), player.GetY() - 1];
                        break;
                }

                //if (map[player.GetX(), player.GetY()] == '.')
                //{
                    
                //}

            }

        }
    }
}
