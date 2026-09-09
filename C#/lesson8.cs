using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

// Цикл «foreach» для работы с массивами. Generics

namespace C_
{
    internal class lesson8
    {
        public static void lesson8Main()
        {
            short[] nums1 = { 5, 6, 7, 8, 5, 3, 4 };
            short[,] nums2 = {
                {5, 6, 7},
                {58, 15, 33},
                {14, 15, 16}
            };

                
            // подходит для вывода массивов, как одномерных так и для двухмерных
            foreach(short el in nums2)
            {
                Console.WriteLine("El: " + el);
            }

            // динамические массивы
            // для их работы нужно подключать библиотеку Generic (using System.Collections.Generic;)
            // лучше использовать обычный массив, вместо динамического, т.к. он меньше весит

            List<int> numbers = new List<int>()
            {
                4, 6, 7
            }; // создание динамическового массива

            numbers.Add(40); // позволяет добавить эл-т в массив
            numbers.Add(100);
            numbers.Add(5);

            numbers.Remove(100); // позволяет удалить эл-т 
            numbers.Sort(); // сортировка по возрастанию
            numbers.Reverse(); // переворачивает массив
            //numbers.Clear() // полностью отчищает массив
            //numbers.CopyTo(); // клонирование массива
            //numbers.Exists(); // сущетсвует ли определенный эл-т по его значению
            //numbers.Find(); // нахождение эл-та по его значению

             foreach(int el in numbers)
            {
                Console.WriteLine("El: " + el);
            }

            // чтобы отсортировать обычный массив, можно использовать класс Array
            int[] num = { 5, 3, 3, 2, 3 };
            Array.Sort(num);
            foreach(int el in num)
            {
                Console.WriteLine(el);
            }
        }
    }
}
