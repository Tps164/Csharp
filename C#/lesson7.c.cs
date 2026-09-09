using System;
using System.Collections.Generic;
using System.Text;

//Массивы данных. Одномерные и многомерные

namespace C_
{
    internal class lesson7
    {
        public static void lesson7Main()
        {
            byte[] nums = new byte[5]; // выделяем память под массив
            nums[0] = 250; // в индекс 0 прописываем число 250
            nums[1] = 100;
            nums[2] = 25;
            nums[3] = 50;
            nums[4] = 20;

            //Console.WriteLine("El: " + nums[0]);

            string[] words = new string[] { "Jhon", "Bob", "Alex" };

            words[1] = "Josh";

            for(byte i = 0; i < words.Length; i++)
            {
                Console.WriteLine(nums[i]);
            }

            short[] numbers = new short[10];
            
            Random random = new Random(); // создаем объект на основе класса Random

            short sum = 0;

            for(byte i = 0; i < numbers.Length; i++)
            {
                numbers[i] = Convert.ToInt16(random.Next(-15, 15)); // ссылается на объект random с функцией next (позволяет генерировать числа от и до)
                Console.WriteLine("El: " + numbers[i]);
                sum += numbers[i];
            }
            Console.WriteLine("Sum: " + sum);


            // многомерные массивы

            char[,] symbols = new char[2, 3];

            symbols[0, 0] = 'H';
            Console.WriteLine(symbols[0,0]);

            int[,] nums_1 = {
                {4, 6, 7},
                {5, 7, 3},
                {3, 2, 3}
            };

            nums_1[1, 2] = 56;

            // Чтобы узнать длину конкретной размерности (количество строк или столбцов), в C# нужно использовать метод .GetLength(измерение)

            for (int i = 0; i < nums_1.GetLength(0); i++)
            {
                for(int j = 0; j < nums_1.GetLength(1); j++)
                { 
                    Console.WriteLine("El: " + nums_1[i, j]);
                }
            }



        }
    }
}
