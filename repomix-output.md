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
  C#.sln
  lesson1.cs
  lesson10.cs
  lesson11.cs
  lesson12.cs
  lesson2.cs
  lesson3.cs
  lesson4.cs
  lesson5.cs
  lesson6.cs
  lesson7.cs
  lesson8.cs
  lesson9.cs
  Main1.cs
  Robot.cs
  task1.cs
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

## File: C#/C#.sln
```
Microsoft Visual Studio Solution File, Format Version 12.00
# Visual Studio Version 17
VisualStudioVersion = 17.13.35806.99 d17.13
MinimumVisualStudioVersion = 10.0.40219.1
Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "C#", "C#.csproj", "{2E31C30B-C799-B3C0-BD31-B6888377430D}"
EndProject
Global
	GlobalSection(SolutionConfigurationPlatforms) = preSolution
		Debug|Any CPU = Debug|Any CPU
		Release|Any CPU = Release|Any CPU
	EndGlobalSection
	GlobalSection(ProjectConfigurationPlatforms) = postSolution
		{2E31C30B-C799-B3C0-BD31-B6888377430D}.Debug|Any CPU.ActiveCfg = Debug|Any CPU
		{2E31C30B-C799-B3C0-BD31-B6888377430D}.Debug|Any CPU.Build.0 = Debug|Any CPU
		{2E31C30B-C799-B3C0-BD31-B6888377430D}.Release|Any CPU.ActiveCfg = Release|Any CPU
		{2E31C30B-C799-B3C0-BD31-B6888377430D}.Release|Any CPU.Build.0 = Release|Any CPU
	EndGlobalSection
	GlobalSection(SolutionProperties) = preSolution
		HideSolutionNode = FALSE
	EndGlobalSection
	GlobalSection(ExtensibilityGlobals) = postSolution
		SolutionGuid = {929A6F0A-688B-4CC7-AEF3-751AF003AAA9}
	EndGlobalSection
EndGlobal
```

## File: C#/lesson11.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

//Обработчик исключений. Оператор try-catch

namespace C_
{
    internal class lesson11
    {
        public static void lesson11Main()
        {

            //try
            //{
            //    // что конкретно мы пытаемся сделать
            //    int num = Convert.ToInt32(Console.ReadLine());
            //    Console.WriteLine(num);
            //} catch(FormatException) { // вводим ошибку 
            //    Console.WriteLine("Вы ввели не тот формат!");
            //}

            try
            {
                int a, b, res;
                Console.WriteLine("Введите первое число: ");
                a = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Введите второе число: ");
                b = Convert.ToInt32(Console.ReadLine());
                res = a / b;
                Console.WriteLine("Результат: " + res);
            }
            catch (DivideByZeroException) // очередность ошибок не важна
            {
                Console.WriteLine("Деление на ноль!");
            }
            catch (FormatException)
            {
                Console.WriteLine("Вы ввели не тот формат!");
            } finally // код который сработает в любом случае
            {

            }
        }
    }
}
```

## File: C#/lesson12.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

// Создание классов и объектов

namespace C_
{
    internal class lesson12
    {
        public static void lesson12Main()
        {
            // ООП

            // конструкторы
            Robot bot = new Robot("bot", 800, new byte[] { 0, 0, 0 }); // объект на основе класса Robot
            bot.PrintValues();
            //bot.name = "bot";
            //bot.weight = 800;
            //bot.coordinates = new byte[] {0,0,0};

            //Console.WriteLine(bot.name + " weigth: " + bot.weight);

            Robot killer = new Robot();
            killer.setValues("Killer", 1000, new byte[] { 0, 0, 10 });
            killer.PrintValues();
            //killer.weight = 1000;
            //killer.coordinates = new byte[] { 0, 0, 10 };
            //killer.name = "Killer";

            Robot Killer = new Robot("Bot");

            // static
            //Robot.count = 5;
            //Math.PI;

            Robot.Print(); // статический метод
        }
    }
}
```

## File: C#/lesson7.cs
```csharp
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
```

## File: C#/lesson9.cs
```csharp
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
```

## File: C#/Robot.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

// Конструкторы классов. Модификатор static
// модификаторы доступа: private, public, protected
// Указатель «this» в классах

namespace C_
{
    internal class Robot
    {
        // модификаторы доступа: private, public, protected

        // pablic - переменная доступна везде
        // private - 
        // protected - внутри класса и в классах наследников
        // private - доступен только внутри этого класса

        // static
        private static int count;

        private string name;
        private int weight;
        private byte[] coordinates;

        // Конструкторы классов. Модификатор static
        
        // конструкторы
        public Robot(string name, int weight, byte[] coordinates)
        {
            Console.WriteLine("Object has been created");
            this.setValues(name, weight, coordinates); // this.setValues - (обращаемся к методу который принадлежит конкретно к этому классу)
            count++;
        }

        public Robot() {
            count++;
        }
        // конструкторы срабатывают при создании объекта
        // в конструктор мы можем передавать определенные параметры, или можем вообще ничего не передавать
        // внутри класса можно создавать сколько угодно конструкторов
        // чтобы они отличались по функционалу, нужно указывать что каждый новый наш конструктор должен давать новое количество параметров,

        public Robot(string name)
        {
            Console.WriteLine("Object has been created");
            this.name = name;
            count++;
        }

        // static

        // когда мы создаем статическое поле, это означает то что,
        // мы имеем к нему доступ, сразу же через название класса

        // не нужно предварительно создавать объект, мы можем прописать название класса,
        // и через точку обратиться к этому полю

        // статическая переменная
        //public static int count;

        public void setValues(string name, int weight, byte[] coordinates)
        {   // this
            this.name = name; // обращаемся именно к полям, которые принадлежат к этому классу, и внутрь этих полей мы устанавливаем параметры
            this.weight = weight;
            this.coordinates = coordinates;
        } 

        public void PrintValues()
        {
            Console.WriteLine(this.name + "weight: " + this.weight + "Coordinates:");
            foreach(byte el in this.coordinates)
            {
                Console.WriteLine(el);
            }
        }

        // внутри классов мы можем создавать поля, так и различные методы,
        // (обычно поля прописывают с модификатором доступа private, ну а взаимодействие с ними осуществляется через методы)

        // к статическому методу или классу, нельзя присвоить this (потому что static принадлежат к классу в целом, а не объектам)  
        public static void Print() // статический метод
        {
            Console.WriteLine("Count is: " + count); 
        } // также переменная static созданная в классе, не создается заново по ходу выполения программы,
          // и ее значения не стирается до завершения программы

        // static говорит о том что, метод/поле принадлежит к классу в целом,
        // мы можем к всему этому обратиться через название самого класса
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
// наверху пишуться все библиотеки

//Базовая структура. Вывод информации

using System;
using System.Diagnostics; // подключили библиотеку System

// хранилище имен
namespace project
{

    // класс
    class lesson1
    {

        // функция Main
        public static void lesson1Main()
        {
            // Write, WriteLine

            Console.WriteLine("Hello 1");
            Console.WriteLine("Hello 2");
            Console.WriteLine("Hello 3");
            /* обращаемся к классу Console
            через '.' обращаемся к методу WriteLine  
            засчет этого метода мы можем указать текст,
            который мы будем выводить в терминал
            переводит на новую строку
            */

            Console.Write("Hello 4"); // выводит без перевода на нью строку
            Console.Write("Hello 5\n"); // или можно прописать спецификатор
            // \n для перевода на нью строку

            // Read, ReadLine, ReadKey

            Console.ReadKey(); // ожидает только один символ
            /* с помощью ReadKey мы ждем пока пользователь
            введет что то в терминал

            а вообще нужна для того чтобы предотвращать
            баг с закрытием терминала в VS
            */

            Console.ReadLine(); // ожидает вывода строку
            // завершиться при нажатии Enter 
        }


    }

}
```

## File: C#/lesson10.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

// работа с файлами и строками

using System.IO;

namespace C_
{
    internal class lesson10
    {
        public static void lesson10Main()
        {
            string word = "Hello";

            word += "!"; // добавление к концу существующей строки

            // так как строка это просто массив, мы имеем доступ ко всем символам строк
            //имеем доступ ко всем функциям (массивам)
            //Console.WriteLine(word[1]);

            //Console.WriteLine(word.Length); // колво символов в строке

            // функции для строк

            //word = String.Concat(word, "!!"); // String.Concat - для добавления к строке подстроку
            //Console.WriteLine(word);

            ////word == 
            //Console.WriteLine(String.Compare(word, "Hello")); // для сравнения длины строк
            //// показывает скоко символов осталось (1, -1, 0)

            //string people = "Alex, Bob, Jhon";
            //// чтобы разбить строку по определенному символу
            //string[] names = people.Split(new char[] {','});
            //foreach(string el in names)
            //    Console.WriteLine(el);

            //people = String.Join(" ", names); // разделяет строку на определенные символы(в нашем случае пробел)
            //Console.WriteLine(people);

            //Console.WriteLine(word.Trim); // удаляет все пробелы

            //Console.WriteLine(word.Substring(0, word.Length - 1)); // удалит последний знак строки

            //Console.WriteLine(word.Tolower); // к вернему регистру

                // строка которую мы будем записывать внутрь файла
            Console.WriteLine("Введите текст: ");
            string text = Console.ReadLine();
            using (FileStream stream = new FileStream("info.txt", FileMode.OpenOrCreate)) // название файла если не будет файла то он будет создан // название файла и режим открытия   
            { // изолируем код
                // теперь нужно переводить в байты, чтобы помещать в файлы 
                byte[] array = System.Text.Encoding.Default.GetBytes(text); // наша текстовая строка и мы ее переобразуем в массив byte

                stream.Write(array, 0, array.Length); // (<указываем массив>, <сколько эл-в будем пропускать>, <до какого эл-та мы будем записывать>
            }
            // будет создан файл info.txt 

            //// открываем содержимое файла
            using (FileStream stream1 = File.OpenRead("info.txt")) {
                byte[] array = new byte[stream1.Length]; // длина массива
                stream1.Read(array, 0, array.Length);

                string textFromFile = System.Text.Encoding.Default.GetString(array); // в строку
                Console.WriteLine(textFromFile);
            }
        }
        // создаем изолируемую среду
        // в ней создаем объект с помощью которого либо считываем либо записываем информацию внутрь файла
        // дальше работаем с байтами, и либо записываем данные, либо считываем данные и после считание эти файлы преобразуем в строку
        //и работаем с строкой как только вздумывается
    }
}
```

## File: C#/lesson2.cs
```csharp
using System;
using System.Collections.Generic;
using System.Text;

//Переменные и типы данных

namespace C_
{
    class lesson2
    {
        public static void lesson2Main()
        {
            int number = -10; // инициализация целоисленная переменная
            Console.WriteLine(number); // вывод переменной
            number = 10; // изменяем переменную
            Console.WriteLine("Переменная: " + number + "."); // вывод переменной

            // целочиисленные типы данных
            uint number_1 = 10; // uncigned int (можем хранить только положительные целочисленные числа  
            byte number_2 = 255; // в byte можем хранить число вплоить jn -255 до 255
            short number_3 = 32650; // можно хранить числа от -32650 до 32650
            int number_4 = 33000000; // от -2 млрд до 2 млдр
            long number_5 = 31313054583495; // до нескольких триллионов

            // числа с точкой
            // всегда указываем точку

            float num = 1000004.542342424f; // чтобы все скомпилилось нужно в конце числа поставить f 
            double num_2 = 5.234d; // d в конце, можно хранить большие числа чем в float

            // строка
            string word = "Переменная: ";
            Console.WriteLine(word + num + ".");

            // один символ
            char symbol = 'a'; // можем хранить токо один символ (число, буквы) // одинарные ковычкм

            bool isHappy = true; // true/false

            int num_3 = 0, num_4 = 0;

            // все что вводит пользователь изначально является string
            num_3 = Convert.ToInt32(Console.ReadLine()); // получим данные от пользователя и сконфертируем их с формата string в формат int
            num_4 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("First: " + num_3 + ". Second: " + num_4); // выводим переменные

            // получение данных
            // Console.ReadKey();
        }
    }

}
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
        public static void lesson4Main()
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
        public static void lesson5Main()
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
        public static void lesson6Main()
        {
            for (byte i = 0; i <= 10; i++)
            {
                Console.WriteLine("Element: {0}", i);
            }

            int x = 10; // Переименовали i в x
            while (x < 10)
            {
                Console.WriteLine("Element: {0}", x);
                x--;
            }

            bool isHasCar = true;
            while (isHasCar)
            {
                string end = Console.ReadLine();
                if (end == "end")
                    isHasCar = false;
            }

            byte y = 100; // Переименовали i в y

            do
            {
                Console.WriteLine("Element: " + y); // Добавили вывод переменной, кстати
            } while (y < 10);


            for (short j = 0; j < 10; j++) // Переименовали i в j
            {
                if (j % 2 == 0)
                    continue;

                Console.WriteLine("El: " + j);
            }
        }
    }
}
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
```

## File: C#/Main1.cs
```csharp
using project;
using System;
using System.Collections.Generic;
using System.Text;

// файл для запуска (с точкой входа)

namespace C_
{

    internal class Main1
    {
        static void Main()
        {
            //lesson1.lesson1Main();
            //lesson2.lesson2Main();
            //task1.task1Main(); // таски
            //lesson9.lesson9Main();
            //lesson10.lesson10Main();
            //lesson11.lesson11Main();
            lesson12.lesson12Main();
        }

    }
}
```

## File: C#/task1.cs
```csharp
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
```
