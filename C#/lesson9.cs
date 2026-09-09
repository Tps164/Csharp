using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Text;

//Создание функций(методов класса)

namespace C_
{
    internal class lesson9
    {
        public static void lesson9Main()
        {
            //функции и методы одно и тоже, функции пишутся вне классов,
            //а методы записаны внутри классов

            //Print("Hello");
            //string words = "Hello world";
            //Print(words);
            //Print();

            int res1 = Summa(5, 9); // в res1 вернется результат фун-ии Summa
            int a = 4, b = 7;
            int res2 = Summa(a, b);

            Print(res1.ToString()); // чтобы сконвертировать int в string - исп .ToString() 
            Print(res2.ToString());

            byte[] nums = { 5, 7, 4, 6, 3 };

            byte res3 = SummaArr(nums);
            Print("Результат: " + res3);

            byte[] nums1 = { 2, 7, 9, 5, 8 };

            byte res4 = SummaArr(nums1);
            Print("Результат: " + res4);
        }

        public static void Print(string word) { // в скобках параметры
            Console.WriteLine(word);
        }  // public - доступ к этой функции будут иметь все классы

        public static int Summa(int x, int y)
        {
            //int res = x + b;
            //Print("Результат: " + res); // вызываем функцию Print внутри функции Summa

            return x + y;
        }

        public static byte SummaArr(byte[] digits)
        {
            byte summ = 0;
            foreach(byte el in digits)
            {
                summ += el;
            }

            return summ;
        }

        

    }
}
