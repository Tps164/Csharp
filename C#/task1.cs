using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Timers;

namespace C_
{
    internal class task1
    {
        static void Main()
        {
            // Генератор оценок и статистика (Массивы + Рандом + foreach + if)

            Random random = new Random(); // класс Random
            int[] students = new int[10]; // массив

            float sum = 0; // для суммы

            int badMarksCount = 0; // счетчик для подсчета двоек

            // генерация внутри массива рандомно
            for (int i = 0; i < students.Length; i++)
            {
                students[i] = random.Next(2, 6); // второе число работает по правило "до, не включая"
            }

            // вывод массива
            foreach(int el in students)
            {
                Console.WriteLine(el + " ");

                if(el == 2)
                {
                    badMarksCount++; // если нашли двойку то увеличиваем счетчик
                }
            }
            Console.WriteLine(); // перевод строки

            // подсчет суммы
            foreach (short el in students)
            {
                sum += el;
            }

            // подсчет ср. балла
            float avarage = sum / students.Length;
            Console.WriteLine("Средний балл: " + avarage);

            int maxMarks = students[0]; // первый эл-т максимальный

            //for (int i = 0; i < students.Length; i++)
            //{
            //    if (students[i] > maxMarks)
            //    {
            //        maxMarks = students[i];
            //    }i
            //}

            foreach (int el in students)
            {
                if(el > maxMarks)
                {
                    maxMarks = el; // нашли кого то больше - обновляем рекорд
                }
            }


            Console.WriteLine("Колво двоек: " + badMarksCount);
            Console.WriteLine("Макс оценка: " + maxMarks);



            // Угадай число» (Циклы + Условия + Random)

            int num = random.Next(1, 51);
            int try1 = 0;

            while (true)
            {
                int chooseNum = Convert.ToInt16(Console.ReadLine());
                if (chooseNum < num)
                {
                    Console.WriteLine("Загаданное число больше!");
                    try1++;
                }
                else if (chooseNum > num)
                {
                    Console.WriteLine("Загаданное число меньше");
                    try1++;
                }
                else if (chooseNum == num)
                {
                    Console.WriteLine($"Загаданное число угадано, количество ваших попыток: {try1}");
                    break;
                }
            }

            int[,] matrix = new int(3, 3);

            
            matrix = random.Next(-10, 11);

            int sum

            for (int i = 0; i < matrix.GetLength; i++)
            {
                for (int j = 0; j < matrix.GetLength; i++)
                {
                    //Console.WtireLine(matrix[i]);
                    if(i == j)
                    {
                        sum += matrix[i][j];
                        Console.WtireLine("Сумма: " + sum);
                    }

                }
            }

            List<int> positives = new List<int>();

            foreach(int el in matrix)
            {
                if(el > 0)
                {
                    positivesAdd(el);
                }
            }

            foreach(int el in positives)
            {
                Console.WriteLine(el);

            positives.Sort();

            }foreach(int el in positives)
            {
                Console.WriteLine(el);
            }
        }
    }
}