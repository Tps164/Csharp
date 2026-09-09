using System;
using System.Collections.Generic;
using System.Text;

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

            word = String.Concat(word, "!!"); // String.Concat - для добавления к строке подстроку
            Console.WriteLine(word);

            //word == 
            Console.WriteLine(String.Compare(word, "Hello")); // для сравнения длины строк
            // показывает скоко символов осталось (1, -1, 0)

            string people = "Alex, Bob, Jhon";
            // чтобы разбить строку по определенному символу
            string[] names = people.Split(new char[] {','});
            foreach(string el in names)
                Console.WriteLine(el);

            people = String.Join(" ", names);

        }
    }
}
