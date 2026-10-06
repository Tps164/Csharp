using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;
namespace C_
{
    internal class GameEngine
    {
        public static void StartGame(char[,] map, Player player, Orc orc, Goblin goblin)
        {
            Random random = new Random();

            // добавляем в инвентарь игрока, предметы
            player.inventory.Add(new Item("Малое зелье", "Potion", 20));

            // Главный игровой цикл
            while (player.GetIsAlive() && map[player.GetX(), player.GetY()] != 'E')
            {
                Console.Clear(); // Очищаем консоль от старого мусора

                // Рисуем текущую карту поля
                for (int i = 0; i < 10; i++)
                {
                    for (int j = 0; j < 10; j++)
                    {
                        Console.Write(map[i, j] + " ");
                    }
                    Console.WriteLine();
                }

                Console.WriteLine($"Здоровье игрока: {player.GetHealth()}");
                Console.WriteLine("Куда хотите пойти? (W, A, S, D) или нажмите 'I' для инвентаря:");
                char choice = Console.ReadKey(true).KeyChar; // Console.ReadKey(true) считывает одну любую нажатую клавишу на лету (без нажатия Enter и без вывода символа на экран).
                                                             // Флаг true скрывает эхо-печать (чтобы буква не двоилась в консоли).
                                                             // Console.KeyAvailable — это проверка, нажал ли пользователь вообще хоть какую-то клавишу прямо сейчас
                                                             
                switch (choice)
                {
                    case 'W':
                    case 'w':
                        player.Move(-1, 0, map); // сдвигаем вверх по диагонали X
                        break;
                    case 'A':
                    case 'a':
                        player.Move(0, -1, map); // сдвигаем вниз по диагонали X
                        break;
                    case 'D':
                    case 'd':
                        player.Move(0, +1, map); // сдвигаем влево по Y
                        break;
                    case 'S':
                    case 's':
                        player.Move(+1, 0, map); // сдвигаем вправо по Y
                        break;

                    // 2. Открытие инвентаря по клавише 'I'
                    case 'I':
                    case 'i':
                        Console.WriteLine("Ваш инвентарь: ");
                        foreach(Item el in player.inventory)
                        {
                            // Выводим предмет(предполагаем что у Item есть метод ShowItem или переопределяем ToString)
                            Console.WriteLine($"Предмет: {el.name}, Сила: {el.power}");

                            Console.WriteLine("Хотите использовать зелье? (y/n)");
                            char answer = Console.ReadKey(true).KeyChar;
                            
                            if (answer == 'y' && el.type == "Potion") // не понятно что делают все поля у item, и почему сравниваем именно с Potion, если он нигде не написан(нигде не написано что именно в инвенторе)
                            {
                                player.SetHealth(el.power); // лечим игрока
                                player.inventory.Remove(el);           // удаляем зелье из инвенторя
                                Console.WriteLine("Зелье использовано!");
                                break; // выходим из foreach, т.к. список изменился
                            }

                        }
                        break;
                }

                // логика хода монстров (можно дописать позже)
                // здесь будет проверка расстояния до орка/гоблина и их ответные удары, если они рядом.

                //map[player.GetX(), player.GetY()] - map[orc.GetX(), orc.GetY()];

                // растояние по x и y

                //формула с модулем
                int distanceX = Math.Abs(player.GetX() - orc.GetX());
                int distanceY = Math.Abs(player.GetY() - orc.GetY());

                // фигня получилась(лоигка не верная)
                int distance = distanceX + distanceY; // расстояние от игрока до орка
                
                // я не увидел у нас поля у монстров(на скоко клеток они бъют, поэтому беру 1 клетку как минимальное расстояние для удара
                if(distance <= 1)
                {
                    orc.Attack(player); // у монстров не реализован метод атаки
                }


            }

            Console.WriteLine("Игра окончена!");
        }
    }
}