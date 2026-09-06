using System;
using System.Collections.Generic;
using System.Text;

//Цикл for, while и do while. Операторы циклов

namespace C_
{
    internal class lesson6
    {
        static void Main()
        {
            for(byte i = 0; i <= 10; i++)
            {
                Console.WriteLine("Element: {0}", i);
            }

            int i = 10;
            while(i < 10)
            {
                Console.WriteLine("Element: {0}", i);
                i--;
            }

            bool isHasCar = true;
            while(isHasCar)
            {
                string end = Console.ReadLine();
                if (end == "end")
                    isHasCar = false;
            }

            byte i = 100;

            do {
                Console.WriteLine("Element: ", i);
            } while(i < 10); // один раз выполниться проверит условие и если оно верно то будет выполняться пока условие верно
                

            for(short i = 0; i < 10; i++)
            {
                //if(i < 5)
                //    break; // завершение цикла

                if (i % 2 == 0) // выведет только нечетные числа
                    continue; // пропуск итерации цикла

                Console.WriteLine("El: " + i);
            }
        }
    }
}
