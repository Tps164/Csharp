using System;
using System.Collections.Generic;
using System.Text;

//Цикл for, while и do while. Операторы циклов

namespace C_
{
    internal class lesson6
    {
        public static void lesson6Main()
        {
            for (byte i = 0; i <= 10; i++)
            {
                Console.WriteLine("Element: {0}", i);
            }

            int x = 10; // Переименовали i в x
            while (x < 10)
            {
                Console.WriteLine("Element: {0}", x);
                x--;
            }

            bool isHasCar = true;
            while (isHasCar)
            {
                string end = Console.ReadLine();
                if (end == "end")
                    isHasCar = false;
            }

            byte y = 100; // Переименовали i в y

            do
            {
                Console.WriteLine("Element: " + y); // Добавили вывод переменной, кстати
            } while (y < 10);


            for (short j = 0; j < 10; j++) // Переименовали i в j
            {
                if (j % 2 == 0)
                    continue;

                Console.WriteLine("El: " + j);
            }
        }
    }
}