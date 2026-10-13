using System;
using System.Collections.Generic;
using System.Text;

//Перегрузка методов в языке C#

namespace C_
{
    internal class RobotMain
    {
        public static void RobotMain1()
        {
            Multiply(5, 6);
            Multiply(1.5f, 3.6f);
            Multiply(4.5f);

            // перегрузка
            Bot bot1 = new Bot();
            bot1.setValues("Робот");
        }

        public static void Multiply(int a, int b)
        { // static - метод принадлежит всему этому классу
            int res = a * b;
            Console.WriteLine("Result:" + res);
        }

        // перегрузка функции/метода
        public static void Multiply(float a, float b)
        { // static - метод принадлежит всему этому классу
            float res = a * b;
            Console.WriteLine("Result:" + res);
        }

        public static void Multiply(float a)
        { // static - метод принадлежит всему этому классу
            float res = a * 2;
            Console.WriteLine("Result:" + res);
        }

        // либо разные колво параметров, или разные типы параметров, то это уже отдельная функция.
        // При передачи параметров, будет исп та функция, в которой находиться стоко и такие параметры которые мы передели

    }
}
