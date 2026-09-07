using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace C_
{
    internal class task1
    {
        static void Main()
        {
            Random random = new Random();
            int[] students = new int[10];

            float sum = 0;

            for (int i = 0; i < students.Length; i++)
            {
                students[i] = random.Next(2, 6);
            }

            foreach(int el in students)
            {
                Console.WriteLine(el + " ");
            }
            Console.WriteLine(); // перевод строки

            foreach (short el in students)
            {
                sum += el;
            }

            float avarage = sum /= students.Length;
            Console.WriteLine("Средний балл: " + avarage);


        }
    }
}
