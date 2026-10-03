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