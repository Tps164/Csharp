using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace C_
{
    internal class Dungeon
    {
        // Карта и список сущностей
        char[,] map = new char[10, 10]; // игровая карта
        public List<Entity> entities = new List<Entity>();
        public Item chest;

        
        
        
        public void GenerateMap()
        {
            Random random = new Random();


            // в C# есть foreach


            for (int i = 0; i < 10; i++) {
                for (int j = 0; j < 10; j++)
                {
                    map[i, j] = '.';
                }
            }

            Player player = new Player("Герой", 100, 20, 10, random.Next(0,10), random.Next(0,10));
            Goblin goblin = new Goblin("Гоблин", 50, 10, 10, random.Next(0, 10), random.Next(0, 10));
            Orc orc = new Orc("Орк", 120, 25, 10, random.Next(0, 10), random.Next(0, 10));

            // добавляем их в общий список сущностей
            entities.Add(player);
            entities.Add(goblin);
            entities.Add(orc);

            // отмечаем их на карте буквами
            map[player.GetX(), player.GetY()] = 'P';
            map[goblin.GetX(), goblin.GetY()] = 'G';
            map[orc.GetX(), orc.GetY()] = 'O';

            // выход из подземелья (E) и сундук (I) тоже можно раскидать рандомно
            map[random.Next(0, 10), random.Next(0, 10)] = 'E';
            map[random.Next(0, 10), random.Next(0, 10)] = 'I';

            

        }
        
        
        // метод для отрисовки карты в консоли
        public void DrawMap()
        {
            for(int i = 0; i < 10; i++)
            {
                for(int j = 0; j < 10; j++)
                {
                    Console.WriteLine(map[i, j] + " ");
                }
                Console.WriteLine();
            }
        }        
    }
}