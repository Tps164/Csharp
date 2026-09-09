using System;
using System.Collections.Generic;
using System.Text;

// Математические действия

namespace C_
{
    class lesson3
    {
        public static void lesson3Main()
        {
            Console.WriteLine("Введите число с плавающей точкой: ");
            //user_input = Convert.ToDouble(Console.ReadLine()); // принимает строку и конвертирует в тип double (тоже самое). В классе Convert не сущ ToFloat
            float user_input = float.Parse(Console.ReadLine()); // метод Parse в классе float, позволяет сконвертировать float

            float result = user_input + 10f + 4.5f;
            //result = user_input - 10f;
            //result = user_input * 2f;
            //result = user_input / 5f;
            //result = user_input % 2f;

            result *= 2f;

            result++;

            const int number = 10; // значение константы переопределить не можем

            // для быстрой печати "sw"
            Console.WriteLine(Math.PI);
            Console.WriteLine(Math.E);
            //Console.WriteLine(Math.Abs(); // выводит число по модулю
            //Console.WriteLine(Math.Ceiling(4.11f); // округляет к большему // 5
            //Console.WriteLine(Math.Floor(4.99); // округляет к меньшему / 4
            //Console.WriteLine(Math.Round(4.56); // округляет как обычно // 5 
            //Console.WriteLine(Math.Round(4.46); // 4
            //Console.WriteLine(Math.Sin(4.34); // синус 
            //Console.WriteLine(Math.Cos(32.4); // косинус

            //Console.WriteLine(Math.Min(4, 2); // минимальное число из двух 
            //Console.WriteLine(Math.Max(4, 2); // максимальное число из двух 
            //Console.WriteLine(Math.Pow(4, 2); // вводим число в степень 

            Console.WriteLine("Введите радиус круга: ");

            double radius = Convert.ToDouble(Console.ReadLine());
            double area = Math.PI * Math.Pow(radius, 2);

            Console.WriteLine("Площадь круга с радиусом {0} равна {1}", radius, area); // типо спецификаторы
            
            Console.WriteLine("Переменная: " + result);

        }
    }
}
