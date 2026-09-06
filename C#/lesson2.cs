//using System;
//using System.Collections.Generic;
//using System.Text;

//Переменные и типы данных

//namespace C_
//{
//    class lesson2
//    {
//        static void Main()
//        {
//            int number = -10; // инициализация целоисленная переменная
//            Console.WriteLine(number); // вывод переменной
//            number = 10; // изменяем переменную
//            Console.WriteLine("Переменная: " + number + "."); // вывод переменной

//            // целочиисленные типы данных
//            uint number_1 = 10; // uncigned int (можем хранить только положительные целочисленные числа  
//            byte number_2 = 255; // в byte можем хранить число вплоить jn -255 до 255
//            short number_3 = 32650; // можно хранить числа от -32650 до 32650
//            int number_4 = 33000000; // от -2 млрд до 2 млдр
//            long number_5 = 31313054583495; // до нескольких триллионов

//            // числа с точкой
//            // всегда указываем точку

//            float num = 1000004.542342424f; // чтобы все скомпилилось нужно в конце числа поставить f 
//            double num_2 = 5.234d; // d в конце, можно хранить большие числа чем в float

//            // строка
//            string word = "Переменная: ";
//            Console.WriteLine(word + num + ".");

//            // один символ
//            char symbol = 'a'; // можем хранить токо один символ (число, буквы) // одинарные ковычкм

//            bool isHappy = true; // true/false

//            int num_3 = 0, num_4 = 0;

//            // все что вводит пользователь изначально является string
//            num_3 = Convert.ToInt32(Console.ReadLine()); // получим данные от пользователя и сконфертируем их с формата string в формат int
//            num_4 = Convert.ToInt32(Console.ReadLine());

//            Console.WriteLine("First: " + num_3 + ". Second: " + num_4); // выводим переменные

//            // получение данных
//            // Console.ReadKey();
//        }
//    }

//}