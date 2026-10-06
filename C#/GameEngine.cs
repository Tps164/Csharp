using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class GameEngine
    {
        public void StartGame(char[,] map, Player player, Orc orc, Goblin goblin)
        {
            Random random = new Random();

            List<Item> items = new List<Item>();

            int xod = 0;


            while (player.GetIsAlive() || map[player.GetX(), player.GetY()] = 'E')
            {

                Console.WriteLine("Куда хотите пойти?");
                char choice = Console.ReadKey(true).KeyChar; // че это значит
                                                             //  Console.KeyAvailable // че это?

                switch (choice)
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
                        } else if (map[player.GetX() - 1, player.GetY()] == 'I')
                        {
                            items.Add(map[player.GetX() - 1, player.GetY()]);
                            break;
                        } else if (map[player.GetX() - 1, player.GetY()] == 'I')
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

<<<<<<< Updated upstream

                if (xod == xod++) // добавить в кейсы ++xod, (проверка на ход игрока)
                {
                    (map[player.GetX(), player.GetY()]) - (map[orc.GetX(), orc.GetY()]) - 1;
                    if () // проверка вокруг монстра такая же как раньше была у игрока в switch case
                    // вокруг себя проверяет(на наличие 'P'

                }

                char vvodpol;
                Console.ReadLine(vvodpol)

                if (vvodpol = 'I') {
                    foreach (Item el in items)
                    {
                        Console.WriteLine(el);

                        if(el = items.type)
                        {
                            Console.WriteLine("Хотите использовать зелье?");
                            SetHealth(items.type); // я должен обращаться к type через цикл?, и вообще type это зелье или нет?
                            items.Remove(items.type);
                        }

                    }
                
                }

                
=======
                // ОТАНОВИЛСЯ НА ИИ МОНСТРОВ
>>>>>>> Stashed changes

                //if (map[player.GetX(), player.GetY()] == '.')
                //{
                    
                //}

            }

        }
    }
}
