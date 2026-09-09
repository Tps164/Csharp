using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Tracing;
using System.Reflection.Metadata;
using System.Text;
using System.Timers;

namespace C_
{
    internal class task1
    {
        public static void task1Main()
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

            // Анализ матриц и списков

            int[,] matrix = new int[3, 3];

            for (int i = 0; i < matrix.GetLength(0); i++) // .GetLength(0) — возвращает количество строк (высоту матрицы)
            {
                for(int j = 0; j < matrix.GetLength(1); j++) // .GetLength(1) — возвращает количество столбцов (ширину матрицы)
                {
                    matrix[i, j] = random.Next(-10, 11);
                }
            }

            int sum_1 = 0;

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    //Console.WtireLine(matrix[i]);
                    if(i == j)
                    {
                        sum += matrix[i, j];
                        Console.WriteLine("Сумма: " + sum);
                    }

                }
            }

            List<int> positives = new List<int>();

            foreach(int el in matrix)
            {
                if(el > 0)
                {
                    positives.Add(el);
                }
            }

            foreach(int el in positives)
            {
                Console.WriteLine(el);
            }

            positives.Sort();
            
            foreach(int el in positives)
            {
                Console.WriteLine(el);
            }

            // Фильтр игровых рекордов

            List<int> scores = new List<int>(); // объявляем список
            // у списков длина называется .Count, а у массивов .Length

            for (int i = 0; i < 10; i++)
            {
                scores.Add(random.Next(0, 1001));   
            }

            foreach(int el in scores)
            {
                Console.WriteLine("El: " + el);
            }
            
            List<int> highScores = new List<int>();

            foreach (int el in scores)
            {
                if (el >= 500)
                {
                    highScores.Add(el);
                }
            }

            foreach (int el in highScores)
            {
                Console.WriteLine("El: " + el);
            }

            //Четные вправо, нечетные врозь (Списки + Фильтрация)

            List<int> numbers = new List<int>();

            for (int i = 0; i < 15; i++)
            {
                numbers.Add(random.Next(1, 101));
            }

            List<int> evens = new List<int>(); // для четных
            List<int> odds = new List<int>(); // для нечетных

            foreach(int el in numbers)
            {
                if (el % 2 == 0)
                {
                    evens.Add(el);
                } else
                {
                    odds.Add(el);
                }
            }

            //Чистка рядов (Списки + Удаление элементов)

            List<string> words = new List<string> { "apple", "cat", "banana", "dog", "elephant", "car" };

            for(int i = words.Count - 1; i >= 0; i--) 
            {
                if (words[i].Length <= 3) // если слово короткое
                {
                    words.RemoveAt(i); // удаляем его по индексу
                }
            }

            foreach(string el in words)
            {
                Console.WriteLine($"El: {el}");
            }

            //Поиск дубликатов (Списки + Условия)

            List<int> items = new List<int>();

            for (int i = 0; i < 12; i++)
            {
                items.Add(random.Next(1, 5));
            }

            foreach (int el in items)
            {
                Console.WriteLine($"El: {el}");
            }

            int target = Convert.ToInt16(Console.ReadLine());

            int count = 0;
            foreach (int el in items)
            {
                if (el == target)
                    count++;
            }

            Console.WriteLine($"Число {target} встретилось в списке {count} раз(а)");

            //Экзаменационный билет №1.Задание по языку C# (Списки и Условия)

            List<int> list = new List<int>();
            
            for(int i = 0; i < 20; i++)
            {
                list.Add(random.Next(-50, 50));
            }

            foreach(int el in list)
            {
                Console.Write(el + " ");
            }

            for(int i = list.Count - 1; i >= 0; i++)
            {
                if (list[i] < 0)
                {
                    list.RemoveAt(i);
                }
            }

            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] % 3 == 0)
                {
                    list[i] = 0;
                }
            }

            list.Sort();
            list.Reverse();

            foreach (int el in list)
            {
                Console.Write(el + " ");
            }

            //Экзаменационный билет №2.Задание по языку C# (Списки, Циклы, Условия и Методы поиска)

            List<int> list1 = new List<int>();

            for (int i = 0; i < 15; i++) {
                list1.Add(random.Next(1, 101));
            }

            foreach (int el in list1) {
                Console.WriteLine(el + " ");
            }

            int target_1 = Convert.ToInt16(Console.ReadLine());

            // 1. Ищем индексы
            List<int> list2 = new List<int>();
            int i1 = 0;

            for (int i = 0; i < list1.Count; i++)
            {
                if (list1[i] == target_1)
                {
                    list2.Add(i); // добавляем во второй список (list2)
                    i1++;
                }
            }

            // Проверяем, нашлось ли число
            if (i1 == 0)
            {
                Console.WriteLine("Number not found");
            }
            else
            {
                Console.Write("Индексы найденных элементов: ");
                foreach (int idx in list2)
                {
                    Console.Write(idx + " ");
                }
                Console.WriteLine();
            }

            // 2. Ищем минимальный элемент
            int minValue = list1[0];

            for (int i = 0; i < list1.Count; i++)
            {
                if (list1[i] < minValue) // ищем МЕНЬШЕ
                {
                    minValue = list1[i]; // обновляем минимум
                }
            }

            Console.WriteLine("Минимальный элемент: " + minValue);
        }
    }
}