This file is a merged representation of the entire codebase, combined into a single document by Repomix.

# File Summary

## Purpose
This file contains a packed representation of the entire repository's contents.
It is designed to be easily consumable by AI systems for analysis, code review,
or other automated processes.

## File Format
The content is organized as follows:
1. This summary section
2. Repository information
3. Directory structure
4. Repository files (if enabled)
5. Multiple file entries, each consisting of:
  a. A header with the file path (## File: path/to/file)
  b. The full contents of the file in a code block

## Usage Guidelines
- This file should be treated as read-only. Any changes should be made to the
  original repository files, not this packed version.
- When processing this file, use the file path to distinguish
  between different files in the repository.
- Be aware that this file may contain sensitive information. Handle it with
  the same level of security as you would the original repository.

## Notes
- Some files may have been excluded based on .gitignore rules and Repomix's configuration
- Binary files are not included in this packed representation. Please refer to the Repository Structure section for a complete list of file paths, including binary files
- Files matching patterns in .gitignore are excluded
- Files matching default ignore patterns are excluded
- Files are sorted by Git change count (files with more changes are at the bottom)

# Directory Structure
```
C#/
  .gitignore
  C#.csproj
  lesson1.cs
  lesson2.cs
  lesson3.cs
  lesson4.cs
  lesson5.cs
  lesson6.cs
  lesson7.c.cs
  lesson8.cs
.gitignore
C#.slnx
```

# Files

## File: C#/C#.csproj
```
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <RootNamespace>C_</RootNamespace>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

</Project>
```

## File: C#/lesson8.cs
```csharp
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

// Цикл «foreach» для работы с массивами. Generics

namespace C_
{
    internal class lesson8
    {
        static void Main()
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

            List<int> numbers = new List<int>()
            {
                4, 6, 7
            }; // создание динамическового массива

            numbers.Add(40); // позволяет добавить эл-т в массив
            numbers.Add(100);
            numbers.Add(5);

            numbers.Remove(100); // позволяет удалить эл-т 

             foreach(int el in numbers)
            {
                Console.WriteLine("El: " + el);
            }
            

        }


    }
}
```

## File: .gitignore
```
# Visual Studio / C#
.vs/
bin/
obj/
*.user
*.suo
.gradle/
```

## File: C#.slnx
```
<Solution>
  <Project Path="C#/C#.csproj" />
</Solution>
```

## File: C#/.gitignore
```
# Visual Studio / C#
.vs/
bin/
obj/
*.user
*.suo
.gradle/
```

## File: C#/lesson1.cs
```csharp
//// наверху пишуться все библиотеки

// Базовая структура. Вывод информации

//using System;
//using System.Diagnostics; // подключили библиотеку System

//// хранилище имен
//namespace project
//{

//    // класс
//    class lesson1
//    {

//        // функция Main
//        static void Main()
//        {
//            // Write, WriteLine

//            Console.WriteLine("Hello 1");
//            Console.WriteLine("Hello 2");
//            Console.WriteLine("Hello 3");
//            /* обращаемся к классу Console
//            через '.' обращаемся к методу WriteLine  
//            засчет этого метода мы можем указать текст,
//            который мы будем выводить в терминал
//            переводит на новую строку
//            */

//            Console.Write("Hello 4"); // выводит без перевода на нью строку
//            Console.Write("Hello 5\n"); // или можно прописать спецификатор
//            // \n для перевода на нью строку

//            // Read, ReadLine, ReadKey

//            Console.ReadKey(); // ожидает только один символ
//            /* с помощью ReadKey мы ждем пока пользователь
//            введет что то в терминал

//            а вообще нужна для того чтобы предотвращать
//            баг с закрытием терминала в VS
//            */

//            Console.ReadLine(); // ожидает вывода строку
//            // завершиться при нажатии Enter 
//        }


//    }

//}
```

## File: C#/lesson2.cs
```csharp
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
```

## File: C#/lesson3.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

// Математические действия

namespace C_
{
    class lesson3
    {
        static void Main()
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
```

## File: C#/lesson4.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

//Условные операторы(if-else)

namespace C_
{
    class lesson4
    {
        static void Main()
        {
            int a = 5;
            bool isHasCar = false;

            if (a != 5)
            {
                Console.WriteLine("Number is not 5");
            }
            else if (a < 5)
            {
                Console.WriteLine("Number is < 5");
            }
            else if ((a == 4 || isHasCar) && a>2) // && - и, || - или
            {
                Console.WriteLine("Number is < 4");
                //if(isHasCar) 
                Console.WriteLine("User has car!");
            }
            else
            {
                Console.WriteLine("Number is: " + a);
            }

            string word = "Hello";

            if(word == "Hello")
            {
                Console.WriteLine();
            }

            bool isHappy = true;
            if(isHappy) // isHappy == true // !isHappy (isHappy == false)
            {
                Console.WriteLine("Ты счастлив");
            }

            Console.Write("Enter name: ");
            string role = Console.ReadLine();

            if (role == "Admin")
            {
                Console.Write("Enter user name: ");
                string user_name = Console.ReadLine();
                Console.Write("Enter {0} age: ", user_name);
                short age = Convert.ToInt16(Console.ReadLine());

                if (age <= 0 || age > 99)
                {
                    Console.Write("Enter {0} age: ", user_name);
                    age = Convert.ToInt16(Console.ReadLine());
                }

                if (age <= 0 || age > 99)
                {
                    Console.WriteLine("Error");
                    age = 0;
                }
                else
                    Console.WriteLine("User`s age is " + age);
            }
            else
                Console.WriteLine("You are not admin!");


        }
    }
}
```

## File: C#/lesson5.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

//Оператор «Switch-case»

namespace C_
{
    class lesson5
    {
        static void Main()
        {
            short user_input = Convert.ToInt16(Console.ReadLine());

            // switch-case используется когда нужно проверить одну переменную на множество значений
            // можем проверить только на равенство

            switch (user_input)
            {
                case 5:
                    Console.WriteLine("Number is 5");
                    break; // завершение switch
                case 15:
                    Console.WriteLine("Number is 15");
                    break; // завершение switch
                case 20:
                    Console.WriteLine("Number is 20");
                    break; // завершение switch
                case 250:
                    Console.WriteLine("Number is 5");
                    break; // завершение switch
                default: // если ничего не сработало
                    Console.WriteLine("Number is unrecognized!");
                    break;
            }
        }
    }
}
```

## File: C#/lesson6.cs
```csharp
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
```

## File: C#/lesson7.c.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

//Массивы данных. Одномерные и многомерные

namespace C_
{
    internal class lesson7
    {
        static void Main()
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
```
